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
                    // не плагин или не хватает зависимостей — пропускаем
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

            var images = orders
                .Select(o => !string.IsNullOrEmpty(o.Photo) && File.Exists(o.Photo)
                    ? File.ReadAllBytes(o.Photo)
                    : MakePlaceholder($"Заказ №{o.Id}\n{o.CustomerName}\nнет фото"))
                .ToList();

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
    }
}