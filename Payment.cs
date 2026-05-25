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
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }
        private void GetPaymentInfo()
        {
            try
            {
                var query_1 = "Select * from payment ";
                var query_2 = "SELECT * FROM APPOINTMENT";

                var result_1 = DbAccessHelper.GetQueryData(query_1);
                if (result_1.HasError)
                {
                    MessageBox.Show(result_1.Message);
                    return;
                }

                var result_2 = DbAccessHelper.GetQueryData(query_2);
                if (result_2.HasError)
                {
                    MessageBox.Show(result_2.Message);
                    return;
                }

                this.dgvPayment.AutoGenerateColumns = false;
                this.dgvPayment.DataSource = result_1.Data;
                this.dgvPayment.Refresh();
                this.dgvPayment.ClearSelection();

                //this.dgvAppointment.AutoGenerateColumns = false;
                this.dgvAppointment.DataSource = result_2.Data;
                this.dgvAppointment.Refresh();
                this.dgvAppointment.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void resetForm()
        {
            txtPaymentID.Text = "Auto Generated";
            txtTotalFee.Text = string.Empty;
            txtTestFee.Text = string.Empty;
            txtPatientPhone.Text = string.Empty;
            txtAppointmentFee.Text = string.Empty;
            rbNotPaid.Checked = false;
            rbPaid.Checked = false;
            dgvAppointment.ClearSelection();
            dgvPayment.ClearSelection();
            dtpPaymentDate.Value = DateTime.Now;
        }
        private void LoadPayment()
        {
            this.GetPaymentInfo();
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            this.LoadPayment();
        }

        private void dgvAppointment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvPayment.Rows[rowIndex];
            var id = data.Cells[0].Value.ToString();


            var query = "select * from payment where payment_id=" + id;
            var result = DbAccessHelper.GetQueryData(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            if (result.Data.Rows.Count != 1)
            {
                MessageBox.Show("No result found");
                return;
            }

            txtPaymentID.Text = result.Data.Rows[0]["payment_id"].ToString();
            txtTotalFee.Text = result.Data.Rows[0]["total_amount"].ToString();
            txtTestFee.Text = result.Data.Rows[0]["test_fees"].ToString();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.GetPaymentInfo();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var ID = txtPatientPhone.Text;

            string paidStatus = "";
            if (rbPaid.Checked)
            {
                paidStatus = rbPaid.Text;
            }
            if (rbNotPaid.Checked)
            {
                paidStatus = rbNotPaid.Text;
            }
            DateTime paymentDate = dtpPaymentDate.Value;

            try
            {
                int id;
                var query = string.Empty;
                if (!int.TryParse(txtPaymentID.Text, out id))
                {
                    query = "INSERT INTO payment (date, status,test_fees, total_amount) values ('" + paymentDate.ToString("yyyy-MM-dd") + "','" + paidStatus + "','" + txtTestFee.Text + "','" + txtTotalFee.Text + "')";
                }
                else
                {
                    query = "UPDATE payment SET status= '" + paidStatus + "', date='" + paymentDate + "',total_amount ='" + int.Parse(txtTotalFee.Text) + "' where payment_id='" + id + "'";
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved");
                this.LoadPayment();
                this.resetForm();



            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var patientPhone = txtPatientPhone.Text;
            try
            {
                var query_1 = "select * from appointment where patient_id= " +
                    "(select patient_id from patient where phone = " + patientPhone + ")";

                var result_1 = DbAccessHelper.GetQueryData(query_1);


                if (result_1.HasError)
                {
                    MessageBox.Show(result_1.Message);

                    return;
                }
                if (result_1.Data.Rows.Count != 1)
                {
                    MessageBox.Show("No result found");
                    return;
                }
                dgvAppointment.DataSource = result_1.Data;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            this.resetForm();
        }

        private void txtPatientPhone_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            txtPatientPhone.Text = string.Empty;
        }

        private void dgvAppointment_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var appointmentFee = this.dgvAppointment.Rows[rowIndex].Cells["appointmentfee"].Value.ToString();
            var testFee = "";
            try
            {
                var query = "select * from test where appointment_id = " + this.dgvAppointment.Rows[rowIndex].Cells["appointment_id"].Value + "";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result.Data.Rows.Count != 1)
                {
                    MessageBox.Show("No result found");
                    return;
                }
                testFee = result.Data.Rows[0]["testfee"].ToString();
                txtTestFee.Text = testFee;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;
            }
            txtAppointmentFee.Text = appointmentFee;
            int totalFee = int.Parse(appointmentFee) + int.Parse(testFee);
            txtTotalFee.Text = totalFee.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtPaymentID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM payment WHERE payment_id=" + txtPaymentID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadPayment();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
    }
}

