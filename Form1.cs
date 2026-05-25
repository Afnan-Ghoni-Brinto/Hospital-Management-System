using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testHMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private class CacheData
        {
            public static string FullName { get; set; }
            public static int ID { get; set; }
            public static string UserTypeID { get; set; }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var email = EmailInput.Text;
            var password = passwordInput.Text;


            var query = "SELECT * FROM Users WHERE Email='"
    + email + "' AND Password='" + password + "'";

            

            var result = DbAccessHelper.GetQueryData(query);






            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            if (result.Data.Rows.Count != 1)
            {

                MessageBox.Show("Invalid Email or Password");
                return;
            }

            SqlCommand cmd = new SqlCommand(query, DbAccessHelper.con);

            CacheData.FullName= result.Data.Rows[0]["FullName"].ToString();
            caData.ID = int.Parse(result.Data.Rows[0]["TypeID"].ToString());


            //caData.UserTypeID = int.Parse(result.Data.Rows[0]["TypeID"].ToString());

            if (result.Data.Rows[0]["TypeID"].ToString()== "1" )
            {
                var form = new adminPanel();
                form.Show(this);
                this.Hide();
                

            }

            else if(result.Data.Rows[0]["TypeID"].ToString() == "2")
            {
                var form = new Recipsonist_Home();
                form.Show(this);
                this.Hide();
            }

            else if (result.Data.Rows[0]["TypeID"].ToString() == "53")
            {
                var form = new DoctorH();
                form.Show(this);
                this.Hide();
            }

            
            else
            {
                MessageBox.Show("Invalid email or password!");
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
