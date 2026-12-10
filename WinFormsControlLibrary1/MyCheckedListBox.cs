using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace WinFormsControlLibrary1
{
    public partial class MyCheckedListBox : UserControl
    {
        public event EventHandler SelectionChanged;

        public MyCheckedListBox()
        {
            InitializeComponent();

            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
        }

        public void AddItems(List<string> items)
        {
            if (items == null) return;

            foreach (string item in items)
            {
                if (string.IsNullOrWhiteSpace(item))
                    continue;

                if (!checkedListBox1.Items.Contains(item))
                    checkedListBox1.Items.Add(item);
            }
        }

        public void Clear()
        {
            checkedListBox1.Items.Clear();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedValue
        {
            get
            {
                if (checkedListBox1.CheckedItems.Count == 0)
                    return string.Empty;

                return checkedListBox1.CheckedItems[0]?.ToString() ?? string.Empty;
            }
            set
            {
                int index = checkedListBox1.Items.IndexOf(value);
                if (index >= 0)
                    checkedListBox1.SetItemChecked(index, true);
            }
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    if (i != e.Index)
                        checkedListBox1.SetItemChecked(i, false);
                }

                if (IsHandleCreated)
                {
                    BeginInvoke(new Action(() =>
                    {
                        SelectionChanged?.Invoke(this, EventArgs.Empty);
                    }));
                }
            }
        }
    }
}