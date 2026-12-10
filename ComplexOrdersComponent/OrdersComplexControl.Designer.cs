namespace ComplexOrdersComponent
{
    partial class OrdersComplexControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.ContextMenuStrip contextMenuOrders;
        private System.Windows.Forms.ToolStripMenuItem menuAdd;
        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;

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
            this.components = new System.ComponentModel.Container();

            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.contextMenuOrders = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            this.SuspendLayout();

            // contextMenuOrders
            this.contextMenuOrders.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuAdd,
                this.menuEdit,
                this.menuDelete});
            this.contextMenuOrders.Name = "contextMenuOrders";
            this.contextMenuOrders.Size = new System.Drawing.Size(180, 70);

            // menuAdd
            this.menuAdd.Name = "menuAdd";
            this.menuAdd.Size = new System.Drawing.Size(179, 22);
            this.menuAdd.Text = "Добавить";

            // menuEdit
            this.menuEdit.Name = "menuEdit";
            this.menuEdit.Size = new System.Drawing.Size(179, 22);
            this.menuEdit.Text = "Редактировать";

            // menuDelete
            this.menuDelete.Name = "menuDelete";
            this.menuDelete.Size = new System.Drawing.Size(179, 22);
            this.menuDelete.Text = "Удалить";

            // dataGridViewOrders
            this.dataGridViewOrders.AllowUserToAddRows = false;
            this.dataGridViewOrders.AllowUserToDeleteRows = false;
            this.dataGridViewOrders.ContextMenuStrip = this.contextMenuOrders;
            this.dataGridViewOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOrders.MultiSelect = false;
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.ReadOnly = true;
            this.dataGridViewOrders.RowHeadersVisible = false;
            this.dataGridViewOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrders.TabIndex = 0;

            // OrdersComplexControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridViewOrders);
            this.Name = "OrdersComplexControl";
            this.Size = new System.Drawing.Size(600, 400);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            this.ResumeLayout(false);
        }
    }
}