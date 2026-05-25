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

namespace testHMS
{
    public partial class DoctorH : Form
    {
        public DoctorH()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "Select * from Users";
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                SqlDataAdapter adp = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                con.Close();
                DataTable dt = ds.Tables[0];
                this.dgv.DataSource = dt;
                this.dgv.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                var query = "Select * from Appointment";
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True");
                con.Open();
                SqlDataAdapter adp = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                con.Close();
                DataTable dt = ds.Tables[0];
                this.dgv.DataSource = dt;
                this.dgv.Refresh();
            }
            catch (Exception ex)
            {
               // MessageBox.Show(ex.Message);
            }

        }
        private void btnAppoinments_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Doctorapp();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
            form.rd();
        }
        private void btnMedicine_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new DoctorM();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
            form.rd();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
