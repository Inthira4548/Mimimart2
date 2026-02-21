using static System.Net.Mime.MediaTypeNames;

namespace Mimimart2
{
    partial class frmEditCategory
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

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCategoryID = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            btnSave = new Button();
            btnClear = new Button();

            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new Point(28, 66);
            label1.Text = "รหัสหมวดหมู่สินค้า";

            label2.AutoSize = true;
            label2.Location = new Point(27, 118);
            label2.Text = "ชื่อหมวดหมู่สินค้า";

            label3.AutoSize = true;
            label3.Location = new Point(31, 170);
            label3.Text = "รายละเอียด";

            txtCategoryID.Location = new Point(204, 69);
            txtCategoryID.Size = new Size(200, 30);

            txtCategoryName.Location = new Point(204, 118);
            txtCategoryName.Size = new Size(200, 30);

            txtDescription.Location = new Point(204, 169);
            txtDescription.Size = new Size(250, 100);
            txtDescription.Multiline = true;

            btnSave.Location = new Point(204, 300);
            btnSave.Size = new Size(100, 40);
            btnSave.Text = "บันทึก";
            btnSave.Click += btnSave_Click;

            btnClear.Location = new Point(320, 300);
            btnClear.Size = new Size(100, 40);
            btnClear.Text = "ล้าง";
            btnClear.Click += btnClear_Click;

            ClientSize = new Size(600, 400);

            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtCategoryID);
            Controls.Add(txtCategoryName);
            Controls.Add(txtDescription);
            Controls.Add(btnSave);
            Controls.Add(btnClear);

            Text = "frmEditCategory";

            ResumeLayout(false);
            PerformLayout();
        }

       

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtCategoryID;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnClear;
    }
}