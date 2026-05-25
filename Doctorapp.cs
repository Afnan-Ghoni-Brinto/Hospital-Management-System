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
    public partial class Doctorapp : Form
    {
        public Doctorapp()
        {
            InitializeComponent();
        }
        public void rd()
        {
            this.dgvO.ClearSelection();
            this.dgvApp.ClearSelection();
            this.dgv2.ClearSelection();
        }
        public void Reset()
        {
            txtAID.Text = "Auto Generated";
            txtPID.Text = "Auto Generated";
            txtTID.Text = "Auto Generated";
            cb1.Text = "Auto Generated";
            txtPN.Text = txtG.Text = txtP.Text = string.Empty;
            dtpT.Text = txtTN.Text = cb.Text = string.Empty;
            txtSearch.Text = string.Empty;
            this.dgvO.ClearSelection();
            this.dgvApp.ClearSelection();
            this.dgv2.ClearSelection();
        }
        private void LoadApp()
        {
            try
            {
                var query = "Select * from Patient ";
                var query1 = "Select * from Appointment";
                var query2 = "Select * from Test";

                var result = DbAccessHelper.GetQueryData(query);
                var result1 = DbAccessHelper.GetQueryData(query1);
                var result2 = DbAccessHelper.GetQueryData(query2);

                if (result.HasError) { MessageBox.Show(result.Message); return; }
                if (result1.HasError) { MessageBox.Show(result.Message); return; }
                if (result2.HasError) { MessageBox.Show(result.Message); return; }

                this.dgvApp.AutoGenerateColumns = false;
                this.dgv2.AutoGenerateColumns = false;
                this.dgvO.AutoGenerateColumns = false;
                this.dgvApp.DataSource = result.Data;
                this.dgv2.DataSource = result1.Data;
                this.dgvO.DataSource = result2.Data;
                this.dgvApp.Refresh();
                this.dgv2.Refresh();
                this.dgvO.Refresh();
                this.dgvApp.ClearSelection();
                this.dgv2.ClearSelection();
                this.dgvO.ClearSelection();
                this.Reset();

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void GetAppData()
        {
            try
            {
                var query = "Select * from Appointment";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError) { MessageBox.Show(result.Message); return; }
                this.cb1.DisplayMember = "Appointment_ID";
                this.cb1.ValueMember = "Test_ID";
                this.cb1.DataSource = result.Data;
                this.cb1.Refresh();
                this.cb1.Text = "Auto Generated";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Appointment_Load(object sender, EventArgs e)
        {
            this.LoadApp();
            this.GetAppData();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string stat = cb.SelectedItem == null ? string.Empty : cb.SelectedItem.ToString();
            if (string.IsNullOrWhiteSpace(stat))
            {
                MessageBox.Show("Status is required.");
                return;
            }
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtAID.Text, out id))
                {
                    query = "INSERT INTO Appointment (Status) VALUES ('"
               + stat + "')";
                }
                else
                {
                    query = "UPDATE appointment SET status='" + stat + "' where appointment_id=" + txtAID.Text;
                }

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadApp();
                this.Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Reset();
            this.LoadApp();
        }

        /*private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAID.Text, out id))
            {
                MessageBox.Show("Please select a row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Appointment WHERE Appointment_ID=" + txtAID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                this.LoadApp();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }*/

        private void dgvApp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtAID.Text = "Auto Generated";
            txtTID.Text = "Auto Generated";
            dtpT.Text = txtTN.Text = cb.Text = string.Empty;

            var rowIndex = e.RowIndex;
            var data = this.dgvApp.Rows[rowIndex];
            var A = data.Cells[0].Value.ToString();
            var b = data.Cells[1].Value.ToString();
            var c = data.Cells[2].Value.ToString();
            var d = data.Cells[3].Value.ToString();
            txtPID.Text = A;
            txtPN.Text = b;
            txtP.Text = c;
            txtG.Text = d;

        }
        private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtPN.Text = txtG.Text = txtP.Text = string.Empty;
            txtTID.Text = "Auto Generated";
            var rowIndex = e.RowIndex;
            var data = this.dgv2.Rows[rowIndex];
            var A = data.Cells[0].Value.ToString();
            var b = data.Cells[1].Value.ToString();
            var c = data.Cells[2].Value.ToString();
            txtPID.Text = A;
            txtAID.Text = b;
            cb.Text = c;

        }
        private void dgvO_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dtpT.Text = txtTN.Text = cb.Text = string.Empty;
            txtPID.Text = "Auto Generated";
            var rowIndex = e.RowIndex;
            var data = this.dgvO.Rows[rowIndex];
            var a = data.Cells[0].Value.ToString();
            var b = data.Cells[1].Value.ToString();
            var c = data.Cells[2].Value.ToString();
            var d = data.Cells[3].Value.ToString();
            txtTID.Text = a;
            txtTN.Text = b;
            dtpT.Text = c;
            txtAID.Text = d;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Reset();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTID.Text, out id))
            {
                MessageBox.Show("Please Select a Test row first!");
                return;

            }
            try
            {
                var query = "DELETE FROM Test WHERE Test_ID=" + txtTID.Text;

                var result3 = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result3.HasError)
                {
                    MessageBox.Show(result3.Message);
                    return;
                }
                this.LoadApp();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
        private void btnADD_Click_1(object sender, EventArgs e)
        {
            string TN = txtTN.Text;
            DateTime dop = dtpT.Value;
            string CB = cb1.Text;
            if (string.IsNullOrWhiteSpace(TN))
            {
                MessageBox.Show("Test Name is required.");
                return;
            }
            try
            {
                int id;
                var query = string.Empty;

                if (!int.TryParse(txtTID.Text, out id))
                {
                    query = "INSERT INTO Test(TestName,Date) values ('" + TN + "','" + dop + "')";
                }
                else
                {
                    query = "UPDATE Test SET TestName='" + TN + "',Appointment_ID='" + CB + "',Date='" + dop + "' where Test_id=" + txtTID.Text;
                }
                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                    return;
                }
                MessageBox.Show("saved.");
                this.LoadApp();
                this.Reset();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                throw;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var Search = txtSearch.Text;
                int id;
                var query = "select * from patient where FullName LIKE'%" + Search + "%'";
                if (int.TryParse(Search, out id))
                {
                    query = query + "OR Patient_ID='" + Search + "'";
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
                this.dgvApp.AutoGenerateColumns = false;
                this.dgvApp.DataSource = result.Data;
                this.dgvApp.Refresh();
                this.dgvApp.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvApp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
