using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AwInventory.WinForms.Common;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class ProductListForm : Form
    {
        private SqlDataAdapter adapter;
        private DataTable products;

        public ProductListForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(ProductListForm_Load);
        }

        private void ProductListForm_Load(object sender, EventArgs e)
        {
            DataTable categories = DbHelper.GetDataTable("SELECT ProductCategoryID, Name FROM Production.ProductCategory ORDER BY Name");
            DataRow all = categories.NewRow();
            all["ProductCategoryID"] = 0;
            all["Name"] = Constants.AllItems;
            categories.Rows.InsertAt(all, 0);
            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "ProductCategoryID";
            cboCategory.DataSource = categories;
            cboColor.SelectedIndex = 0;
            btnSearch_Click(sender, e);
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int categoryId = 0;
            if (cboCategory.SelectedValue is int) categoryId = (int)cboCategory.SelectedValue;
            DataTable subs = DbHelper.GetDataTable("SELECT ProductSubcategoryID, Name FROM Production.ProductSubcategory WHERE ProductCategoryID = " + categoryId + " ORDER BY Name");
            DataRow all = subs.NewRow();
            all["ProductSubcategoryID"] = 0;
            all["Name"] = "(全部)";
            subs.Rows.InsertAt(all, 0);
            cboSubcategory.DisplayMember = "Name";
            cboSubcategory.ValueMember = "ProductSubcategoryID";
            cboSubcategory.DataSource = subs;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "SELECT ProductID, Name, ProductNumber, Color, StandardCost, ListPrice, SafetyStockLevel, ReorderPoint, ProductSubcategoryID FROM Production.Product WHERE Name LIKE '%" + txtName.Text + "%'";
            if (cboColor.SelectedIndex > 0)
                sql = sql + " AND Color = '" + cboColor.Text + "'";
            if (cboSubcategory.SelectedValue is int && (int)cboSubcategory.SelectedValue > 0)
                sql = sql + " AND ProductSubcategoryID = " + cboSubcategory.SelectedValue.ToString();
            else if (cboCategory.SelectedValue is int && (int)cboCategory.SelectedValue > 0)
                sql = sql + " AND ProductSubcategoryID IN (SELECT ProductSubcategoryID FROM Production.ProductSubcategory WHERE ProductCategoryID = " + cboCategory.SelectedValue.ToString() + ")";
            sql = sql + " ORDER BY Name";

            try
            {
                adapter = new SqlDataAdapter(sql, DbHelper.ConnectionString);
                new SqlCommandBuilder(adapter);
                products = new DataTable();
                adapter.Fill(products);
                dgvProducts.DataSource = products;
                dgvProducts.Columns[0].ReadOnly = true;
                lblCount.Text = "共 " + products.Rows.Count + " 筆";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (adapter == null) return;
            try
            {
                int rows = adapter.Update(products);
                MessageBox.Show("已儲存 " + rows + " 筆變更");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "儲存失敗");
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnEdit_Click(sender, e);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            AppState.SelectedProductId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
            if (new ProductEditForm().ShowDialog() == DialogResult.OK)
                btnSearch_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AppState.SelectedProductId = 0;
            if (new ProductEditForm().ShowDialog() == DialogResult.OK)
                btnSearch_Click(sender, e);
        }
    }
}
