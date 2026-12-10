using System;
using System.Windows.Forms;
using OrdersData;

namespace ComplexOrdersComponent
{
    public partial class OrdersComplexControl : UserControl
    {
        public OrdersComplexControl()
        {
            InitializeComponent();

            dataGridViewOrders.SelectionChanged += DataGridViewOrders_SelectionChanged;
            menuAdd.Click += (s, e) => OpenEditForm(null);
            menuEdit.Click += (s, e) => EditSelected();
            menuDelete.Click += (s, e) => DeleteSelected();

            if (!DesignMode)
                LoadOrders();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.A))
            {
                OpenEditForm(null);
                return true;
            }

            if (keyData == (Keys.Control | Keys.U))
            {
                EditSelected();
                return true;
            }

            if (keyData == (Keys.Control | Keys.D))
            {
                DeleteSelected();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void LoadOrders()
        {
            int? selectedId = GetSelectedOrderId();

            dataGridViewOrders.Rows.Clear();
            dataGridViewOrders.Columns.Clear();

            dataGridViewOrders.Columns.Add("Id", "Id");
            dataGridViewOrders.Columns.Add("CustomerName", "ФИО заказчика");
            dataGridViewOrders.Columns.Add("SelectedProduct", "Товар");
            dataGridViewOrders.Columns.Add("Email", "Email");

            dataGridViewOrders.Columns["Id"]!.Visible = false;

            foreach (var order in OrdersRepository.GetAll())
            {
                dataGridViewOrders.Rows.Add(
                    order.Id,
                    order.CustomerName,
                    order.SelectedProduct,
                    order.Email
                );
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in dataGridViewOrders.Rows)
                {
                    if ((int)row.Cells["Id"].Value == selectedId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            UpdateMenuState();
        }

        private int? GetSelectedOrderId()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
                return null;

            var value = dataGridViewOrders.SelectedRows[0].Cells["Id"].Value;
            return value == null ? null : (int)value;
        }

        private void DataGridViewOrders_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateMenuState();
        }

        private void UpdateMenuState()
        {
            bool hasSelection = dataGridViewOrders.SelectedRows.Count > 0;
            menuEdit.Enabled = hasSelection;
            menuDelete.Enabled = hasSelection;
        }

        private void EditSelected()
        {
            var id = GetSelectedOrderId();
            if (id == null) return;

            var order = OrdersRepository.GetById(id.Value);
            if (order == null) return;

            OpenEditForm(order);
        }

        private void DeleteSelected()
        {
            var id = GetSelectedOrderId();
            if (id == null) return;

            var order = OrdersRepository.GetById(id.Value);
            if (order == null) return;

            var result = MessageBox.Show(
                $"Удалить заказ №{order.Id} ({order.CustomerName})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                OrdersRepository.Delete(id.Value);
                LoadOrders();
            }
        }

        private void OpenEditForm(Order? order)
        {
            using var form = new OrderEditForm(order);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }
    }
}