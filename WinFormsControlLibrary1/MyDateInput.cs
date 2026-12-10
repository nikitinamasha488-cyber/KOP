using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WinFormsControlLibrary1.Exceptions;

namespace WinFormsControlLibrary1
{
    public partial class MyDateInput : UserControl
    {
        public event EventHandler ValueChanged;

        public MyDateInput()
        {
            InitializeComponent();
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? MinValue { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? MaxValue { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value
        {
            get
            {
                if (!MinValue.HasValue || !MaxValue.HasValue)
                    throw new RangeNotSetException("Диапазон не задан");

                DateTime current = dateTimePicker1.Value;

                if (current < MinValue.Value || current > MaxValue.Value)
                    throw new DateOutOfRangeException("Дата вне диапазона");

                return current;
            }
            set
            {
                if (!MinValue.HasValue || !MaxValue.HasValue)
                    throw new RangeNotSetException("Диапазон не задан");

                if (value < MinValue.Value || value > MaxValue.Value)
                    throw new DateOutOfRangeException("Дата вне диапазона");

                dateTimePicker1.Value = value;
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
