using System;
using System.Data;
using System.Windows.Forms;
using AwInventory.WinForms.Common;
using AwInventory.WinForms.Data;

namespace AwInventory.WinForms.Forms
{
    public partial class ProductEditForm : Form
    {
        public ProductEditForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(ProductEditForm_Load);
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            DataTable subs = DbHelper.GetDataTable("SELECT ProductSubcategoryID, Name FROM Production.ProductSubcategory ORDER BY Name");
            DataRow none = subs.NewRow();
            none["ProductSubcategoryID"] = 0;
            none["Name"] = "(無)";
            subs.Rows.InsertAt(none, 0);
            cboSubcategory.DisplayMember = "Name";
            cboSubcategory.ValueMember = "ProductSubcategoryID";
            cboSubcategory.DataSource = subs;

            DataTable units = DbHelper.GetDataTable("SELECT UnitMeasureCode, RTRIM(UnitMeasureCode) + ' - ' + Name AS Display FROM Production.UnitMeasure ORDER BY Name");
            DataRow noUnit = units.NewRow();
            noUnit["UnitMeasureCode"] = "";
            noUnit["Display"] = "(無)";
            units.Rows.InsertAt(noUnit, 0);
            cboWeightUnit.DisplayMember = "Display";
            cboWeightUnit.ValueMember = "UnitMeasureCode";
            cboWeightUnit.DataSource = units;

            if (AppState.SelectedProductId == 0)
            {
                this.Text = "新增產品";
                dtpSellStart.Value = DateTime.Today;
                return;
            }

            this.Text = "編輯產品 #" + AppState.SelectedProductId;
            DataTable t = DbHelper.GetDataTable("SELECT * FROM Production.Product WHERE ProductID = " + AppState.SelectedProductId);
            if (t.Rows.Count == 0) return;
            DataRow r = t.Rows[0];
            txtName.Text = r["Name"].ToString();
            txtNumber.Text = r["ProductNumber"].ToString();
            txtColor.Text = r["Color"].ToString();
            txtStandardCost.Text = Convert.ToDouble(r["StandardCost"]).ToString("0.00");
            txtListPrice.Text = Convert.ToDouble(r["ListPrice"]).ToString("0.00");
            txtSafety.Text = r["SafetyStockLevel"].ToString();
            txtReorder.Text = r["ReorderPoint"].ToString();
            txtSize.Text = r["Size"].ToString();
            txtWeight.Text = r["Weight"] == DBNull.Value ? "" : Convert.ToDouble(r["Weight"]).ToString("0.00");
            if (r["ProductSubcategoryID"] != DBNull.Value) cboSubcategory.SelectedValue = r["ProductSubcategoryID"];
            if (r["WeightUnitMeasureCode"] != DBNull.Value) cboWeightUnit.SelectedValue = r["WeightUnitMeasureCode"];
            dtpSellStart.Value = (DateTime)r["SellStartDate"];
            btnCalc_Click(sender, e);
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double cost = 0, price = 0;
            double.TryParse(txtStandardCost.Text, out cost);
            double.TryParse(txtListPrice.Text, out price);
            if (price == 0)
            {
                lblMargin.Text = "毛利：-";
                return;
            }
            double margin = price - cost;
            double rate = margin / price * 100;
            lblMargin.Text = "毛利：" + margin.ToString("0.00") + "（毛利率 " + rate.ToString("0.0") + "%）";
            if (rate < 10) lblMargin.ForeColor = System.Drawing.Color.Red;
            else lblMargin.ForeColor = System.Drawing.Color.DarkBlue;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtNumber.Text.Trim() == "")
            {
                MessageBox.Show("產品名稱與產品編號必填");
                return;
            }
            double cost, price;
            if (!double.TryParse(txtStandardCost.Text, out cost) || !double.TryParse(txtListPrice.Text, out price))
            {
                MessageBox.Show("成本與定價必須是數字");
                return;
            }
            if (price < cost)
            {
                if (MessageBox.Show("定價低於成本，確定要儲存嗎？", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            }
            int safety, reorder;
            if (!int.TryParse(txtSafety.Text, out safety) || !int.TryParse(txtReorder.Text, out reorder) || safety < 0 || reorder < 0)
            {
                MessageBox.Show("安全庫存與再訂購點必須是 0 以上的整數");
                return;
            }

            string color = txtColor.Text.Trim() == "" ? "NULL" : "'" + txtColor.Text + "'";
            string size = txtSize.Text.Trim() == "" ? "NULL" : "'" + txtSize.Text + "'";
            string weight = txtWeight.Text.Trim() == "" ? "NULL" : txtWeight.Text;
            string unit = cboWeightUnit.SelectedValue == null || cboWeightUnit.SelectedValue.ToString() == "" ? "NULL" : "'" + cboWeightUnit.SelectedValue.ToString() + "'";
            string sub = cboSubcategory.SelectedValue is int && (int)cboSubcategory.SelectedValue > 0 ? cboSubcategory.SelectedValue.ToString() : "NULL";
            string sellStart = "'" + dtpSellStart.Value.ToString("yyyy-MM-dd") + "'";

            string sql;
            if (AppState.SelectedProductId == 0)
            {
                sql = "INSERT INTO Production.Product (Name, ProductNumber, Color, StandardCost, ListPrice, SafetyStockLevel, ReorderPoint, Size, Weight, WeightUnitMeasureCode, ProductSubcategoryID, DaysToManufacture, SellStartDate) VALUES ('"
                    + txtName.Text + "', '" + txtNumber.Text + "', " + color + ", " + cost + ", " + price + ", " + safety + ", " + reorder + ", "
                    + size + ", " + weight + ", " + unit + ", " + sub + ", 0, " + sellStart + ")";
            }
            else
            {
                sql = "UPDATE Production.Product SET Name = '" + txtName.Text + "', ProductNumber = '" + txtNumber.Text + "', Color = " + color
                    + ", StandardCost = " + cost + ", ListPrice = " + price + ", SafetyStockLevel = " + safety + ", ReorderPoint = " + reorder
                    + ", Size = " + size + ", Weight = " + weight + ", WeightUnitMeasureCode = " + unit + ", ProductSubcategoryID = " + sub
                    + ", SellStartDate = " + sellStart + ", ModifiedDate = GETDATE() WHERE ProductID = " + AppState.SelectedProductId;
            }

            try
            {
                DbHelper.ExecuteNonQuery(sql);
                MessageBox.Show("儲存完成");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "儲存失敗");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
