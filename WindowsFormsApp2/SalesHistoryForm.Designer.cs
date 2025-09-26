namespace WindowsFormsApp2
{
    partial class SalesHistoryForm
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
            this.groupDiscount = new System.Windows.Forms.GroupBox();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblDiscountSum = new System.Windows.Forms.Label();
            this.list = new System.Windows.Forms.ListView();
            this.status = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            this.groupDiscount.SuspendLayout();
            this.SuspendLayout();

            // header
            this.header.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.header.Controls.Add(this.title);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(980, 70);
            this.header.TabIndex = 0;

            // title
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.White;
            this.title.Location = new System.Drawing.Point(20, 18);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(379, 37);
            this.title.TabIndex = 0;
            this.title.Text = "История реализации - Партнер";

            // groupDiscount
            this.groupDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupDiscount.Controls.Add(this.lblDiscountSum);
            this.groupDiscount.Controls.Add(this.lblRate);
            this.groupDiscount.Controls.Add(this.lblTotalSales);
            this.groupDiscount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupDiscount.Location = new System.Drawing.Point(20, 86);
            this.groupDiscount.Name = "groupDiscount";
            this.groupDiscount.Size = new System.Drawing.Size(940, 100);
            this.groupDiscount.TabIndex = 1;
            this.groupDiscount.TabStop = false;
            this.groupDiscount.Text = "Информация о скидке";

            // labels inside
            this.lblTotalSales.AutoSize = true; this.lblTotalSales.Location = new System.Drawing.Point(16, 32); this.lblTotalSales.Text = "Общий объем продаж: 0,00 ₽";
            this.lblRate.AutoSize = true; this.lblRate.ForeColor = System.Drawing.Color.SeaGreen; this.lblRate.Location = new System.Drawing.Point(490, 32); this.lblRate.Text = "Размер скидки: 0% (Стандартный партнер)";
            this.lblDiscountSum.AutoSize = true; this.lblDiscountSum.ForeColor = System.Drawing.Color.SeaGreen; this.lblDiscountSum.Location = new System.Drawing.Point(490, 61); this.lblDiscountSum.Text = "Сумма скидки: 0,00 ₽";

            // list
            this.list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.list.FullRowSelect = true;
            this.list.GridLines = true;
            this.list.HideSelection = false;
            this.list.Location = new System.Drawing.Point(20, 196);
            this.list.MultiSelect = false;
            this.list.Name = "list";
            this.list.Size = new System.Drawing.Size(940, 380);
            this.list.TabIndex = 2;
            this.list.View = System.Windows.Forms.View.Details;

            // status
            this.status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.status.AutoSize = true;
            this.status.Location = new System.Drawing.Point(20, 585);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(92, 13);
            this.status.TabIndex = 3;
            this.status.Text = "Всего записей: 0";

            // buttons
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(780, 574);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(876, 574);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(84, 32);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 232, 211);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(980, 620);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.status);
            this.Controls.Add(this.list);
            this.Controls.Add(this.groupDiscount);
            this.Controls.Add(this.header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SalesHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "История реализации";
            this.Load += new System.EventHandler(this.SalesHistoryForm_Load);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.groupDiscount.ResumeLayout(false);
            this.groupDiscount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.GroupBox groupDiscount;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblDiscountSum;
        private System.Windows.Forms.ListView list;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBack;
    }
}


