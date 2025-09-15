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
    public partial class Products : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_ASS\STOCK_HUB\STOCK_DB.mdf;Integrated Security=True");
        public Products()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Display_Data();
        }

        public void Display_Data()
        {
            //Create Display Function
            //conn.Open();
            //SqlCommand cmd = conn.CreateCommand();
            //cmd.CommandType = CommandType.Text;
            //cmd.CommandText = "Select * from Product_Table";
            //cmd.ExecuteNonQuery();
            //DataTable dt = new DataTable();
            //SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            //adapter.Fill(dt);
            //dataGridView1.DataSource = dt;
            //conn.Close();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Product_Table", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Insert btn
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "INSERT INTO Product_Table VALUES ('" + textBox4.Text + "', '" + textBox1.Text + "', '" + comboBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "')";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Product record successfully added!");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Update
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE Product_Table SET Price = '" + textBox2.Text + "', Quantity = '" + textBox3.Text + "', Category = '" + comboBox1.Text + "', [Product ID] = '" + textBox4.Text + "' WHERE [Product Name] = '" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Record updated successfully!");
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //Display(Referesh)
            Display_Data();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //Delete
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "DELETE FROM Product_Table WHERE [Product Name] = '" + textBox4.Text + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Record deleted successfully!");

        }

        private void Products_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox4.Text = row.Cells[0].Value.ToString();
                textBox1.Text = row.Cells[1].Value.ToString();
                comboBox1.Text = row.Cells[2].Value.ToString();
                textBox2.Text = row.Cells[3].Value.ToString();
                textBox3.Text = row.Cells[4].Value.ToString();
                
            }

            textBox4.Enabled= false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
