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
    public partial class txtSuppliers : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_ASS\STOCK_HUB\STOCK_DB.mdf;Integrated Security=True");

        public txtSuppliers()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Display_Data();
        }

        public void Display_Data()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Supplier_Table", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Insert btn
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "INSERT INTO Supplier_Table VALUES ('" + textBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "')";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Record successfully added!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Update
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE Supplier_Table SET Email = '" + textBox4.Text + "', Contact = '" + textBox3.Text + "', [Supplier ID] = '" + textBox1.Text + "' WHERE [Supplier Name] = '" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Record updated successfully!");
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Display_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //Delete
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "DELETE FROM Supplier_Table WHERE [Supplier Name] = '" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            conn.Close();
            Display_Data();
            MessageBox.Show("Record deleted successfully!");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells[0].Value.ToString();
                textBox2.Text = row.Cells[1].Value.ToString();
                textBox3.Text = row.Cells[2].Value.ToString();
                textBox4.Text = row.Cells[3].Value.ToString();
            }
            textBox1.Enabled = false;
        }

        private void txtSuppliers_Load(object sender, EventArgs e)
        {

        }
    }
}
