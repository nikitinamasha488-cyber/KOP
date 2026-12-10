namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            myCheckedListBox1 = new WinFormsControlLibrary1.MyCheckedListBox();
            myDateInput1 = new WinFormsControlLibrary1.MyDateInput();
            SuspendLayout();
            // 
            // myCheckedListBox1
            // 
            myCheckedListBox1.Location = new Point(12, 12);
            myCheckedListBox1.Name = "myCheckedListBox1";
            myCheckedListBox1.Size = new Size(209, 203);
            myCheckedListBox1.TabIndex = 0;
            // 
            // myDateInput1
            // 
            myDateInput1.Location = new Point(227, 33);
            myDateInput1.Name = "myDateInput1";
            myDateInput1.Size = new Size(244, 84);
            myDateInput1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(492, 219);
            Controls.Add(myDateInput1);
            Controls.Add(myCheckedListBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private WinFormsControlLibrary1.MyCheckedListBox myCheckedListBox1;
        private WinFormsControlLibrary1.MyDateInput myDateInput1;
    }
}
