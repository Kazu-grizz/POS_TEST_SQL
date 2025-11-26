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

namespace POS_TEST
{
    public partial class Form1: Form
    {
        public SqlConnection sqlconnection = new SqlConnection(@"
                    Data Source=(LocalDB)\MSSQLLocalDB;
                    AttachDbFilename=C:\Users\Desktop-PC\source\repos\POS_TEST\InventoryDB.mdf;
                    Integrated Security=True");
        int pCode;
        public DataTable dataTable = new DataTable();
        public BindingSource bindingSource = new BindingSource();
        
        

        public static string text;

        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = bindingSource;
            DisplayList();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox2.DataSource = bindingSource;
            comboBox2.ValueMember = "ProductCode";
            comboBox2.DisplayMember = "ProductCode";
            comboBox1.DataSource = bindingSource;
            comboBox1.ValueMember = "ProductCode";
            comboBox1.DisplayMember = "ProductCode";
            bindingSource.ResetBindings(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //add
            sqlconnection.Open();
            SqlCommand cmd = new SqlCommand("UploadToInventory", sqlconnection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@_ProductName", textBox1.Text);
            decimal price = decimal.Parse(textBox2.Text);
            cmd.Parameters.AddWithValue("@_Price", price);
            int quantity = int.Parse(textBox3.Text);
            cmd.Parameters.AddWithValue("@_Quantity", quantity);

            int i = cmd.ExecuteNonQuery();
            sqlconnection.Close();
            MessageBox.Show(i.ToString());

            DisplayList();
            bindingSource.ResetBindings(false);

        }

        public bool DisplayList()
        {
            string viewInventory = "SELECT ProductCode, ProductName, Price, Quantity FROM Inventory";
            SqlDataAdapter sqldataadapter = new SqlDataAdapter(viewInventory, sqlconnection);
            dataTable.Clear();
            sqldataadapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;
            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //update
            int productID = Convert.ToInt32(comboBox2.SelectedValue);
            string productName = textBox6.Text;
            decimal price = decimal.Parse(textBox5.Text);
            int quantity = int.Parse(textBox4.Text);

            sqlconnection.Open();
            SqlCommand cmd = new SqlCommand("UpdateToInventory", sqlconnection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@_ProductID", productID);
            cmd.Parameters.AddWithValue("@_ProductName", productName);
            cmd.Parameters.AddWithValue("@_Price", price);
            cmd.Parameters.AddWithValue("@_Quantity", quantity);

            int i = cmd.ExecuteNonQuery();
            sqlconnection.Close();

            MessageBox.Show(i.ToString() + " record(s) updated.");
            DisplayList();
            bindingSource.ResetBindings(false);


        }

        private void button3_Click(object sender, EventArgs e)
        {
            //delete
            pCode = Convert.ToInt32(comboBox2.SelectedValue);

            sqlconnection.Open();

            string viewInventory = "SELECT ProductCode FROM Inventory";
            SqlDataAdapter sqldataadapter = new SqlDataAdapter(viewInventory, sqlconnection);
            SqlCommand cmd = new SqlCommand("dbo.DeleteProduct", sqlconnection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@product_code", pCode);

            int i = cmd.ExecuteNonQuery();
            sqlconnection.Close();
            MessageBox.Show(i.ToString());

            DisplayList();
            bindingSource.ResetBindings(false);



        }
    }
}
