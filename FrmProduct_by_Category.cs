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
    public partial class FrmProduct_by_Category : Form
    {
        public FrmProduct_by_Category()
        {
            InitializeComponent();
        }
        SqlConnection? conn = null;
        int CategoryID;

        private void FrmProduct_by_Category_Load(object sender, EventArgs e)
        {
            conn = ConnectDB.ConnecMinimart();
            ShowCategory();
            ShowProduct(0);
        }

        private void ShowProduct(int v)
        {
            SqlCommand cmd = new();
            if (CategoryID == 0)
            {
                string sql = " select categoryID,categoryName" +
                            "from Categories";
                cmd.CommandText = sql;
            }
            else
            {
                string sql = "select ProductID,ProductName,UnitPrice,UnitsInStock" + "from Products where CategoryID = @categoryID ";
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@categoryID", CategoryID);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvProduct.DataSource = ds.Tables;
        }
        private void ShowCategory()
        {
            string sql = " select categoryID,categoryName" +
                             "from Categories";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvCategory.DataSource = ds.Tables[0];

        }

        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int cateID = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells[0].Value);

            ShowProduct(cateID);
        }

       
        private void btnShowAll_Click_1(object sender, EventArgs e)
        {
            ShowProduct(0);
        }
    }

}
