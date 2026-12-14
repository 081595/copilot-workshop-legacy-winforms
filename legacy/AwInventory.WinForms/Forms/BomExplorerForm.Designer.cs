namespace AwInventory.WinForms.Forms
{
    partial class BomExplorerForm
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
            this.lblCheckDate = new System.Windows.Forms.Label();
            this.dtpCheckDate = new System.Windows.Forms.DateTimePicker();
            this.rdoBom = new System.Windows.Forms.RadioButton();
            this.rdoWhereUsed = new System.Windows.Forms.RadioButton();
            this.btnExpand = new System.Windows.Forms.Button();
            this.tvBom = new System.Windows.Forms.TreeView();
            this.lblStatus = new System.Windows.Forms.Label();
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
            this.txtProductId.Text = "800";
            // 
            // lblCheckDate
            // 
            this.lblCheckDate.AutoSize = true;
            this.lblCheckDate.Location = new System.Drawing.Point(205, 15);
            this.lblCheckDate.Name = "lblCheckDate";
            this.lblCheckDate.Size = new System.Drawing.Size(80, 20);
            this.lblCheckDate.TabIndex = 2;
            this.lblCheckDate.Text = "查詢日期";
            // 
            // dtpCheckDate
            // 
            this.dtpCheckDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckDate.Location = new System.Drawing.Point(270, 12);
            this.dtpCheckDate.Name = "dtpCheckDate";
            this.dtpCheckDate.Size = new System.Drawing.Size(130, 23);
            this.dtpCheckDate.TabIndex = 3;
            // 
            // rdoBom
            // 
            this.rdoBom.AutoSize = true;
            this.rdoBom.Checked = true;
            this.rdoBom.TabStop = true;
            this.rdoBom.UseVisualStyleBackColor = true;
            this.rdoBom.Location = new System.Drawing.Point(415, 13);
            this.rdoBom.Name = "rdoBom";
            this.rdoBom.Size = new System.Drawing.Size(90, 20);
            this.rdoBom.TabIndex = 4;
            this.rdoBom.Text = "展開元件";
            // 
            // rdoWhereUsed
            // 
            this.rdoWhereUsed.AutoSize = true;
            this.rdoWhereUsed.UseVisualStyleBackColor = true;
            this.rdoWhereUsed.Location = new System.Drawing.Point(510, 13);
            this.rdoWhereUsed.Name = "rdoWhereUsed";
            this.rdoWhereUsed.Size = new System.Drawing.Size(100, 20);
            this.rdoWhereUsed.TabIndex = 5;
            this.rdoWhereUsed.Text = "反查使用處";
            // 
            // btnExpand
            // 
            this.btnExpand.UseVisualStyleBackColor = true;
            this.btnExpand.Click += new System.EventHandler(this.btnExpand_Click);
            this.btnExpand.Location = new System.Drawing.Point(630, 9);
            this.btnExpand.Name = "btnExpand";
            this.btnExpand.Size = new System.Drawing.Size(110, 30);
            this.btnExpand.TabIndex = 6;
            this.btnExpand.Text = "查詢";
            // 
            // tvBom
            // 
            this.tvBom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tvBom.Location = new System.Drawing.Point(12, 50);
            this.tvBom.Name = "tvBom";
            this.tvBom.Size = new System.Drawing.Size(736, 470);
            this.tvBom.TabIndex = 7;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 530);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(400, 20);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "";
            // 
            // BomExplorerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.tvBom);
            this.Controls.Add(this.btnExpand);
            this.Controls.Add(this.rdoWhereUsed);
            this.Controls.Add(this.rdoBom);
            this.Controls.Add(this.dtpCheckDate);
            this.Controls.Add(this.lblCheckDate);
            this.Controls.Add(this.txtProductId);
            this.Controls.Add(this.lblProduct);
            this.Name = "BomExplorerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "物料清單 (BOM) 查詢";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblCheckDate;
        private System.Windows.Forms.DateTimePicker dtpCheckDate;
        private System.Windows.Forms.RadioButton rdoBom;
        private System.Windows.Forms.RadioButton rdoWhereUsed;
        private System.Windows.Forms.Button btnExpand;
        private System.Windows.Forms.TreeView tvBom;
        private System.Windows.Forms.Label lblStatus;
    }
}
