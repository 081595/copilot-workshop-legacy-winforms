using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class BomExplorerForm : Form
    {
        public BomExplorerForm()
        {
            InitializeComponent();
        }

        private void btnExpand_Click(object sender, EventArgs e)
        {
            int productId;
            if (!int.TryParse(txtProductId.Text, out productId))
            {
                MessageBox.Show("請輸入產品 ID");
                return;
            }
            this.Cursor = Cursors.WaitCursor;
            tvBom.Nodes.Clear();
            string productName = Convert.ToString(DbHelper.ExecuteScalar("SELECT Name FROM Production.Product WHERE ProductID = " + productId));
            TreeNode root = tvBom.Nodes.Add(productId + " " + productName);
            Dictionary<int, TreeNode> nodes = new Dictionary<int, TreeNode>();
            nodes[productId] = root;

            bool whereUsed = rdoWhereUsed.Checked;
            string proc = whereUsed ? "dbo.uspGetWhereUsedProductID" : "dbo.uspGetBillOfMaterials";
            DataTable rows = DbHelper.ExecuteProcedure(proc, new SqlParameter[] {
                new SqlParameter("@StartProductID", productId),
                new SqlParameter("@CheckDate", dtpCheckDate.Value.Date) });

            foreach (DataRow r in rows.Rows)
            {
                int parentId = whereUsed ? Convert.ToInt32(r["ComponentID"]) : Convert.ToInt32(r["ProductAssemblyID"]);
                int childId = whereUsed ? Convert.ToInt32(r["ProductAssemblyID"]) : Convert.ToInt32(r["ComponentID"]);
                string text = childId + " " + r["ComponentDesc"] + "  數量 " + Convert.ToDouble(r["TotalQuantity"]).ToString("0.##") + "  階層 " + r["BOMLevel"];
                TreeNode parent;
                if (!nodes.TryGetValue(parentId, out parent)) parent = root;
                nodes[childId] = parent.Nodes.Add(text);
            }
            root.ExpandAll();
            lblStatus.Text = (whereUsed ? "使用處 " : "元件 ") + rows.Rows.Count + " 筆";
            this.Cursor = Cursors.Default;
        }
    }
}
