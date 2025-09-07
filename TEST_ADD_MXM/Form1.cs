using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace TEST_ADD_MXM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void add_mxm_Click(object sender, EventArgs e)
        {
            string sql_string = @"Server= (localdb)\MSSQLLocalDB ;Database= TEST_C# ;User Id= rateb ;Password= 123;";
            SqlConnection con = new SqlConnection(sql_string);
            con.Open();
            string insert = "INSERT INTO STU VALUES (1 , 'MXM' , 26 )";
            SqlCommand cmd = new SqlCommand(insert, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
