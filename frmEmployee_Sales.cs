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
    public partial class frmEmployee_Sales : Form
    {
        public frmEmployee_Sales()
        {
            InitializeComponent();
        }
        SqlConnection? conn;
        int employeeID;
        private void frmEmployee_Sales_Load(object sender, EventArgs e)
        {
            conn = ConnectDB.ConnecMinimart();
            ShowEmployee();
            ShowReceipt(0);
        }

        private void ShowReceipt(int empID)
        {
            SqlCommand cmd;

            if (empID == 0)
            {
                string sql = "SELECT ReceiptID, " +
                             "FORMAT(ReceiptDate,'dd/MM/yyyy') AS ReceiptDate, " +
                             "FORMAT(TotalCash,'N2') AS TotalCash " +
                             "FROM Receipts r " +
                             "JOIN Employees e ON r.EmployeeID = e.EmployeeID";

                cmd = new SqlCommand(sql, conn);
            }
            else
            {
                string sql = "SELECT ReceiptID, " +
                             "FORMAT(ReceiptDate,'dd/MM/yyyy') AS ReceiptDate, " +
                             "FORMAT(TotalCash,'N2') AS TotalCash " +
                             "FROM Receipts r " +
                             "JOIN Employees e ON r.EmployeeID = e.EmployeeID " +
                             "WHERE e.EmployeeID = @empID";

                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@empID", empID);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            dgvReceipt.DataSource = ds.Tables[0];
        }

        private void ShowEmployee()
        {
            string sql = "SELECT e.EmployeeID, " +
                  "SaleName = Title + FirstName + SPACE(1) + LastName, " +
                  "SalesRevenue = SUM(TotalCash) " +
                  "FROM Employees e " +
                  "LEFT JOIN Receipts r ON r.EmployeeID = e.EmployeeID " +
                  "GROUP BY e.EmployeeID, Title + FirstName + SPACE(1) + LastName";

            SqlCommand cmd = new SqlCommand(sql, conn);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            dgvEmployee.DataSource = ds.Tables[0];
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowReceipt(0);
        }

        private void dgvEmployee_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.RowIndex < 0) return;
            int cateID = Convert.ToInt32(dgvEmployee.Rows[e.RowIndex].Cells[0].Value);
            ShowReceipt(cateID);
        }
    }
}
