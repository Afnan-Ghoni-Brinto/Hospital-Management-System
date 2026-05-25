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
    public partial class adminPanel : Form
    {
        public adminPanel()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void addnewUserBtn_Click(object sender, EventArgs e)
        {

            this.AdminMainPanel.Controls.Clear();
            var form = new Users();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.AdminMainPanel.Controls.Add(form);
            form.Show();
            
        }

        private void addNewTestBtn_Click(object sender, EventArgs e)
        {
            this.AdminMainPanel.Controls.Clear();
            var form = new UserTypeManager();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.AdminMainPanel.Controls.Add(form);
            form.Show();

        }

        private void adminPanel_Load(object sender, EventArgs e)
        {

        }

        private void adminPanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();   
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void adminPatientRegisterBtn_click(object sender, EventArgs e)
        {
            this.AdminMainPanel.Controls.Clear();
            var form = new RegisterPatient();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.AdminMainPanel.Controls.Add(form);
            form.Show();
        }

        private void adminAppointmentBookingBtn_Click(object sender, EventArgs e)
        {
            this.AdminMainPanel.Controls.Clear();
            var form = new Appointment_Recipsonist();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.AdminMainPanel.Controls.Add(form);
            form.Show();
        }

        

        private void adminPayment_Click(object sender, EventArgs e)
        {
            this.AdminMainPanel.Controls.Clear();
            var form = new Payment();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.AutoScroll = true;
            this.AdminMainPanel.Controls.Add(form);
            form.Show();
        }
    }
}
