using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WinFormsControlLibrary1;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1
            var items = new List<string> { "Значение 1", "Значение 2", " ", "Значение 2", "Значение 4", "Значение 5" };
            myCheckedListBox1.AddItems(items);

            myCheckedListBox1.SelectionChanged += (sender, e) =>
            {
                MessageBox.Show("Выбрано: " + myCheckedListBox1.SelectedValue);
            };

            // 2
            myDateInput1.MinValue = new DateTime(2026, 1, 1);
            myDateInput1.MaxValue = new DateTime(2026, 12, 31);

            myDateInput1.ValueChanged += (sender, e) =>
            {
                try
                {
                    MessageBox.Show("Текущая дата: " + myDateInput1.Value.ToShortDateString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };
        }
    }
}