namespace WindowsFormsApp2
{
    partial class EmployeeEditForm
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
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblHireDate = new System.Windows.Forms.Label();
            this.dateHire = new System.Windows.Forms.DateTimePicker();
            this.lblSalary = new System.Windows.Forms.Label();
            this.numSalary = new System.Windows.Forms.NumericUpDown();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).BeginInit();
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
            this.title.Size = new System.Drawing.Size(223, 41);
            this.title.TabIndex = 0;
            this.title.Text = "Добавить запись";

            // Labels/inputs
            int lx = 28, tx = 315, y = 110, dy = 48, w = 420;
            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font tf = new System.Drawing.Font("Segoe UI", 11F);

            // FullName
            this.lblFullName.AutoSize = true; this.lblFullName.Font = lf; this.lblFullName.Location = new System.Drawing.Point(lx, y); this.lblFullName.Text = "FullName:";
            this.txtFullName.Font = tf; this.txtFullName.Location = new System.Drawing.Point(tx, y - 3); this.txtFullName.Size = new System.Drawing.Size(w, 27);

            // Position
            y += dy; this.lblPosition = new System.Windows.Forms.Label(); this.lblPosition.AutoSize = true; this.lblPosition.Font = lf; this.lblPosition.Location = new System.Drawing.Point(lx, y); this.lblPosition.Text = "Position:";
            this.txtPosition.Font = tf; this.txtPosition.Location = new System.Drawing.Point(tx, y - 3); this.txtPosition.Size = new System.Drawing.Size(w, 27);

            // Department
            y += dy; this.lblDepartment = new System.Windows.Forms.Label(); this.lblDepartment.AutoSize = true; this.lblDepartment.Font = lf; this.lblDepartment.Location = new System.Drawing.Point(lx, y); this.lblDepartment.Text = "Department:";
            this.txtDepartment.Font = tf; this.txtDepartment.Location = new System.Drawing.Point(tx, y - 3); this.txtDepartment.Size = new System.Drawing.Size(w, 27);

            // HireDate
            y += dy; this.lblHireDate = new System.Windows.Forms.Label(); this.lblHireDate.AutoSize = true; this.lblHireDate.Font = lf; this.lblHireDate.Location = new System.Drawing.Point(lx, y); this.lblHireDate.Text = "HireDate:";
            this.dateHire.Font = tf; this.dateHire.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dateHire.CustomFormat = "dd.MM.yyyy"; this.dateHire.Location = new System.Drawing.Point(tx, y - 3); this.dateHire.Size = new System.Drawing.Size(160, 27);

            // Salary
            y += dy; this.lblSalary = new System.Windows.Forms.Label(); this.lblSalary.AutoSize = true; this.lblSalary.Font = lf; this.lblSalary.Location = new System.Drawing.Point(lx, y); this.lblSalary.Text = "Salary:";
            this.numSalary.DecimalPlaces = 2; this.numSalary.Maximum = 100000000; this.numSalary.Increment = 100; this.numSalary.Font = tf; this.numSalary.Location = new System.Drawing.Point(tx, y - 3); this.numSalary.Size = new System.Drawing.Size(200, 27);

            // Phone
            y += dy; this.lblPhone = new System.Windows.Forms.Label(); this.lblPhone.AutoSize = true; this.lblPhone.Font = lf; this.lblPhone.Location = new System.Drawing.Point(lx, y); this.lblPhone.Text = "Phone:";
            this.txtPhone.Font = tf; this.txtPhone.Location = new System.Drawing.Point(tx, y - 3); this.txtPhone.Size = new System.Drawing.Size(w, 27);

            // Email
            y += dy; this.lblEmail = new System.Windows.Forms.Label(); this.lblEmail.AutoSize = true; this.lblEmail.Font = lf; this.lblEmail.Location = new System.Drawing.Point(lx, y); this.lblEmail.Text = "Email:";
            this.txtEmail.Font = tf; this.txtEmail.Location = new System.Drawing.Point(tx, y - 3); this.txtEmail.Size = new System.Drawing.Size(w, 27);

            // Buttons
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(315, y + 60);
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
            this.btnCancel.Location = new System.Drawing.Point(485, y + 60);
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
            this.ClientSize = new System.Drawing.Size(760, 430);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.numSalary);
            this.Controls.Add(this.lblSalary);
            this.Controls.Add(this.dateHire);
            this.Controls.Add(this.lblHireDate);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmployeeEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Запись";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dateHire;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.NumericUpDown numSalary;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}


