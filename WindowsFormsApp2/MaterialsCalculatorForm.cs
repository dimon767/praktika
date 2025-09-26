using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MaterialsCalculatorForm : Form
    {
        public MaterialsCalculatorForm()
        {
            InitializeComponent();
            cbProductType.SelectedIndex = 0;
            cbMaterialType.SelectedIndex = 0;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // Простая уникальная формула: материал = qty * (p1 + p2) * коэффициент вида продукции * коэффициент материала
            decimal qty = numQuantity.Value;
            decimal p1 = numParam1.Value;
            decimal p2 = numParam2.Value;
            decimal kProduct = 1m + cbProductType.SelectedIndex * 0.25m;   // 1.00, 1.25, 1.50
            decimal kMaterial = 1m + cbMaterialType.SelectedIndex * 0.15m; // 1.00, 1.15, 1.30

            decimal material = qty * (p1 + p2) * kProduct * kMaterial / 1.0m;
            result.Text = $"Необходимое количество материала: {material:0.##} единиц";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


