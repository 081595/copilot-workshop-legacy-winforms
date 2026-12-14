namespace AwInventory.WinForms.Forms
{
    partial class ProductEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblNumber = new System.Windows.Forms.Label();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.lblSubcategory = new System.Windows.Forms.Label();
            this.cboSubcategory = new System.Windows.Forms.ComboBox();
            this.lblStandardCost = new System.Windows.Forms.Label();
            this.txtStandardCost = new System.Windows.Forms.TextBox();
            this.lblListPrice = new System.Windows.Forms.Label();
            this.txtListPrice = new System.Windows.Forms.TextBox();
            this.lblSafety = new System.Windows.Forms.Label();
            this.txtSafety = new System.Windows.Forms.TextBox();
            this.lblReorder = new System.Windows.Forms.Label();
            this.txtReorder = new System.Windows.Forms.TextBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeightUnit = new System.Windows.Forms.Label();
            this.cboWeightUnit = new System.Windows.Forms.ComboBox();
            this.lblSellStart = new System.Windows.Forms.Label();
            this.dtpSellStart = new System.Windows.Forms.DateTimePicker();
            this.lblMargin = new System.Windows.Forms.Label();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 18);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(80, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "產品名稱";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 15);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(250, 23);
            this.txtName.TabIndex = 1;
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(20, 52);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(80, 20);
            this.lblNumber.TabIndex = 2;
            this.lblNumber.Text = "產品編號";
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(120, 49);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(150, 23);
            this.txtNumber.TabIndex = 3;
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(20, 86);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(80, 20);
            this.lblColor.TabIndex = 4;
            this.lblColor.Text = "顏色";
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(120, 83);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(150, 23);
            this.txtColor.TabIndex = 5;
            // 
            // lblSubcategory
            // 
            this.lblSubcategory.AutoSize = true;
            this.lblSubcategory.Location = new System.Drawing.Point(20, 120);
            this.lblSubcategory.Name = "lblSubcategory";
            this.lblSubcategory.Size = new System.Drawing.Size(80, 20);
            this.lblSubcategory.TabIndex = 6;
            this.lblSubcategory.Text = "子類別";
            // 
            // cboSubcategory
            // 
            this.cboSubcategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubcategory.FormattingEnabled = true;
            this.cboSubcategory.Location = new System.Drawing.Point(120, 117);
            this.cboSubcategory.Name = "cboSubcategory";
            this.cboSubcategory.Size = new System.Drawing.Size(250, 23);
            this.cboSubcategory.TabIndex = 7;
            // 
            // lblStandardCost
            // 
            this.lblStandardCost.AutoSize = true;
            this.lblStandardCost.Location = new System.Drawing.Point(20, 154);
            this.lblStandardCost.Name = "lblStandardCost";
            this.lblStandardCost.Size = new System.Drawing.Size(80, 20);
            this.lblStandardCost.TabIndex = 8;
            this.lblStandardCost.Text = "標準成本";
            // 
            // txtStandardCost
            // 
            this.txtStandardCost.Location = new System.Drawing.Point(120, 151);
            this.txtStandardCost.Name = "txtStandardCost";
            this.txtStandardCost.Size = new System.Drawing.Size(120, 23);
            this.txtStandardCost.TabIndex = 9;
            this.txtStandardCost.Text = "0";
            // 
            // lblListPrice
            // 
            this.lblListPrice.AutoSize = true;
            this.lblListPrice.Location = new System.Drawing.Point(280, 154);
            this.lblListPrice.Name = "lblListPrice";
            this.lblListPrice.Size = new System.Drawing.Size(80, 20);
            this.lblListPrice.TabIndex = 10;
            this.lblListPrice.Text = "定價";
            // 
            // txtListPrice
            // 
            this.txtListPrice.Location = new System.Drawing.Point(340, 151);
            this.txtListPrice.Name = "txtListPrice";
            this.txtListPrice.Size = new System.Drawing.Size(120, 23);
            this.txtListPrice.TabIndex = 11;
            this.txtListPrice.Text = "0";
            // 
            // lblSafety
            // 
            this.lblSafety.AutoSize = true;
            this.lblSafety.Location = new System.Drawing.Point(20, 188);
            this.lblSafety.Name = "lblSafety";
            this.lblSafety.Size = new System.Drawing.Size(80, 20);
            this.lblSafety.TabIndex = 12;
            this.lblSafety.Text = "安全庫存";
            // 
            // txtSafety
            // 
            this.txtSafety.Location = new System.Drawing.Point(120, 185);
            this.txtSafety.Name = "txtSafety";
            this.txtSafety.Size = new System.Drawing.Size(120, 23);
            this.txtSafety.TabIndex = 13;
            this.txtSafety.Text = "100";
            // 
            // lblReorder
            // 
            this.lblReorder.AutoSize = true;
            this.lblReorder.Location = new System.Drawing.Point(280, 188);
            this.lblReorder.Name = "lblReorder";
            this.lblReorder.Size = new System.Drawing.Size(80, 20);
            this.lblReorder.TabIndex = 14;
            this.lblReorder.Text = "再訂購點";
            // 
            // txtReorder
            // 
            this.txtReorder.Location = new System.Drawing.Point(340, 185);
            this.txtReorder.Name = "txtReorder";
            this.txtReorder.Size = new System.Drawing.Size(120, 23);
            this.txtReorder.TabIndex = 15;
            this.txtReorder.Text = "75";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(20, 222);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(80, 20);
            this.lblSize.TabIndex = 16;
            this.lblSize.Text = "尺寸";
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(120, 219);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(120, 23);
            this.txtSize.TabIndex = 17;
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Location = new System.Drawing.Point(20, 256);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(80, 20);
            this.lblWeight.TabIndex = 18;
            this.lblWeight.Text = "重量";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(120, 253);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(120, 23);
            this.txtWeight.TabIndex = 19;
            // 
            // lblWeightUnit
            // 
            this.lblWeightUnit.AutoSize = true;
            this.lblWeightUnit.Location = new System.Drawing.Point(280, 256);
            this.lblWeightUnit.Name = "lblWeightUnit";
            this.lblWeightUnit.Size = new System.Drawing.Size(80, 20);
            this.lblWeightUnit.TabIndex = 20;
            this.lblWeightUnit.Text = "重量單位";
            // 
            // cboWeightUnit
            // 
            this.cboWeightUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWeightUnit.FormattingEnabled = true;
            this.cboWeightUnit.Location = new System.Drawing.Point(340, 253);
            this.cboWeightUnit.Name = "cboWeightUnit";
            this.cboWeightUnit.Size = new System.Drawing.Size(160, 23);
            this.cboWeightUnit.TabIndex = 21;
            // 
            // lblSellStart
            // 
            this.lblSellStart.AutoSize = true;
            this.lblSellStart.Location = new System.Drawing.Point(20, 290);
            this.lblSellStart.Name = "lblSellStart";
            this.lblSellStart.Size = new System.Drawing.Size(80, 20);
            this.lblSellStart.TabIndex = 22;
            this.lblSellStart.Text = "開始銷售日";
            // 
            // dtpSellStart
            // 
            this.dtpSellStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSellStart.Location = new System.Drawing.Point(120, 287);
            this.dtpSellStart.Name = "dtpSellStart";
            this.dtpSellStart.Size = new System.Drawing.Size(200, 23);
            this.dtpSellStart.TabIndex = 23;
            // 
            // lblMargin
            // 
            this.lblMargin.AutoSize = true;
            this.lblMargin.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMargin.Location = new System.Drawing.Point(20, 331);
            this.lblMargin.Name = "lblMargin";
            this.lblMargin.Size = new System.Drawing.Size(400, 20);
            this.lblMargin.TabIndex = 24;
            this.lblMargin.Text = "毛利：-";
            // 
            // btnCalc
            // 
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            this.btnCalc.Location = new System.Drawing.Point(120, 365);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(100, 30);
            this.btnCalc.TabIndex = 25;
            this.btnCalc.Text = "計算毛利";
            // 
            // btnSave
            // 
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Location = new System.Drawing.Point(320, 365);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 26;
            this.btnSave.Text = "儲存";
            // 
            // btnCancel
            // 
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.Location = new System.Drawing.Point(430, 365);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "取消";
            // 
            // ProductEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 450);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.lblMargin);
            this.Controls.Add(this.dtpSellStart);
            this.Controls.Add(this.lblSellStart);
            this.Controls.Add(this.cboWeightUnit);
            this.Controls.Add(this.lblWeightUnit);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.lblWeight);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.txtReorder);
            this.Controls.Add(this.lblReorder);
            this.Controls.Add(this.txtSafety);
            this.Controls.Add(this.lblSafety);
            this.Controls.Add(this.txtListPrice);
            this.Controls.Add(this.lblListPrice);
            this.Controls.Add(this.txtStandardCost);
            this.Controls.Add(this.lblStandardCost);
            this.Controls.Add(this.cboSubcategory);
            this.Controls.Add(this.lblSubcategory);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "ProductEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "產品資料維護";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label lblSubcategory;
        private System.Windows.Forms.ComboBox cboSubcategory;
        private System.Windows.Forms.Label lblStandardCost;
        private System.Windows.Forms.TextBox txtStandardCost;
        private System.Windows.Forms.Label lblListPrice;
        private System.Windows.Forms.TextBox txtListPrice;
        private System.Windows.Forms.Label lblSafety;
        private System.Windows.Forms.TextBox txtSafety;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.TextBox txtReorder;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Label lblWeightUnit;
        private System.Windows.Forms.ComboBox cboWeightUnit;
        private System.Windows.Forms.Label lblSellStart;
        private System.Windows.Forms.DateTimePicker dtpSellStart;
        private System.Windows.Forms.Label lblMargin;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
