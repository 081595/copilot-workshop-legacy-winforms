namespace AwInventory.WinForms.Forms
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFunctions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInventory = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReorder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrice = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnNewProduct = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnReorder = new System.Windows.Forms.Button();
            this.btnBom = new System.Windows.Forms.Button();
            this.btnPrice = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuFile, this.mnuFunctions });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(640, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuExit });
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Text = "檔案(&F)";
            // 
            // mnuExit
            // 
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "結束(&X)";
            // 
            // mnuFunctions
            // 
            this.mnuFunctions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuProducts, this.mnuInventory, this.mnuReorder, this.mnuBom, this.mnuPrice });
            this.mnuFunctions.Name = "mnuFunctions";
            this.mnuFunctions.Text = "功能(&M)";
            // 
            // mnuProducts
            // 
            this.mnuProducts.Click += new System.EventHandler(this.mnuProducts_Click);
            this.mnuProducts.Name = "mnuProducts";
            this.mnuProducts.Text = "產品查詢";
            // 
            // mnuInventory
            // 
            this.mnuInventory.Click += new System.EventHandler(this.mnuInventory_Click);
            this.mnuInventory.Name = "mnuInventory";
            this.mnuInventory.Text = "庫存管理";
            // 
            // mnuReorder
            // 
            this.mnuReorder.Click += new System.EventHandler(this.mnuReorder_Click);
            this.mnuReorder.Name = "mnuReorder";
            this.mnuReorder.Text = "補貨預警";
            // 
            // mnuBom
            // 
            this.mnuBom.Click += new System.EventHandler(this.mnuBom_Click);
            this.mnuBom.Name = "mnuBom";
            this.mnuBom.Text = "物料清單";
            // 
            // mnuPrice
            // 
            this.mnuPrice.Click += new System.EventHandler(this.mnuPrice_Click);
            this.mnuPrice.Name = "mnuPrice";
            this.mnuPrice.Text = "價格歷史";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft JhengHei UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(30, 45);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "產品與庫存管理系統";
            // 
            // btnProducts
            // 
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            this.btnProducts.Location = new System.Drawing.Point(40, 110);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(170, 60);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "產品查詢";
            // 
            // btnNewProduct
            // 
            this.btnNewProduct.UseVisualStyleBackColor = true;
            this.btnNewProduct.Click += new System.EventHandler(this.btnNewProduct_Click);
            this.btnNewProduct.Location = new System.Drawing.Point(230, 110);
            this.btnNewProduct.Name = "btnNewProduct";
            this.btnNewProduct.Size = new System.Drawing.Size(170, 60);
            this.btnNewProduct.TabIndex = 3;
            this.btnNewProduct.Text = "新增產品";
            // 
            // btnInventory
            // 
            this.btnInventory.UseVisualStyleBackColor = true;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            this.btnInventory.Location = new System.Drawing.Point(420, 110);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(170, 60);
            this.btnInventory.TabIndex = 4;
            this.btnInventory.Text = "庫存管理";
            // 
            // btnReorder
            // 
            this.btnReorder.UseVisualStyleBackColor = true;
            this.btnReorder.Click += new System.EventHandler(this.btnReorder_Click);
            this.btnReorder.Location = new System.Drawing.Point(40, 190);
            this.btnReorder.Name = "btnReorder";
            this.btnReorder.Size = new System.Drawing.Size(170, 60);
            this.btnReorder.TabIndex = 5;
            this.btnReorder.Text = "補貨預警";
            // 
            // btnBom
            // 
            this.btnBom.UseVisualStyleBackColor = true;
            this.btnBom.Click += new System.EventHandler(this.btnBom_Click);
            this.btnBom.Location = new System.Drawing.Point(230, 190);
            this.btnBom.Name = "btnBom";
            this.btnBom.Size = new System.Drawing.Size(170, 60);
            this.btnBom.TabIndex = 6;
            this.btnBom.Text = "物料清單 (BOM)";
            // 
            // btnPrice
            // 
            this.btnPrice.UseVisualStyleBackColor = true;
            this.btnPrice.Click += new System.EventHandler(this.btnPrice_Click);
            this.btnPrice.Location = new System.Drawing.Point(420, 190);
            this.btnPrice.Name = "btnPrice";
            this.btnPrice.Size = new System.Drawing.Size(170, 60);
            this.btnPrice.TabIndex = 7;
            this.btnPrice.Text = "價格與成本歷史";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus });
            this.statusStrip1.Location = new System.Drawing.Point(0, 398);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(640, 22);
            this.statusStrip1.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(200, 17);
            this.lblStatus.Text = "尚未連線";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnPrice);
            this.Controls.Add(this.btnBom);
            this.Controls.Add(this.btnReorder);
            this.Controls.Add(this.btnInventory);
            this.Controls.Add(this.btnNewProduct);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AwInventory 產品與庫存管理系統";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuFunctions;
        private System.Windows.Forms.ToolStripMenuItem mnuProducts;
        private System.Windows.Forms.ToolStripMenuItem mnuInventory;
        private System.Windows.Forms.ToolStripMenuItem mnuReorder;
        private System.Windows.Forms.ToolStripMenuItem mnuBom;
        private System.Windows.Forms.ToolStripMenuItem mnuPrice;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnNewProduct;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnReorder;
        private System.Windows.Forms.Button btnBom;
        private System.Windows.Forms.Button btnPrice;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
