
using System;
using System.Linq;
using System.Windows.Forms;
using OrdersData;

namespace SimpleOrdersComponent
{
    public partial class OrdersSimpleControl : UserControl
    {
        private string? _originalValue;
        private bool _isNewItem;

        public OrdersSimpleControl()
        {
            InitializeComponent();

            dataGridViewOrders.ReadOnly = false;
            dataGridViewOrders.AllowUserToAddRows = false;
            dataGridViewOrders.AllowUserToDeleteRows = false;
            dataGridViewOrders.MultiSelect = true;
            dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOrders.AutoSizeColumnsMode =  DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewOrders.Columns.Clear();

            dataGridViewOrders.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Product",
                    HeaderText = "Название товара",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                }
            );

            dataGridViewOrders.CellBeginEdit += CellBeginEdit;
            dataGridViewOrders.CellEndEdit += CellEndEdit;
            dataGridViewOrders.KeyDown += Grid_KeyDown;

            if (!DesignMode)
                LoadProducts();
        }

        private void LoadProducts()
        {
            dataGridViewOrders.Rows.Clear();

            foreach (string product in ProductsRepository.GetAll())
                dataGridViewOrders.Rows.Add(product);
        }

        private void CellBeginEdit(
            object? sender,
            DataGridViewCellCancelEventArgs e)
        {
            _originalValue =
                dataGridViewOrders.Rows[e.RowIndex]
                .Cells[0].Value?.ToString();

            _isNewItem = string.IsNullOrWhiteSpace(_originalValue);
        }

        private void CellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            string value =
                dataGridViewOrders.Rows[e.RowIndex]
                .Cells[0].Value?.ToString()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(value))
            {
                ReloadLater();

                return;
            }

    
            bool duplicate = ProductsRepository.GetAll().Any(
                p => string.Equals(
                    p,
                    value,
                    StringComparison.OrdinalIgnoreCase
                )
                &&
                !string.Equals(
                    p,
                    _originalValue,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (duplicate)
            {
                MessageBox.Show(
                    "Такой товар уже существует.",
                    "Проверка товара",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                ReloadLater();
                return;
            }

            try
            {
                if (_isNewItem)
                {
                    ProductsRepository.Add(value);
                }
                else if (!string.Equals(
                    _originalValue,
                    value,
                    StringComparison.Ordinal))
                {
                    ProductsRepository.Rename(_originalValue!, value);
                }

                ReloadLater();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
                ReloadLater();
            }
        }

 
        private void ReloadLater()
        {
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(new Action(LoadProducts));
        }

        private void Grid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (dataGridViewOrders.IsCurrentCellInEditMode)
                return;

            if (e.KeyCode == Keys.Insert)
            {
                int index = dataGridViewOrders.Rows.Add("");

                dataGridViewOrders.CurrentCell =
                    dataGridViewOrders.Rows[index].Cells[0];

                dataGridViewOrders.BeginEdit(true);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                DeleteSelected();
                e.Handled = true;
            }
        }

        private void DeleteSelected()
        {
            var products = dataGridViewOrders.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(r => r.Cells[0].Value?.ToString() ?? "")
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();

            if (products.Count == 0)
                return;

            var result = MessageBox.Show(
                $"Удалить выбранные товары: {string.Join(", ", products)}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                foreach (string product in products)
                    ProductsRepository.Delete(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }

            LoadProducts();
        }
    }
}
