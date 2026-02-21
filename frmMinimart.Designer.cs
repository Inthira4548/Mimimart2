namespace Mimimart2
{
    partial class frmMinimart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuCRUD = new ToolStripMenuItem();
            mnuProduct = new ToolStripMenuItem();
            mnuEmployee = new ToolStripMenuItem();
            mnuCategory = new ToolStripMenuItem();
            mnuReport = new ToolStripMenuItem();
            mnuProduct_by_Category = new ToolStripMenuItem();
            mnuEmployee_Sales = new ToolStripMenuItem();
            mnuPos = new ToolStripMenuItem();
            mnuOut = new ToolStripMenuItem();
            mnuLogin = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCRUD, mnuReport, mnuPos, mnuOut, mnuLogin });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(999, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuCRUD
            // 
            mnuCRUD.DropDownItems.AddRange(new ToolStripItem[] { mnuProduct, mnuEmployee, mnuCategory });
            mnuCRUD.Name = "mnuCRUD";
            mnuCRUD.Size = new Size(95, 24);
            mnuCRUD.Text = "จัดการข้อมูล";
            // 
            // mnuProduct
            // 
            mnuProduct.Name = "mnuProduct";
            mnuProduct.Size = new Size(239, 26);
            mnuProduct.Text = "จัดการข้อมูลสินค้า";
            mnuProduct.Click += mnuProduct_Click;
            // 
            // mnuEmployee
            // 
            mnuEmployee.Name = "mnuEmployee";
            mnuEmployee.Size = new Size(239, 26);
            mnuEmployee.Text = "จัดการข้อมูลพนักงาน";
            mnuEmployee.Click += mnuEmployee_Click;
            // 
            // mnuCategory
            // 
            mnuCategory.Name = "mnuCategory";
            mnuCategory.Size = new Size(239, 26);
            mnuCategory.Text = "จัดการข้อมูลประเภทสินค้า";
            mnuCategory.Click += mnuCategory_Click;
            // 
            // mnuReport
            // 
            mnuReport.DropDownItems.AddRange(new ToolStripItem[] { mnuProduct_by_Category, mnuEmployee_Sales });
            mnuReport.Name = "mnuReport";
            mnuReport.Size = new Size(86, 24);
            mnuReport.Text = "แสดงข้อมูล";
            // 
            // mnuProduct_by_Category
            // 
            mnuProduct_by_Category.Name = "mnuProduct_by_Category";
            mnuProduct_by_Category.Size = new Size(224, 26);
            mnuProduct_by_Category.Text = "ข้อมูลสินค้าตามประเภท";
            mnuProduct_by_Category.Click += mnuProduct_by_Category_Click;
            // 
            // mnuEmployee_Sales
            // 
            mnuEmployee_Sales.Name = "mnuEmployee_Sales";
            mnuEmployee_Sales.Size = new Size(224, 26);
            mnuEmployee_Sales.Text = "ข้อมูลยอดขายพนักงาน";
            mnuEmployee_Sales.Click += mnuEmployee_Sales_Click;
            // 
            // mnuPos
            // 
            mnuPos.Name = "mnuPos";
            mnuPos.Size = new Size(104, 24);
            mnuPos.Text = "จำหน่ายสินค้า";
            // 
            // mnuOut
            // 
            mnuOut.Name = "mnuOut";
            mnuOut.Size = new Size(101, 24);
            mnuOut.Text = "ออกจากระบบ";
            // 
            // mnuLogin
            // 
            mnuLogin.Name = "mnuLogin";
            mnuLogin.Size = new Size(80, 24);
            mnuLogin.Text = "เข้าสู่ระบบ";
            mnuLogin.Click += mnuLogin_Click;
            // 
            // frmMinimart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 559);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMinimart";
            Text = "frmMinimart";
            Load += frmMinimart_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCRUD;
        private ToolStripMenuItem mnuProduct;
        private ToolStripMenuItem mnuEmployee;
        private ToolStripMenuItem mnuCategory;
        private ToolStripMenuItem mnuReport;
        private ToolStripMenuItem mnuProduct_by_Category;
        private ToolStripMenuItem mnuEmployee_Sales;
        private ToolStripMenuItem mnuPos;
        private ToolStripMenuItem mnuOut;
        private ToolStripMenuItem mnuLogin;
    }
}