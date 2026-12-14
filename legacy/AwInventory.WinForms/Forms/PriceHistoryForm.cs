using System;
using System.Windows.Forms;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class PriceHistoryForm : Form
    {
        public PriceHistoryForm()
        {
            InitializeComponent();
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            dgvListPrice.DataSource = DbHelper.GetDataTable("SELECT StartDate, EndDate, ListPrice FROM Production.ProductListPriceHistory WHERE ProductID = " + txtProductId.Text + " ORDER BY StartDate");
            dgvCost.DataSource = DbHelper.GetDataTable("SELECT StartDate, EndDate, StandardCost FROM Production.ProductCostHistory WHERE ProductID = " + txtProductId.Text + " ORDER BY StartDate");
        }

        private void btnPriceAt_Click(object sender, EventArgs e)
        {
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            object price = DbHelper.ExecuteScalar("SELECT dbo.ufnGetProductListPrice(" + txtProductId.Text + ", '" + date + "')");
            object cost = DbHelper.ExecuteScalar("SELECT dbo.ufnGetProductStandardCost(" + txtProductId.Text + ", '" + date + "')");
            lblPriceAtDate.Text = date + " 定價：" + (price == null || price == DBNull.Value ? "無" : Convert.ToDouble(price).ToString("0.00"))
                + "　成本：" + (cost == null || cost == DBNull.Value ? "無" : Convert.ToDouble(cost).ToString("0.00"));
        }
    }
}
