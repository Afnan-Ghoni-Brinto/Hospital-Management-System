using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testHMS
{
    public partial class Recipsonist_Home : Form
    {
        public Recipsonist_Home()
        {
            InitializeComponent();
        }

        
        private void btnRegisterPatient_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new RegisterPatient();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Hide();
            }
            this.lblWelcomeMessage.Text = "Welcome Home, " + caData.FullName;
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Appointment_Recipsonist();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            this.MainPanel.Controls.Clear();
            var form = new Payment();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.MainPanel.Controls.Add(form);
            form.Show();
        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
