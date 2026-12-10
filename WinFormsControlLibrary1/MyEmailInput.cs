using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WinFormsControlLibrary1.Exceptions;

namespace WinFormsControlLibrary1
{
    public partial class MyEmailInput : UserControl
    {
        private readonly ToolTip _toolTip;

        public event EventHandler ValueChanged;

        public MyEmailInput()
        {
            InitializeComponent();
            _toolTip = new ToolTip();
            textBoxEmail.TextChanged += TextBoxEmail_TextChanged;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Pattern { get; set; } = string.Empty;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value
        {
            get
            {
                if (string.IsNullOrEmpty(Pattern))
                    throw new PatternNotSetException("Шаблон не задан");

                string current = textBoxEmail.Text;

                if (!Regex.IsMatch(current, Pattern))
                    throw new PatternMismatchException("Значение не соответствует шаблону");

                return current;
            }
            set
            {
                if (string.IsNullOrEmpty(Pattern))
                    throw new PatternNotSetException("Шаблон не задан");

                if (!Regex.IsMatch(value ?? "", Pattern))
                    throw new PatternMismatchException("Значение не соответствует шаблону");

                textBoxEmail.Text = value;
            }
        }

        public void SetTooltip(string hint)
        {
            _toolTip.SetToolTip(textBoxEmail, hint);
        }

        private void TextBoxEmail_TextChanged(object sender, EventArgs e)
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
