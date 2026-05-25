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
    public partial class RegisterPatient : Form
    {
        public RegisterPatient()
        {
            InitializeComponent();
        }
        private void GetRegisterInfo()
        {
            try
            {
                var query_1 = "Select * from patient ";


                var result_1 = DbAccessHelper.GetQueryData(query_1);
                if (result_1.HasError)
                {
                    MessageBox.Show(result_1.Message);
                    return;
                }



                this.dgvRegister.AutoGenerateColumns = false;
                this.dgvRegister.DataSource = result_1.Data;
                this.dgvRegister.Refresh();
                this.dgvRegister.ClearSelection();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void resetForm()
        {
            txtPatientName.Text = txtPhone.Text = string.Empty;
            rbFemale.Checked = rbMale.Checked = false;
            dtpDOB.Value = DateTime.Now;
            txtID.Text = "Auto Generated";
        }

        private void LoadRegister()
        {
            try
            {
                this.GetRegisterInfo();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {

                this.LoadRegister();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Patient WHERE patient_id=" + txtID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadRegister();
                this.resetForm();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void dgvRegister_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvRegister.Rows[rowIndex];
            var id = data.Cells[0].Value.ToString();


            var query = "select * from patient where patient_id=" + id;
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

            txtID.Text = result.Data.Rows[0]["patient_id"].ToString();
            txtPhone.Text = result.Data.Rows[0]["phone"].ToString();
            txtPatientName.Text = result.Data.Rows[0]["FullName"].ToString();

        }

        private void RegisterPatient_Load(object sender, EventArgs e)
        {
            this.LoadRegister();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            var ID = txtID.Text;
            var name = txtPatientName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required");
                return;
            }
            string gender = "";
            if (rbMale.Checked)
            {
                gender = rbMale.Text;
            }
            if (rbFemale.Checked)
            {
                gender = rbFemale.Text;
            }
            DateTime dob = dtpDOB.Value;
            var phone = txtPhone.Text;
            try
            {

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("First name and Last name are required.");
                    return;
                }
                int id;
                var query = string.Empty;
                if (!int.TryParse(txtID.Text, out id))
                {
                    query = "INSERT INTO Patient (Full_Name, Phone, dob, gender) values ('" + name + "','" + phone + "','"
                     + dob.ToString("yyyy-MM-dd") + "','" + gender + "'" + ")";
                }
                else
                {
                    query = "UPDATE Patient SET full_name='" + name + "',phone='" + phone + "',gender='" + gender + "' where patient_id=" + txtID.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadRegister();
                this.resetForm();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }

        }

        private void dgvRegister_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvRegister.Rows[rowIndex];
            var id = data.Cells[0].Value.ToString();
            var name = data.Cells[1].Value.ToString();
            var phone = data.Cells[2].Value.ToString();
            var dob = data.Cells[3].Value;


            var query = "select * from patient where Patient_id=" + id;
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

            txtID.Text = result.Data.Rows[0]["patient_id"].ToString();
            txtPatientName.Text = result.Data.Rows[0]["Full_Name"].ToString();
            txtPhone.Text = result.Data.Rows[0]["phone"].ToString();

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            this.resetForm();
        }

        private void dgvRegister_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
