using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class SalesEditForm : Form
    {
        public DataRow ResultRow { get; private set; }

        public SalesEditForm()
        {
            InitializeComponent();
            dateSale.Value = DateTime.Today;
        }

        public void SetTitle(string text)
        {
            title.Text = text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbPartner.SelectedItem == null || cbProduct.SelectedItem == null || cbEmployee.SelectedItem == null)
            {
                MessageBox.Show("Выберите PartnerID, ProductID и EmployeeID", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable schema = new DataTable();
            schema.Columns.Add("SaleID", typeof(int));
            schema.Columns.Add("PartnerID", typeof(int));
            schema.Columns.Add("ProductID", typeof(int));
            schema.Columns.Add("EmployeeID", typeof(int));
            schema.Columns.Add("Quantity", typeof(int));
            schema.Columns.Add("SaleDate", typeof(DateTime));

            DataRow row = schema.NewRow();
            row["SaleID"] = 0;
            row["PartnerID"] = int.Parse(cbPartner.SelectedItem.ToString());
            row["ProductID"] = int.Parse(cbProduct.SelectedItem.ToString());
            row["EmployeeID"] = int.Parse(cbEmployee.SelectedItem.ToString());
            row["Quantity"] = Convert.ToInt32(numQty.Value);
            row["SaleDate"] = dateSale.Value.Date;

            ResultRow = row;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}


