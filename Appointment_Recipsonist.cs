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

    public partial class Appointment_Recipsonist : Form
    {

        private int selectedDoctorId;
        private int selectedPatientId;

        public Appointment_Recipsonist()
        {
            InitializeComponent();
        }
        private void GetAppointment()
        {
            try
            {
                var query_1 = "Select * from appointment ";
                var query_2 = "SELECT * FROM USERS WHERE TYPEID = 1";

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

                this.dgvAppointment.AutoGenerateColumns = false;
                this.dgvAppointment.DataSource = result_1.Data;
                this.dgvAppointment.Refresh();
                this.dgvAppointment.ClearSelection();

                this.dgvDoctor.AutoGenerateColumns = false;
                this.dgvDoctor.DataSource = result_2.Data;
                this.dgvDoctor.Refresh();
                this.dgvDoctor.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void resetForm()
        {
            txtAppointmentID.Text = "Auto Generated";
            txtPhone.Text = string.Empty;
            rbCancelled.Checked = false;
            rbPending.Checked = false;
            lblPatientId.Text = "0";
            lblDoctorId.Text = "0";
            txtAppointmentFee.Text = string.Empty;
            dtpAppointmentDate.Value = DateTime.Now;
        }
        private void LoadAppointment()
        {
            this.GetAppointment();
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            this.LoadAppointment();
        }

        private void dgvAppointment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvAppointment.Rows[rowIndex];
            var id = data.Cells[0].Value.ToString();

            var query = "select * from Appointment where appointment_id=" + id;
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

            txtAppointmentID.Text = result.Data.Rows[0]["Appointment_id"].ToString();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.GetAppointment();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var ID = txtAppointmentID.Text;
            var patientId = lblPatientId.Text;
            var doctorId = lblDoctorId.Text;
            var appointmentFee = int.Parse(txtAppointmentFee.Text.ToString());
            string appointmentStatus = "";
            if (rbPending.Checked)
            {
                appointmentStatus = rbPending.Text;
            }
            if (rbCancelled.Checked)
            {
                appointmentStatus = rbCancelled.Text;
            }
            DateTime appointmentDate = dtpAppointmentDate.Value;

            try
            {

                if (string.IsNullOrWhiteSpace(appointmentStatus))
                {
                    MessageBox.Show("Status is required.");
                    return;
                }
                int id;
                var query = string.Empty;
                if (!int.TryParse(txtAppointmentID.Text, out id))
                {
                    query = "INSERT INTO Appointment (date, status, doctor_id, patient_id, appointmentFee)" +
                        " values ('" + appointmentDate.ToString("yyyy-MM-dd") + "','" + appointmentStatus + "'," +
                        "'" + doctorId + "','" + patientId + "'," + appointmentFee + ")";
                }
                else
                {
                    query = "UPDATE appointment SET status = '" + appointmentStatus + "', date='" + appointmentDate.ToString("yyyy-MM-dd") + "'," +
                        " appointmentfee = " + appointmentFee + "" +
                        " where appointment_id='" + id + "'";
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadAppointment();
                this.resetForm();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAppointmentID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query_1 = "DELETE FROM appointment WHERE appointment_id=" + id + "";
                var query_2 = "DELETE FROM test where appointment_id=" + id + "";
                var query_3 = "delete from payment where appointment_id=" + id + "";

                var result_2 = DbAccessHelper.ExecuteNonResultQuery(query_2);
                if (result_2.HasError)
                {
                    MessageBox.Show(result_2.Message);
                    return;
                }

                var result_1 = DbAccessHelper.ExecuteNonResultQuery(query_1);
                if (result_1.HasError)
                {
                    MessageBox.Show(result_1.Message);
                    return;
                }

                var result_3 = DbAccessHelper.ExecuteNonResultQuery(query_3);
                if (result_3.HasError)
                {
                    MessageBox.Show(result_3.Message);
                    return;
                }
                this.LoadAppointment();
                this.resetForm();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            resetForm();
        }

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            var patientPhone = txtPhone.Text;
            try
            {
                var query = "select * from patient where phone='" + patientPhone + "' ";
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result.Data.Rows.Count == 0)
                {
                    MessageBox.Show("Register Patient First");
                    return;
                }
                lblPatientId.Text = result.Data.Rows[0]["patient_id"].ToString();
                this.dgvPatient.AutoGenerateColumns = false;
                this.dgvPatient.DataSource = result.Data;
                this.dgvPatient.Refresh();
                this.dgvPatient.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;

            }

        }

        private void dgvDoctor_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var doctorName = this.dgvDoctor.Rows[rowIndex].Cells[0].Value.ToString();
            try
            {
                var query = "SELECT * FROM USERS WHERE FULLNAME= '" + doctorName + "'";
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                }

                if (result.Data.Rows.Count == 0)
                {
                    MessageBox.Show("No result found");
                }

                if (doctorName == result.Data.Rows[0]["FULLNAME"].ToString())
                {
                    selectedDoctorId = int.Parse(result.Data.Rows[0]["USER_ID"].ToString());
                }

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;
            }

            lblDoctorId.Text = selectedDoctorId.ToString();
            dgvDoctor.ClearSelection();
        }

    }


}
