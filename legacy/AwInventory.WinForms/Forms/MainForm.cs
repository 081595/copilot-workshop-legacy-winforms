using System;
using System.Windows.Forms;
using AwInventory.WinForms.Common;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(MainForm_Load);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            object count = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Production.Product");
            if (count == null)
                lblStatus.Text = "無法連線到 " + DbHelper.ServerName + "，請檢查 TKU_LEGACY_SQL_* 環境變數";
            else
                lblStatus.Text = "已連線：" + DbHelper.ServerName + "，產品 " + count.ToString() + " 筆";
        }

        private void btnProducts_Click(object sender, EventArgs e) { new ProductListForm().Show(); }

        private void btnNewProduct_Click(object sender, EventArgs e)
        {
            AppState.SelectedProductId = 0;
            new ProductEditForm().ShowDialog();
        }

        private void btnInventory_Click(object sender, EventArgs e) { new InventoryForm().Show(); }
        private void btnReorder_Click(object sender, EventArgs e) { new ReorderReportForm().Show(); }
        private void btnBom_Click(object sender, EventArgs e) { new BomExplorerForm().Show(); }
        private void btnPrice_Click(object sender, EventArgs e) { new PriceHistoryForm().Show(); }

        private void mnuProducts_Click(object sender, EventArgs e) { btnProducts_Click(sender, e); }
        private void mnuInventory_Click(object sender, EventArgs e) { btnInventory_Click(sender, e); }
        private void mnuReorder_Click(object sender, EventArgs e) { btnReorder_Click(sender, e); }
        private void mnuBom_Click(object sender, EventArgs e) { btnBom_Click(sender, e); }
        private void mnuPrice_Click(object sender, EventArgs e) { btnPrice_Click(sender, e); }
        private void mnuExit_Click(object sender, EventArgs e) { Application.Exit(); }
    }
}
