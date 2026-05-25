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
    public partial class DoctorM : Form
    {
        public DoctorM()
        {
            InitializeComponent();
        }
        public void rd()
        {
            this.dgvMed.ClearSelection();
            this.dgv1.ClearSelection();
            this.dgv2.ClearSelection();
        }
        private void GetAppData()
        {
            try
            {
                var query = "Select * from Appointment";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.cbA.DisplayMember = "Appointment_ID";
                this.cbA.ValueMember = "Med_ID";
                this.cbA.DataSource = result.Data;
                this.cbA.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadD()
        {
            try
            {
                var query = "Select * from Medicine ";
                var query1 = "Select * from Appointment ";
                var query2 = "Select * from Diagnosis";
                var result = DbAccessHelper.GetQueryData(query);
                var result1 = DbAccessHelper.GetQueryData(query1);
                var result2 = DbAccessHelper.GetQueryData(query2);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result1.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result2.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.dgvMed.AutoGenerateColumns = false;
                this.dgv1.AutoGenerateColumns = false;
                this.dgv2.AutoGenerateColumns = false;
                this.dgvMed.DataSource = result.Data;
                this.dgv1.DataSource = result1.Data;
                this.dgv2.DataSource = result2.Data;
                this.dgvMed.Refresh();
                this.dgv1.Refresh();
                this.dgv2.Refresh();
                this.dgvMed.ClearSelection();
                this.dgv1.ClearSelection();
                this.dgv2.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        public void Reset()
        {
            cbA.Text = txtMN.Text = string.Empty;
            txtSearch.Text = string.Empty;
            txtA.Text = txtP.Text = txtD.Text = txtDescription.Text = string.Empty;
            txtMID.Text = "Auto Generated";
        }
        private void dgvApp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgvMed.Rows[rowIndex];
            //var Appid = data.Cells[].Value.ToString();
            var MedID = data.Cells[0].Value.ToString();
            var MName = data.Cells[1].Value.ToString();

            //cbA.Text = Appid;
            txtMID.Text = MedID;
            txtMN.Text = MName;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id;
            if (!int.TryParse(txtMID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Medicine WHERE Med_ID=" + txtMID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadD();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            this.LoadD();
        }

        private void Medicine_Load(object sender, EventArgs e)
        {
            this.LoadD();
        }

        private void Medicine_Load_1(object sender, EventArgs e)
        {
            this.LoadD();
            this.GetAppData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string M = txtMN.Text;
            string c = cbA.Text;
            if (string.IsNullOrWhiteSpace(M) || string.IsNullOrWhiteSpace(c))
            {
                MessageBox.Show("Medicine name and Appointment ID is required.");
                return;
            }
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtMID.Text, out id))
                {
                    query = "INSERT INTO Medicine(MedicineName,Appointment_ID) values ('" + M + "','"+c+"')";
                }
                else
                {
                    query = "UPDATE Medicine SET MedicineName='" + M + "' where Med_ID=" + txtMID.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadD();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Reset();
        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            this.Reset();
            this.LoadD();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtA.Text = txtD.Text = txtDescription.Text = txtP.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int id;
            if (!int.TryParse(txtD.Text, out id))
            {
                MessageBox.Show("Please select a Row from Diagnosis");
                return;

            }
            try
            {
                var query = "DELETE FROM Diagnosis WHERE Diagnosis_ID=" + txtD.Text;
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadD();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string D = txtDescription.Text;
            string AID = txtA.Text;
            if (string.IsNullOrWhiteSpace(D))
            {
                MessageBox.Show("Description are required.");
                return;
            }

            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtD.Text, out id))
                {
                    query = "INSERT INTO Diagnosis(Description,Appointment_ID) values ('" + D + "','" + AID + "')";
                }
                else
                {
                    query = "UPDATE Diagnosis SET Description='" + D + "',Appointment_ID='" + AID + "' where Diagnosis_ID=" + txtD.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadD();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }
        }

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var data = this.dgv1.Rows[rowIndex];
            var Appid = data.Cells[0].Value.ToString();
            var PatID = data.Cells[1].Value.ToString();
            txtA.Text = Appid;
            txtP.Text = PatID;
        }

        private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.Reset();
            var rowIndex = e.RowIndex;
            var data = this.dgv2.Rows[rowIndex];
            var Appid = data.Cells[2].Value.ToString();
            var DID = data.Cells[0].Value.ToString();
            var Dis = data.Cells[1].Value.ToString();
            txtA.Text = Appid;
            txtD.Text = DID;
            txtDescription.Text = Dis;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var Search = txtSearch.Text;
                int id;
                var query = "select * from Medicine where MedicineName like'%" + Search + "%'";
                if (int.TryParse(Search, out id))
                {
                    query = query + "OR Med_ID='" + Search + "'";
                }

                if (string.IsNullOrWhiteSpace(Search)) { return; }
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                if (result.Data.Rows.Count == 0)
                {
                    MessageBox.Show("No result found");
                    return;
                }
                this.dgvMed.AutoGenerateColumns = false;
                this.dgvMed.DataSource = result.Data;
                this.dgvMed.Refresh();
                this.dgvMed.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;

            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Reset();
        }

        private void dgvMed_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbA_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
