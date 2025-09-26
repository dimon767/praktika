namespace WindowsFormsApp2
{
    partial class MaterialsCalculatorForm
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
            this.lblProductType = new System.Windows.Forms.Label();
            this.cbProductType = new System.Windows.Forms.ComboBox();
            this.lblMaterialType = new System.Windows.Forms.Label();
            this.cbMaterialType = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblParam1 = new System.Windows.Forms.Label();
            this.numParam1 = new System.Windows.Forms.NumericUpDown();
            this.lblParam2 = new System.Windows.Forms.Label();
            this.numParam2 = new System.Windows.Forms.NumericUpDown();
            this.result = new System.Windows.Forms.Label();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam2)).BeginInit();
            this.SuspendLayout();

            // header
            this.header.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.header.Controls.Add(this.title);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(760, 80);
            this.header.TabIndex = 0;

            // title
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Location = new System.Drawing.Point(24, 20);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(347, 41);
            this.title.TabIndex = 0;
            this.title.Text = "Калькулятор материалов";

            // labels and inputs positioning
            int lx = 34, tx = 305, y = 110, dy = 58, w = 300;
            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            // Product Type
            this.lblProductType.AutoSize = true; this.lblProductType.Font = lf; this.lblProductType.Location = new System.Drawing.Point(lx, y); this.lblProductType.Text = "Тип продукции:";
            this.cbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbProductType.Location = new System.Drawing.Point(tx, y - 4); this.cbProductType.Size = new System.Drawing.Size(w, 29); this.cbProductType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbProductType.Items.AddRange(new object[] {"1 - Ламинат", "2 - Плитка", "3 - Панель"});

            // Material Type
            y += dy; this.lblMaterialType = new System.Windows.Forms.Label(); this.lblMaterialType.AutoSize = true; this.lblMaterialType.Font = lf; this.lblMaterialType.Location = new System.Drawing.Point(lx, y); this.lblMaterialType.Text = "Тип материала:";
            this.cbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbMaterialType.Location = new System.Drawing.Point(tx, y - 4); this.cbMaterialType.Size = new System.Drawing.Size(w, 29); this.cbMaterialType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbMaterialType.Items.AddRange(new object[] {"1 - Древесина", "2 - Камень", "3 - Полимер"});

            // Quantity
            y += dy; this.lblQuantity = new System.Windows.Forms.Label(); this.lblQuantity.AutoSize = true; this.lblQuantity.Font = lf; this.lblQuantity.Location = new System.Drawing.Point(lx, y); this.lblQuantity.Text = "Количество продукции:";
            this.numQuantity.Location = new System.Drawing.Point(tx, y - 4); this.numQuantity.Maximum = 100000; this.numQuantity.Minimum = 1; this.numQuantity.Value = 1; this.numQuantity.Size = new System.Drawing.Size(160, 29); this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Param1
            y += dy; this.lblParam1 = new System.Windows.Forms.Label(); this.lblParam1.AutoSize = true; this.lblParam1.Font = lf; this.lblParam1.Location = new System.Drawing.Point(lx, y); this.lblParam1.Text = "Параметр продукции 1:";
            this.numParam1.DecimalPlaces = 2; this.numParam1.Increment = 0.1M; this.numParam1.Location = new System.Drawing.Point(tx, y - 4); this.numParam1.Maximum = 100000; this.numParam1.Minimum = 0.01M; this.numParam1.Value = 1; this.numParam1.Size = new System.Drawing.Size(160, 29); this.numParam1.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Param2
            y += dy; this.lblParam2 = new System.Windows.Forms.Label(); this.lblParam2.AutoSize = true; this.lblParam2.Font = lf; this.lblParam2.Location = new System.Drawing.Point(lx, y); this.lblParam2.Text = "Параметр продукции 2:";
            this.numParam2.DecimalPlaces = 2; this.numParam2.Increment = 0.1M; this.numParam2.Location = new System.Drawing.Point(tx, y - 4); this.numParam2.Maximum = 100000; this.numParam2.Minimum = 0.01M; this.numParam2.Value = 1; this.numParam2.Size = new System.Drawing.Size(160, 29); this.numParam2.Font = new System.Drawing.Font("Segoe UI", 12F);

            // result
            this.result.AutoSize = true;
            this.result.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.result.ForeColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.result.Location = new System.Drawing.Point(32, y + 56);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(496, 30);
            this.result.TabIndex = 50;
            this.result.Text = "Необходимое количество материала: 0 единиц";

            // Buttons
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalc.ForeColor = System.Drawing.Color.White;
            this.btnCalc.Location = new System.Drawing.Point(305, y + 110);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(150, 44);
            this.btnCalc.TabIndex = 100;
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(465, y + 110);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 44);
            this.btnClose.TabIndex = 101;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 232, 211);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.result);
            this.Controls.Add(this.numParam2);
            this.Controls.Add(this.lblParam2);
            this.Controls.Add(this.numParam1);
            this.Controls.Add(this.lblParam1);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cbMaterialType);
            this.Controls.Add(this.lblMaterialType);
            this.Controls.Add(this.cbProductType);
            this.Controls.Add(this.lblProductType);
            this.Controls.Add(this.header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MaterialsCalculatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Калькулятор материалов";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.ComboBox cbProductType;
        private System.Windows.Forms.Label lblMaterialType;
        private System.Windows.Forms.ComboBox cbMaterialType;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblParam1;
        private System.Windows.Forms.NumericUpDown numParam1;
        private System.Windows.Forms.Label lblParam2;
        private System.Windows.Forms.NumericUpDown numParam2;
        private System.Windows.Forms.Label result;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnClose;
    }
}


