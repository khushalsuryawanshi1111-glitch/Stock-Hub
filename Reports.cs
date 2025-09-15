using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STOCK_HUB
{
    public partial class Reports : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_ASS\STOCK_HUB\STOCK_DB.mdf;Integrated Security=True");

        public Reports()
        {
            InitializeComponent();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count == 0) // Prevent duplicate entries
            {
                comboBox1.Items.Add("Less than 5");
                comboBox1.Items.Add("Less than 10");
                comboBox1.Items.Add("Less than 20");
                comboBox1.Items.Add("Greater than 25");
                comboBox1.Items.Add("Greater than 30");
                comboBox1.Items.Add("Greater than 40");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Product_Table";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            string selectedFilter = comboBox1.Text;
            string query = "";

            if (selectedFilter == "Less than 5")
                query = "SELECT * FROM Product_Table WHERE Quantity < 5";
            else if (selectedFilter == "Less than 10")
                query = "SELECT * FROM Product_Table WHERE Quantity < 10";
            else if (selectedFilter == "Less than 20")
                query = "SELECT * FROM Product_Table WHERE Quantity < 20";
            else if (selectedFilter == "Greater than 25")
                query = "SELECT * FROM Product_Table WHERE Quantity > 25";
            else if (selectedFilter == "Greater than 30")
                query = "SELECT * FROM Product_Table WHERE Quantity > 30";
            else if (selectedFilter == "Greater than 40")
                query = "SELECT * FROM Product_Table WHERE Quantity > 40";
            else
            {
                MessageBox.Show("Please select a valid filter.");
                return;
            }

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;



        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Stock_Transition_Table";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
