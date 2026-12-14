namespace AwInventory.WinForms.Forms
{
    partial class PriceHistoryForm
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
            this.lblProduct = new System.Windows.Forms.Label();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.lblListPrice = new System.Windows.Forms.Label();
            this.dgvListPrice = new System.Windows.Forms.DataGridView();
            this.lblCost = new System.Windows.Forms.Label();
            this.dgvCost = new System.Windows.Forms.DataGridView();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnPriceAt = new System.Windows.Forms.Button();
            this.lblPriceAtDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCost)).BeginInit();
            this.SuspendLayout();
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(12, 15);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(100, 20);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "產品編號 (ID)";
            // 
            // txtProductId
            // 
            this.txtProductId.Location = new System.Drawing.Point(110, 12);
            this.txtProductId.Name = "txtProductId";
            this.txtProductId.Size = new System.Drawing.Size(80, 23);
            this.txtProductId.TabIndex = 1;
            this.txtProductId.Text = "707";
            // 
            // btnQuery
            // 
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            this.btnQuery.Location = new System.Drawing.Point(205, 9);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(100, 30);
            this.btnQuery.TabIndex = 2;
            this.btnQuery.Text = "查詢";
            // 
            // lblListPrice
            // 
            this.lblListPrice.AutoSize = true;
            this.lblListPrice.Location = new System.Drawing.Point(12, 50);
            this.lblListPrice.Name = "lblListPrice";
            this.lblListPrice.Size = new System.Drawing.Size(80, 20);
            this.lblListPrice.TabIndex = 3;
            this.lblListPrice.Text = "定價歷史";
            // 
            // dgvListPrice
            // 
            this.dgvListPrice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvListPrice.AllowUserToAddRows = false;
            this.dgvListPrice.ReadOnly = true;
            this.dgvListPrice.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListPrice.Location = new System.Drawing.Point(12, 72);
            this.dgvListPrice.Name = "dgvListPrice";
            this.dgvListPrice.Size = new System.Drawing.Size(410, 360);
            this.dgvListPrice.TabIndex = 4;
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(438, 50);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(80, 20);
            this.lblCost.TabIndex = 5;
            this.lblCost.Text = "成本歷史";
            // 
            // dgvCost
            // 
            this.dgvCost.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCost.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCost.AllowUserToAddRows = false;
            this.dgvCost.ReadOnly = true;
            this.dgvCost.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCost.Location = new System.Drawing.Point(438, 72);
            this.dgvCost.Name = "dgvCost";
            this.dgvCost.Size = new System.Drawing.Size(410, 360);
            this.dgvCost.TabIndex = 6;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 455);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(80, 20);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "指定日期";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(90, 452);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 23);
            this.dtpDate.TabIndex = 8;
            // 
            // btnPriceAt
            // 
            this.btnPriceAt.UseVisualStyleBackColor = true;
            this.btnPriceAt.Click += new System.EventHandler(this.btnPriceAt_Click);
            this.btnPriceAt.Location = new System.Drawing.Point(245, 448);
            this.btnPriceAt.Name = "btnPriceAt";
            this.btnPriceAt.Size = new System.Drawing.Size(110, 30);
            this.btnPriceAt.TabIndex = 9;
            this.btnPriceAt.Text = "查當日價格";
            // 
            // lblPriceAtDate
            // 
            this.lblPriceAtDate.AutoSize = true;
            this.lblPriceAtDate.Location = new System.Drawing.Point(370, 455);
            this.lblPriceAtDate.Name = "lblPriceAtDate";
            this.lblPriceAtDate.Size = new System.Drawing.Size(400, 20);
            this.lblPriceAtDate.TabIndex = 10;
            this.lblPriceAtDate.Text = "";
            // 
            // PriceHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Controls.Add(this.lblPriceAtDate);
            this.Controls.Add(this.btnPriceAt);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dgvCost);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.dgvListPrice);
            this.Controls.Add(this.lblListPrice);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.txtProductId);
            this.Controls.Add(this.lblProduct);
            this.Name = "PriceHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "價格與成本歷史";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Label lblListPrice;
        private System.Windows.Forms.DataGridView dgvListPrice;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.DataGridView dgvCost;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnPriceAt;
        private System.Windows.Forms.Label lblPriceAtDate;
    }
}
