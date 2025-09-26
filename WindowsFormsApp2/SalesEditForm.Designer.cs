namespace WindowsFormsApp2
{
    partial class SalesEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.header = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.lblPartner = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cbPartner = new System.Windows.Forms.ComboBox();
            this.cbProduct = new System.Windows.Forms.ComboBox();
            this.cbEmployee = new System.Windows.Forms.ComboBox();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.dateSale = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();

            // header
            this.header.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.header.Controls.Add(this.title);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(720, 80);
            this.header.TabIndex = 0;

            // title
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Location = new System.Drawing.Point(24, 20);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(223, 41);
            this.title.TabIndex = 0;
            this.title.Text = "Добавить запись";

            // Coordinates/styles
            int lx = 24, tx = 300, y = 110, dy = 48, w = 370;
            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font tf = new System.Drawing.Font("Segoe UI", 11F);

            // Partner
            this.lblPartner.AutoSize = true; this.lblPartner.Font = lf; this.lblPartner.Location = new System.Drawing.Point(lx, y); this.lblPartner.Text = "PartnerID:";
            this.cbPartner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbPartner.Font = tf; this.cbPartner.Location = new System.Drawing.Point(tx, y - 3); this.cbPartner.Size = new System.Drawing.Size(w, 28);
            this.cbPartner.Items.AddRange(new object[] {"1","2","3"});

            // Product
            y += dy; this.lblProduct.AutoSize = true; this.lblProduct.Font = lf; this.lblProduct.Location = new System.Drawing.Point(lx, y); this.lblProduct.Text = "ProductID:";
            this.cbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbProduct.Font = tf; this.cbProduct.Location = new System.Drawing.Point(tx, y - 3); this.cbProduct.Size = new System.Drawing.Size(w, 28);
            this.cbProduct.Items.AddRange(new object[] {"1","2","3"});

            // Employee
            y += dy; this.lblEmployee.AutoSize = true; this.lblEmployee.Font = lf; this.lblEmployee.Location = new System.Drawing.Point(lx, y); this.lblEmployee.Text = "EmployeeID:";
            this.cbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbEmployee.Font = tf; this.cbEmployee.Location = new System.Drawing.Point(tx, y - 3); this.cbEmployee.Size = new System.Drawing.Size(w, 28);
            this.cbEmployee.Items.AddRange(new object[] {"1","2","3"});

            // Quantity
            y += dy; this.lblQty.AutoSize = true; this.lblQty.Font = lf; this.lblQty.Location = new System.Drawing.Point(lx, y); this.lblQty.Text = "Quantity:";
            this.numQty.Font = tf; this.numQty.Location = new System.Drawing.Point(tx, y - 3); this.numQty.Maximum = 1000000; this.numQty.Minimum = 1; this.numQty.Value = 1; this.numQty.Size = new System.Drawing.Size(160, 27);

            // Date
            y += dy; this.lblDate.AutoSize = true; this.lblDate.Font = lf; this.lblDate.Location = new System.Drawing.Point(lx, y); this.lblDate.Text = "SaleDate:";
            this.dateSale.Font = tf; this.dateSale.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dateSale.CustomFormat = "dd.MM.yyyy"; this.dateSale.Location = new System.Drawing.Point(tx, y - 3); this.dateSale.Size = new System.Drawing.Size(160, 27);

            // Buttons
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(300, y + 60);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 44);
            this.btnSave.TabIndex = 100;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(233, 83, 83);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(470, y + 60);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 44);
            this.btnCancel.TabIndex = 101;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 232, 211);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(720, 380);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dateSale);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.cbEmployee);
            this.Controls.Add(this.cbProduct);
            this.Controls.Add(this.cbPartner);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.lblPartner);
            this.Controls.Add(this.header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SalesEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Запись";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label lblPartner;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cbPartner;
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.ComboBox cbEmployee;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.DateTimePicker dateSale;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}


