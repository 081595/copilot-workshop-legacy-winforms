using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class InventoryForm : Form
    {
        public InventoryForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(InventoryForm_Load);
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            DataTable locations = DbHelper.GetDataTable("SELECT LocationID, Name FROM Production.Location ORDER BY LocationID");
            cboLocation.DisplayMember = "Name";
            cboLocation.ValueMember = "LocationID";
            cboLocation.DataSource = locations;
            cboLocation.SelectedValue = (short)6;
        }

        private void cboLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void LoadInventory()
        {
            if (cboLocation.SelectedValue == null || cboLocation.SelectedValue is DataRowView) return;
            SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT i.ProductID, p.Name, i.Shelf, i.Bin, i.Quantity, dbo.ufnGetStock(i.ProductID) AS StockAtMisc FROM Production.ProductInventory i JOIN Production.Product p ON p.ProductID = i.ProductID WHERE i.LocationID = " + cboLocation.SelectedValue.ToString() + " ORDER BY p.Name", conn);
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            dgvInventory.DataSource = table;
            conn.Close();
            lblStock.Text = "此庫位共 " + table.Rows.Count + " 項產品";
        }

        private void btnAdjust_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("請先選擇一筆庫存");
                return;
            }
            int productId = Convert.ToInt32(dgvInventory.CurrentRow.Cells["ProductID"].Value);
            int oldQty = Convert.ToInt32(dgvInventory.CurrentRow.Cells["Quantity"].Value);
            int newQty = (int)nudQuantity.Value;
            if (Math.Abs(newQty - oldQty) > 500)
            {
                if (MessageBox.Show("數量變動超過 500，確定要調整嗎？", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(DbHelper.ConnectionString);
                conn.Open();
                SqlCommand cmd = new SqlCommand("dbo.uspLabAdjustInventory", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@LocationID", Convert.ToInt16(cboLocation.SelectedValue));
                cmd.Parameters.AddWithValue("@NewQuantity", (short)newQty);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "調整失敗");
                return;
            }
            LoadInventory();
        }
    }
}
