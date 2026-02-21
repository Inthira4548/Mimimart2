using Microsoft.Data.SqlClient;
using Mimimart2;
using System.Data;
namespace Mimimart2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection? conn;
        private void Form1_Load(object sender, EventArgs e)
        {
            conn = ConnectDB.ConnecMinimart();
            string sql = "Select * from Products";
            showdata1(sql, dataGridView1);
        }

        private void showdata1(string sql, DataGridView dgv)
        {
            SqlCommand cmd = new SqlCommand(sql, conn); 
            SqlDataAdapter da = new SqlDataAdapter(cmd); 
            DataSet ds = new DataSet(); 
            da.Fill(ds, "products"); 
            dgv.DataSource = ds.Tables["products"]; 
        }

        private void showdata()
        {
            string sql = "select productID,ProductName,UnitPrice,UnitsInStock"
                            + " ,c.CategoryID,CategoryName "
                            + " from products p join Categories c "
                            + " on p.CategoryID = c.CategoryID"; 
            SqlCommand cmd = new SqlCommand(sql, conn); 
            SqlDataAdapter da = new SqlDataAdapter(cmd); 
            DataSet ds = new DataSet(); 
            da.Fill(ds, "products"); 
            dgvProducts.DataSource = ds.Tables["products"]; 
        }
    }
}