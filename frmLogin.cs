using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Mimimart2
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        public int EmployeeID;
        public string EmployeeName;
        public string Position;

        SqlConnection? conn = null;
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUseName.Text.Trim();
            string password = txtPassword.Text.Trim();
            conn = ConnectDB.ConnecMinimart();
            if(conn.State == ConnectionState.Closed)
            {
                string sql = "select EmployeeID, " +
                         "SaleName = Title + FirstName + SPACE(1) + LastName, " +
                         "Position " +
                         "from Employees " +
                         "where UserName = @usr and Password = @pwd";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@usr", userName);
                cmd.Parameters.AddWithValue("@pwd", password);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    EmployeeID = reader.GetInt32(0);
                    EmployeeName = reader.GetString(1);
                    Position = reader.GetString(2);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
    }
}
