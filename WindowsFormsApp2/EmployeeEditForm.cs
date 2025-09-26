using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class EmployeeEditForm : Form
    {
        public DataRow ResultRow { get; private set; }

        public EmployeeEditForm()
        {
            InitializeComponent();
            dateHire.Value = DateTime.Today;
        }

        public void SetTitle(string text)
        {
            title.Text = text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите полное имя", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            ResultRow = CreateRow();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private DataRow CreateRow()
        {
            DataTable schema = new DataTable();
            schema.Columns.Add("EmployeeID", typeof(int));
            schema.Columns.Add("FullName", typeof(string));
            schema.Columns.Add("Position", typeof(string));
            schema.Columns.Add("Department", typeof(string));
            schema.Columns.Add("HireDate", typeof(DateTime));
            schema.Columns.Add("Salary", typeof(decimal));
            schema.Columns.Add("Phone", typeof(string));
            schema.Columns.Add("Email", typeof(string));

            DataRow row = schema.NewRow();
            row["EmployeeID"] = 0; // заполним позже в вызывающем коде
            row["FullName"] = txtFullName.Text.Trim();
            row["Position"] = txtPosition.Text.Trim();
            row["Department"] = txtDepartment.Text.Trim();
            row["HireDate"] = dateHire.Value.Date;
            row["Salary"] = numSalary.Value;
            row["Phone"] = txtPhone.Text.Trim();
            row["Email"] = txtEmail.Text.Trim();
            return row;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}


