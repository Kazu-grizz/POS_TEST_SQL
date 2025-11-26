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

namespace POS_TEST
{
    public partial class delete: Form
    {
        
        public static int pCode;
        public delete()
        {
            InitializeComponent();
            
        }

        private void delete_Load(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            comboBox1.ValueMember = "ProductCode";
            comboBox1.DataSource = frm1.bindingSource;
            comboBox1.DisplayMember = "ProductCode";
            frm1.bindingSource.ResetBindings(false);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            pCode = Convert.ToInt32(comboBox1.SelectedValue);

            frm1.sqlconnection.Open();

            string viewInventory = "SELECT ProductCode FROM Inventory";
            SqlDataAdapter sqldataadapter = new SqlDataAdapter(viewInventory, frm1.sqlconnection);
            SqlCommand cmd = new SqlCommand("dbo.DeleteProduct", frm1.sqlconnection);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Product_code", pCode);

            int i = cmd.ExecuteNonQuery();
            frm1.sqlconnection.Close();
            MessageBox.Show(i.ToString());


            /*frm1.dataTable.Clear();
            sqldataadapter.Fill(frm1.dataTable);
            frm1.bindingSource.DataSource = frm1.dataTable;*/

        }
    }
}
