using System;
using System.Linq;
using System.Windows.Forms;
using OrdersData;

namespace ComplexOrdersComponent
{
    public partial class OrderEditForm : Form
    {
        private readonly Order? _editingOrder;
        private readonly bool _isNew;
        private bool _hasChanges;

        public OrderEditForm(Order? order)
        {
            InitializeComponent();

            _editingOrder = order;
            _isNew = order == null;

            Text = _isNew ? "Новый заказ" : $"Заказ №{order!.Id}";

            checkedListProduct.AddItems(ProductsRepository.GetAll());

            emailInput.Pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            emailInput.SetTooltip("Например: example@mail.ru");

            if (!_isNew)
                LoadOrder(order!);

            txtCustomerName.TextChanged += (s, e) => _hasChanges = true;
            emailInput.ValueChanged += (s, e) => _hasChanges = true;
            checkedListProduct.SelectionChanged += (s, e) => _hasChanges = true;

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;

            FormClosing += OrderEditForm_FormClosing;
        }

        private void LoadOrder(Order order)
        {
            txtCustomerName.Text = order.CustomerName;

            if (!string.IsNullOrEmpty(order.SelectedProduct))
                checkedListProduct.SelectedValue = order.SelectedProduct;

            if (!string.IsNullOrEmpty(order.Email))
                emailInput.Value = order.Email;

            if (!string.IsNullOrEmpty(order.Photo))
            {
                try
                {
                    imageLoader.Avatar = System.Drawing.Image.FromFile(order.Photo);
                }
                catch
                {
                  
                }
            }

            _hasChanges = false;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Введите ФИО заказчика", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email;
            try
            {
                email = emailInput.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string product = checkedListProduct.SelectedValue;
            if (string.IsNullOrEmpty(product))
            {
                MessageBox.Show("Выберите товар", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string photoPath = _editingOrder?.Photo ?? string.Empty;

            var order = new Order
            {
                Id = _isNew ? 0 : _editingOrder!.Id,
                CustomerName = customerName,
                Photo = photoPath,
                SelectedProduct = product,
                Email = email
            };

            if (_isNew)
                OrdersRepository.Add(order);
            else
                OrdersRepository.Update(order);

            _hasChanges = false;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void OrderEditForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_hasChanges) return;

            if (DialogResult == DialogResult.OK) return;

            var result = MessageBox.Show(
                "Есть несохранённые изменения. Закрыть без сохранения?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                e.Cancel = true;
        }
    }
}