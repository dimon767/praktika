using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class SalesHistoryForm : Form
    {
        private readonly DataTable sourceSales;
        private readonly string partnerTitle;

        public SalesHistoryForm(DataTable salesSource, string headerTitle)
        {
            InitializeComponent();
            sourceSales = salesSource;
            partnerTitle = headerTitle;
        }

        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {
            title.Text = $"История реализации - {partnerTitle}";
            SetupColumns();
            Recalculate();
        }

        private void SetupColumns()
        {
            if (list.Columns.Count == 0)
            {
                list.Columns.Add("SaleID", 80);
                list.Columns.Add("PartnerID", 90);
                list.Columns.Add("ProductID", 90);
                list.Columns.Add("EmployeeID", 90);
                list.Columns.Add("Quantity", 90);
                list.Columns.Add("SaleDate", 120);
            }
        }

        private void Recalculate()
        {
            list.Items.Clear();
            decimal totalAmount = 0m; // здесь можно умножать на цену, если она есть

            if (sourceSales != null)
            {
                foreach (DataRow row in sourceSales.Rows)
                {
                    ListViewItem item = new ListViewItem(row["SaleID"].ToString());
                    item.SubItems.Add(row["PartnerID"].ToString());
                    item.SubItems.Add(row["ProductID"].ToString());
                    item.SubItems.Add(row["EmployeeID"].ToString());
                    item.SubItems.Add(row["Quantity"].ToString());
                    DateTime date = Convert.ToDateTime(row["SaleDate"]);
                    item.SubItems.Add(date.ToString("dd.MM.yyyy"));
                    list.Items.Add(item);

                    // Пример расчёта: добавим количество как сумму
                    totalAmount += Convert.ToDecimal(row["Quantity"]);
                }
            }

            decimal rate = GetDiscountRate(totalAmount);
            decimal discount = totalAmount * rate / 100m;
            lblTotalSales.Text = $"Общий объем продаж: {totalAmount:0.00} ₽";
            lblRate.Text = $"Размер скидки: {rate}% (Стандартный партнер)";
            lblDiscountSum.Text = $"Сумма скидки: {discount:0.00} ₽";
            status.Text = $"Всего записей: {list.Items.Count}";
        }

        private decimal GetDiscountRate(decimal total)
        {
            if (total >= 100000) return 10;
            if (total >= 50000) return 7;
            if (total >= 10000) return 5;
            return 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


