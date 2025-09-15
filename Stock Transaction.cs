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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace STOCK_HUB
{
    public partial class StockTransaction : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_ASS\STOCK_HUB\STOCK_DB.mdf;Integrated Security=True");
        public StockTransaction()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string ProductName = comboBox1.Text;
            int TotalStock = int.Parse(textBox1.Text);
            int InOutqnty = int.Parse(textBox2.Text);
            string TransactionType = comboBox2.Text;
            DateTime TransactionDate = dateTimePicker1.Value;

            int newStock = TotalStock;

            if (TransactionType == "IN")
            {
                newStock = TotalStock + InOutqnty;
            }
            else //if (TransactionType == "OUT")
            {
                if (TotalStock >= InOutqnty)
                {
                    newStock = TotalStock - InOutqnty;
                }
                else
                {
                    MessageBox.Show("Not enough stock available!");
                    //return;
                }
            }
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE Product_Table SET Quantity = '" + newStock + "' WHERE[Product Name] = '" + ProductName + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Quantity Updated successfully!");
            display();
            

            conn.Open();
            SqlCommand cmd1 = conn.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "INSERT INTO Stock_Transition_Table Values('" + ProductName + "','" + newStock + "','" + InOutqnty + "','" + TransactionType + "','" + TransactionDate + "')";
            cmd1.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Record Saved in Trasanction");
            display();

        }
        private void display()
        {
            conn.Open();
            SqlCommand CMD = conn.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "SELECT * FROM Stock_Transition_Table";
            SqlDataAdapter da = new SqlDataAdapter(CMD);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }




        private void StockTransaction_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand CMD = conn.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "SELECT [Product Name] FROM Product_Table";
            SqlDataReader reader = CMD.ExecuteReader();

            while (reader.Read())
            {
                comboBox1.Items.Add(reader["Product Name"].ToString());
            }

            conn.Close();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand CMD = conn.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "SELECT Quantity FROM Product_Table WHERE [Product Name] = '" + comboBox1.SelectedItem.ToString() + "'";
            SqlDataReader reader = CMD.ExecuteReader();

            while (reader.Read())
            {
                textBox1.Text = reader["Quantity"].ToString();
            }

            conn.Close();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cleartext();
        }
        private void cleartext()
        {
            comboBox1.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox2.Text = "";
            dateTimePicker1 = null;
            comboBox1.Focus();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    comboBox1.Text = row.Cells[0].Value.ToString();
                    textBox1.Text = row.Cells[1].Value.ToString();
                    textBox2.Text = row.Cells[2].Value.ToString();
                    comboBox2.Text = row.Cells[3].Value.ToString();
                    dateTimePicker1.Text = row.Cells[4].Value.ToString();
                }

                comboBox1.Enabled = false;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            display();
        }

        
    }
}
