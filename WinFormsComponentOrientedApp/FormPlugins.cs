using System.Configuration;
using System.Reflection;
using OrdersData;
using PluginsContracts;

namespace WinFormsComponentOrientedApp
{
    internal static class PluginLoader
    {
        public static List<T> Load<T>() where T : class, IReportDocumentContract
        {
            var result = new List<T>();

            string folder = Path.Combine(AppContext.BaseDirectory,
                ConfigurationManager.AppSettings["PluginsPath"] ?? "Plugins");
            if (!Directory.Exists(folder))
                return result;

            string contractsName = typeof(IReportDocumentContract).Assembly.GetName().Name!;

            foreach (string dll in Directory.GetFiles(folder, "*.dll"))
            {
                if (string.Equals(Path.GetFileNameWithoutExtension(dll), contractsName,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    var assembly = Assembly.LoadFrom(dll);
                    foreach (Type type in assembly.GetExportedTypes())
                    {
                        if (type.IsAbstract || type.IsInterface || !typeof(T).IsAssignableFrom(type))
                            continue;
                        if (Activator.CreateInstance(type) is T plugin)
                            result.Add(plugin);
                    }
                }
                catch
                {
  
                }
            }

            return result.GroupBy(p => p.DocumentFormat).Select(g => g.First()).ToList();
        }
    }

    public class FormPlugins : Form
    {
        private readonly List<IReportDocumentWithContextImagesContract> _imagePlugins;
        private readonly List<IReportDocumentWithChartBarContract> _barPlugins;
        private readonly ComboBox _comboImages = new();
        private readonly ComboBox _comboBar = new();

        public FormPlugins()
        {
            Text = "Расширения: выгрузка отчётов";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 110);

            _imagePlugins = PluginLoader.Load<IReportDocumentWithContextImagesContract>();
            _barPlugins = PluginLoader.Load<IReportDocumentWithChartBarContract>();

            AddBlock("Фотографии заказов:", 15, _comboImages,
                _imagePlugins.Select(p => p.DocumentFormat), BtnImages_Click);
            AddBlock("Гистограмма по товарам:", 60, _comboBar,
                _barPlugins.Select(p => p.DocumentFormat), BtnBar_Click);
        }

        private void AddBlock(string title, int top, ComboBox combo,
            IEnumerable<string> formats, EventHandler onClick)
        {
            var label = new Label { Text = title, Left = 15, Top = top + 4, Width = 160 };

            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Left = 180;
            combo.Top = top;
            combo.Width = 120;
            foreach (string f in formats)
                combo.Items.Add(f);

            var button = new Button { Text = "Сформировать", Left = 315, Top = top - 1, Width = 190 };
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
            else
            {
                combo.Enabled = false;
                button.Enabled = false;
                button.Text = "Плагины не найдены";
            }
            button.Click += onClick;

            Controls.AddRange(new Control[] { label, combo, button });
        }

        private async void BtnImages_Click(object? sender, EventArgs e)
        {
            if (_comboImages.SelectedIndex < 0) return;
            var plugin = _imagePlugins[_comboImages.SelectedIndex];

            var orders = OrdersRepository.GetAll();
            if (orders.Count == 0)
            {
                MessageBox.Show("Нет заказов", "Отчёт",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var images = orders.Select(MakeCard).ToList();

            string? path = AskPath(plugin.DocumentFormat, "Фотографии заказов");
            if (path == null) return;

            await RunAsync(() => plugin.CreateDocumentAsync(path, "Фотографии заказов", images));
        }

        private async void BtnBar_Click(object? sender, EventArgs e)
        {
            if (_comboBar.SelectedIndex < 0) return;
            var plugin = _barPlugins[_comboBar.SelectedIndex];

            var series = OrdersRepository.GetAll()
                .GroupBy(o => o.SelectedProduct)
                .Select(g => (Parameter: g.Key, Value: (double)g.Count()))
                .ToList();

            if (series.Count == 0)
            {
                MessageBox.Show("Нет заказов", "Отчёт",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? path = AskPath(plugin.DocumentFormat, "Заказы по товарам");
            if (path == null) return;

            await RunAsync(() => plugin.CreateDocumentAsync(path,
                "Заказы по товарам", "Сколько раз заказывали товар", "Количество заказов", series));
        }

        private static string? AskPath(string format, string defaultName)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = $"{format.ToUpper()} (*.{format})|*.{format}",
                DefaultExt = format,
                FileName = defaultName
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        private static async Task RunAsync(Func<Task> create)
        {
            try
            {
                await create();
                MessageBox.Show("Документ сформирован", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static byte[] MakePlaceholder(string text)
        {
            using var bmp = new Bitmap(300, 200);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.WhiteSmoke);
            g.DrawRectangle(Pens.Gray, 0, 0, 299, 199);

            using var font = new Font("Arial", 14);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(text, font, Brushes.Gray, new RectangleF(0, 0, 300, 200), format);

            using var ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }
        private static byte[] MakeCard(Order order)
        {
            const int width = 400, textHeight = 95, photoHeight = 240;

            using var bmp = new Bitmap(width, textHeight + photoHeight);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            using var fontBold = new Font("Arial", 12, FontStyle.Bold);
            using var font = new Font("Arial", 11);
            using var line = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            g.DrawString($"Заказ №{order.Id}", fontBold, Brushes.Black,
                new RectangleF(8, 6, width - 16, 22), line);
            g.DrawString($"ФИО: {order.CustomerName}", font, Brushes.Black,
                new RectangleF(8, 30, width - 16, 20), line);
            g.DrawString($"Товар: {order.SelectedProduct}", font, Brushes.Black,
                new RectangleF(8, 50, width - 16, 20), line);
            g.DrawString($"Email: {order.Email}", font, Brushes.Black,
                new RectangleF(8, 70, width - 16, 20), line);

            var area = new Rectangle(0, textHeight, width, photoHeight);
            if (!string.IsNullOrEmpty(order.Photo) && File.Exists(order.Photo))
            {
                using var ms = new MemoryStream(File.ReadAllBytes(order.Photo));
                using var photo = Image.FromStream(ms);

                double k = Math.Min((double)width / photo.Width, (double)photoHeight / photo.Height);
                int w = (int)(photo.Width * k);
                int h = (int)(photo.Height * k);
                g.DrawImage(photo, (width - w) / 2, textHeight + (photoHeight - h) / 2, w, h);
            }
            else
            {
                g.FillRectangle(Brushes.WhiteSmoke, area);
                using var center = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("нет фото", font, Brushes.Gray, area, center);
            }

            g.DrawRectangle(Pens.Gray, 0, 0, width - 1, bmp.Height - 1);

            using var output = new MemoryStream();
            bmp.Save(output, System.Drawing.Imaging.ImageFormat.Png);
            return output.ToArray();
        }
    }
}