using System;
using System.Linq;
using System.Windows.Forms;
using OrdersData;

namespace OrdersReportComponent
{
    public partial class OrdersReportControl : UserControl
    {
        public OrdersReportControl()
        {
            InitializeComponent();

            btnApply.Click += (s, e) => ApplyFilter();

            if (!DesignMode)
                InitReport();
        }

        private void InitReport()
        {
            dataGridViewReport.Columns.Clear();
            dataGridViewReport.Columns.Add("CustomerName", "ФИО заказчика");
            dataGridViewReport.Columns.Add("SelectedProduct", "Товар");
            dataGridViewReport.Columns.Add("Email", "Email");

            var products = OrdersRepository.GetAll()
                .Select(o => o.SelectedProduct)
                .Where(p => !string.IsNullOrEmpty(p))
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            comboProduct.Items.Clear();
            comboProduct.Items.Add("(все)");
            foreach (var p in products)
                comboProduct.Items.Add(p);

            comboProduct.SelectedIndex = 0;

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            dataGridViewReport.Rows.Clear();

            var orders = OrdersRepository.GetAll();

            string selected = comboProduct.SelectedItem?.ToString() ?? "(все)";
            if (selected != "(все)")
                orders = orders.Where(o => o.SelectedProduct == selected).ToList();

            foreach (var order in orders)
            {
                dataGridViewReport.Rows.Add(
                    order.CustomerName,
                    order.SelectedProduct,
                    order.Email
                );
            }
        }
    }
}