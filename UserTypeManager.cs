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
    public partial class UserTypeManager : Form
    {
        public UserTypeManager()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

            LoadUser();

        }

        private void LoadUsersGrid()
        {


        }



        private void LoadUserTypesComboBox()
        {

        }

        private void getUserInfoData()
        {

        }


        private void LoadUser()
        {
            try
            {
                var query = "select * from UserType";
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message); return;
                }


                this.UsersTableGrideView.DataSource = result.Data;
                this.UsersTableGrideView.Refresh();
                this.UsersTableGrideView.ClearSelection();
                this.Refresh();
                UsersTableGrideView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


                UsersTableGrideView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void NewUserBtn_Click(object sender, EventArgs e)
        {

            Reset();
        }

        // private void ResetForm()
        // {
        //  UserTypeInput.Text = string.Empty;
        //  UserEmailInput.Text = string.Empty;
        // UserPhoneInput.Text = string.Empty;
        // UserPasswordInput.Text = string.Empty;
        //UserSpecializationInput.Text = string.Empty;
        // UserTypeComboBox.SelectedItem = null;
        // this.UsersTableGrideView.ClearSelection();

        // }

        private void UserSaveBtn_Click(object sender, EventArgs e)
        {


            var UserType = UserTypeInput.Text;

            string query = "INSERT INTO UserType (TypeName) " + "VALUES ('" + UserType + "')";



            var result = DbAccessHelper.ExecuteNonResultQuery(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }
            MessageBox.Show("saved.");
            this.LoadUser();
            this.Refresh();
        }


        public void Reset()
        {
            UserTypeInput.Text = string.Empty;
            txttypeID.Text = "Auto Generated";
        }

        private void UserTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void UserPhoneInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void UsersTableGrideView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void UserTableRefreshBtn_Click(object sender, EventArgs e)
        {
            LoadUsersGrid();
        }

        private void deleteUserBtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (txttypeID.Text == "Auto Genarated")
                {
                    MessageBox.Show("Please select a row First");
                    return;
                }

                var query = "delete from UserType where TypeID=" + txttypeID.Text;

                var result = DbAccessHelper.ExecuteNonResultQuery(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                }
                this.LoadUser();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            Reset();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UserRefreshBtn_Click(object sender, EventArgs e)
        {
            this.searchTextBox.Text = "";
            LoadUser();
        }

        private void UsersTableGrideView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.Reset();

            var id = this.UsersTableGrideView.Rows[e.RowIndex].Cells[0].Value.ToString();
            txttypeID.Text = id;

            var query = "select * from UserType where TypeID=" + id;

            var result = DbAccessHelper.GetQueryData(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            var dt = result.Data;

            var UserType = dt.Rows[0]["TypeName"].ToString();
            UserTypeInput.Text = UserType;


        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            try
            {

                var searchvalue = searchTextBox.Text;
                if (String.IsNullOrEmpty(searchvalue))
                {
                    return;
                }
                var query = "select * from Users where TypeName " +
                    "like '%" + searchvalue + "%'";
                var result = DbAccessHelper.GetQueryData(query);
                if (result.HasError)
                {
                    MessageBox.Show(result.Message);
                }
                this.UsersTableGrideView.AutoGenerateColumns = false;
                this.UsersTableGrideView.DataSource = result.Data;
                this.UsersTableGrideView.Refresh();
                this.UsersTableGrideView.ClearSelection();
                this.Refresh();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void FullNameInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttypeID_TextChanged(object sender, EventArgs e)
        {

        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
