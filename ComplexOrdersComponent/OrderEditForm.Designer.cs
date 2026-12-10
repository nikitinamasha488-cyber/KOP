namespace ComplexOrdersComponent
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label labelProduct;
        private WinFormsControlLibrary1.MyCheckedListBox checkedListProduct;
        private WinFormsControlLibrary1.MyEmailInput emailInput;
        private System.Windows.Forms.Label labelPhoto;
        private WinFormsControlLibrary1.MyImageLoader imageLoader;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelCustomerName = new Label();
            txtCustomerName = new TextBox();
            labelProduct = new Label();
            checkedListProduct = new WinFormsControlLibrary1.MyCheckedListBox();
            emailInput = new WinFormsControlLibrary1.MyEmailInput();
            labelPhoto = new Label();
            imageLoader = new WinFormsControlLibrary1.MyImageLoader();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // labelCustomerName
            // 
            labelCustomerName.AutoSize = true;
            labelCustomerName.Location = new Point(15, 22);
            labelCustomerName.Name = "labelCustomerName";
            labelCustomerName.Size = new Size(94, 15);
            labelCustomerName.TabIndex = 0;
            labelCustomerName.Text = "ФИО заказчика:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(150, 18);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(270, 23);
            txtCustomerName.TabIndex = 0;
            // 
            // labelProduct
            // 
            labelProduct.AutoSize = true;
            labelProduct.Location = new Point(15, 62);
            labelProduct.Name = "labelProduct";
            labelProduct.Size = new Size(43, 15);
            labelProduct.TabIndex = 1;
            labelProduct.Text = "Товар:";
            // 
            // checkedListProduct
            // 
            checkedListProduct.Location = new Point(150, 57);
            checkedListProduct.Name = "checkedListProduct";
            checkedListProduct.Size = new Size(270, 80);
            checkedListProduct.TabIndex = 1;
            // 
            // emailInput
            // 
            emailInput.Location = new Point(150, 147);
            emailInput.Name = "emailInput";
            emailInput.Size = new Size(270, 30);
            emailInput.TabIndex = 2;
            // 
            // labelPhoto
            // 
            labelPhoto.AutoSize = true;
            labelPhoto.Location = new Point(15, 192);
            labelPhoto.Name = "labelPhoto";
            labelPhoto.Size = new Size(38, 15);
            labelPhoto.TabIndex = 3;
            labelPhoto.Text = "Фото:";
            // 
            // imageLoader
            // 
            imageLoader.Avatar = null;
            imageLoader.Location = new Point(150, 187);
            imageLoader.Name = "imageLoader";
            imageLoader.Size = new Size(270, 130);
            imageLoader.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(82, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(262, 330);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // OrderEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 380);
            Controls.Add(labelCustomerName);
            Controls.Add(txtCustomerName);
            Controls.Add(labelProduct);
            Controls.Add(checkedListProduct);
            Controls.Add(emailInput);
            Controls.Add(labelPhoto);
            Controls.Add(imageLoader);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Заказ";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}