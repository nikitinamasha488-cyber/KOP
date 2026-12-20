using System.Configuration;
using System.Reflection;
using ComponentOrientedPlatform;

namespace WinFormsComponentOrientedApp
{
    public partial class FormMain : Form
    {
        private readonly string _role;

        public FormMain(string role)
        {
            _role = role;
            InitializeComponent();
            tabControls.DoubleClick += tabControls_DoubleClick;


            try
            {
                var extensions = LoadExtensions();

                foreach (var ext in extensions)
                {
                    if (!IsAccessible(ext, _role))
                        continue;

                    var menu = new ToolStripMenuItem { Text = ext.Title };
                    menu.Click += (s, e) => OpenControl(ext);

                    if (ext.Category == "Справочники")
                        DirectoriesToolStripMenuItem.DropDownItems.Add(menu);
                    else if (ext.Category == "Отчеты")
                        ReportsToolStripMenuItem.DropDownItems.Add(menu);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке компонент");
            }

            var pluginsMenu = new ToolStripMenuItem("Расширения");
            pluginsMenu.Click += (s, e) =>
            {
                using var form = new FormPlugins();
                form.ShowDialog(this);
            };
            ReportsToolStripMenuItem.DropDownItems.Add(pluginsMenu);

        }

        private static List<IComponentContract> LoadExtensions()
        {
            var list = new List<IComponentContract>();

            string path = ConfigurationManager.AppSettings["ExtensionsPath"] ?? "Extensions";
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

            if (!Directory.Exists(fullPath))
                return list;

            foreach (string dllFile in Directory.GetFiles(fullPath, "*.dll"))
            {
                Assembly assembly;
                try
                {
                    assembly = Assembly.LoadFrom(dllFile);
                }
                catch
                {
                    continue;
                }

                Type[] types;
                try
                {
                    types = assembly.GetExportedTypes();
                }
                catch
                {
                    continue;
                }

                foreach (Type type in types)
                {
                    if (!typeof(IComponentContract).IsAssignableFrom(type))
                        continue;

                    if (type.IsAbstract || type.IsInterface)
                        continue;

                    try
                    {
                        var component = (IComponentContract)Activator.CreateInstance(type)!;
                        list.Add(component);
                    }
                    catch
                    {
       
                    }
                }
            }

            return list;
        }

        private void OpenControl(IComponentContract ext)
        {
            try
            {
                foreach (TabPage existing in tabControls.TabPages)
                {
                    if (existing.Text == ext.Title)
                    {
                        tabControls.SelectedTab = existing;
                        return;
                    }
                }

                var tabPage = new TabPage
                {
                    Text = ext.Title,
                    Name = $"tabPage{ext.Title}",
                    Padding = new Padding(3),
                };

                var control = ext.Control;
                control.Dock = DockStyle.Fill;

                tabPage.Controls.Add(control);
                tabControls.TabPages.Add(tabPage);
                tabControls.SelectedTab = tabPage;
            }
            catch (Exception ex)
            {
                var error = ex;

                while (error.InnerException != null)
                {
                    error = error.InnerException;
                }

                MessageBox.Show(
                    $"Исходная ошибка:\n{error.GetType().Name}\n{error.Message}\n\n{error.StackTrace}",
                    "OpenControl"
                );
            }
        }

        private void tabControls_DoubleClick(object sender, EventArgs e)
        {
            if (tabControls.SelectedTab is null)
                return;

            tabControls.TabPages.Remove(tabControls.SelectedTab);
        }
        private static bool IsAccessible(IComponentContract ext, string role)
        {
            if (ext.Id == "OrdersSimple")
                return true;

            if (ext.Id == "OrdersComplex")
                return role == "base" || role == "advanced";

            if (ext.Id == "OrdersReport")
                return role == "advanced";

            return false;
        }
    }
}
