using System;
using System.Data;
using System.Windows.Forms;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class ReorderReportForm : Form
    {
        public ReorderReportForm()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            DataTable products = DbHelper.GetDataTable("SELECT ProductID, Name, ProductNumber, ReorderPoint, SafetyStockLevel FROM Production.Product WHERE SellEndDate IS NULL ORDER BY Name");
            DataTable report = new DataTable();
            report.Columns.Add("ProductID", typeof(int));
            report.Columns.Add("Name", typeof(string));
            report.Columns.Add("ProductNumber", typeof(string));
            report.Columns.Add("Stock", typeof(int));
            report.Columns.Add("ReorderPoint", typeof(int));
            report.Columns.Add("SafetyStockLevel", typeof(int));
            report.Columns.Add("Shortage", typeof(int));

            foreach (DataRow p in products.Rows)
            {
                object stock = DbHelper.ExecuteScalar("SELECT ISNULL(SUM(Quantity), 0) FROM Production.ProductInventory WHERE ProductID = " + p["ProductID"]);
                int qty = stock == null ? 0 : Convert.ToInt32(stock);
                int reorderPoint = Convert.ToInt32(p["ReorderPoint"]);
                if (qty < reorderPoint)
                {
                    report.Rows.Add(p["ProductID"], p["Name"], p["ProductNumber"], qty, reorderPoint, p["SafetyStockLevel"], reorderPoint - qty);
                }
            }
            dgvReport.DataSource = report;
            lblSummary.Text = "檢查 " + products.Rows.Count + " 項產品，低於再訂購點 " + report.Rows.Count + " 項";
        }
    }
}
