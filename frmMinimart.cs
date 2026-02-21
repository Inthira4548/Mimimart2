using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Mimimart2
{
    public partial class frmMinimart : Form
    {
        public frmMinimart()
        {
            InitializeComponent();
        }

        public int EmployeeID;
        public string EmployeeName;
        public string Position;

        SqlConnection? conn;

        private void mnuProduct_Click(object sender, EventArgs e)
        {

        }

        private void mnuEmployee_Click(object sender, EventArgs e)
        {

        }

        private void mnuCategory_Click(object sender, EventArgs e)
        {

        }

        private void mnuProduct_by_Category_Click(object sender, EventArgs e)
        {
            FrmProduct_by_Category frmProduct_by_Category = new FrmProduct_by_Category();
            frmProduct_by_Category.MdiParent = this;
            frmProduct_by_Category.Show();
        }

        private void mnuEmployee_Sales_Click(object sender, EventArgs e)
        {
            frmEmployee_Sales frmEmployee_Sales = new frmEmployee_Sales();

            frmEmployee_Sales.MdiParent = this;
            frmEmployee_Sales.Show();
        }

        private void frmMinimart_Load(object sender, EventArgs e)
        {
            ShowMenuStar();
        }

        private void SetMenuVisible(params ToolStripMenuItem[] menus)
        {
            foreach (ToolStripMenuItem m in menuStrip1.Items)
                m.Visible = false;

            foreach (ToolStripMenuItem m in menus)
                m.Visible = true;
        }

        private void ShowMenuStar()
        {
            SetMenuVisible(mnuLogin);
        }
        private void ShowMenuSales()
        {
            SetMenuVisible(mnuLogin, mnuProduct_by_Category);
        }
        private void showMenuManager()
        {
            SetMenuVisible(
                mnuLogin,
                mnuCRUD,
                mnuEmployee,
                mnuReport,
                mnuProduct,
                mnuCategory,
                mnuProduct_by_Category,
                mnuEmployee_Sales
            );
        }

        private void mnuLogin_Click(object sender, EventArgs e)
        {
             frmLogin f = new frmLogin();

            if (f.ShowDialog() == DialogResult.OK)
            {
                EmployeeID = f.EmployeeID;
                EmployeeName = f.EmployeeName;
                Position = f.Position;

                if (Position == "Sale Manager")
                {
                    showMenuManager();
                    this.Text += $" - ผู้ปฎิบัติการ {EmployeeName} (ตำแหน่ง: {Position})";
                }
                else if (Position == "Sale Representative")
                {
                    ShowMenuSales();
                    this.Text += $" - ผู้ปฎิบัติการ {EmployeeName} (ตำแหน่ง: {Position})";
                }
                else
                {
                    MessageBox.Show("ไม่สามารถเข้าสู่ระบบได้");

                }

            }
        }
    }
}

