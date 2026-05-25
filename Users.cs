using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testHMS
{
    public partial class Users: Form
    {
        public Users()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            getuserTypeData();
            LoadUser();

        }

        private void LoadUsersGrid()
        {


        }

        private void getuserTypeData()
        {
            try
            {
                var query = "select * from UserType";
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message); return;
                }

                this.UserTypeComboBox.ValueMember = "TypeName";
                this.UserTypeComboBox.DisplayMember = "TypeName";
                
                this.UserTypeComboBox.DataSource = result.Data;



            }



            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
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
                var query = "select * from Users";
                var result = DbAccessHelper.GetQueryData(query);

                if (result.HasError)
                {
                    MessageBox.Show(result.Message); return;
                }

                UsersTableGrideView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


                UsersTableGrideView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                this.UsersTableGrideView.DataSource = result.Data;
                //this.UsersTableGrideView.AutoScrollOffset = 1;
                this.UsersTableGrideView.Refresh();
              
                this.UsersTableGrideView.ClearSelection();
                this.Refresh();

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

        private void ResetForm()
        {
            FullNameInput.Text = string.Empty;
            UserEmailInput.Text = string.Empty;
            UserPhoneInput.Text = string.Empty;
            UserPasswordInput.Text = string.Empty;
            UserSpecializationInput.Text = string.Empty;
            UserTypeComboBox.SelectedItem = null;
            this.UsersTableGrideView.ClearSelection();

        }

        private void UserSaveBtn_Click(object sender, EventArgs e)
        {
            var fullname = FullNameInput.Text;
            var email = UserEmailInput.Text;
            var phone = UserPhoneInput.Text;
            var password = UserPasswordInput.Text;
            var specialization = UserSpecializationInput.Text;

            var TypeName = UserTypeComboBox.SelectedValue.ToString();

            string query = "INSERT INTO Users (FullName, Password, Phone, Specialization, Email, TypeID) " + "VALUES ('" + fullname + "', '" + password + "', '" + phone + "', '" + specialization + "', '" + email + "', " + "(SELECT TypeID FROM UserType WHERE TypeName = '" + TypeName + "'))";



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
            FullNameInput.Text = UserPhoneInput.Text = UserPasswordInput.Text = UserEmailInput.Text = UserSpecializationInput.Text = UserTypeComboBox.Text = string.Empty;
            txtID.Text = "Auto Generated";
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
            getuserTypeData();
        }

        private void UserTableRefreshBtn_Click(object sender, EventArgs e)
        {
            LoadUsersGrid();
        }

        private void deleteUserBtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtID.Text == "Auto Genarated")
                {
                    MessageBox.Show("Please select a row First");
                    return;
                }

                var query = "delete from Users where User_ID=" + txtID.Text;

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
            ResetForm();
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
            this.ResetForm();

            var id = this.UsersTableGrideView.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtID.Text = id;

            var query = "select * from Users where User_ID=" + id;

            var result = DbAccessHelper.GetQueryData(query);
            if (result.HasError)
            {
                MessageBox.Show(result.Message);
                return;
            }

            var dt = result.Data;

            var fullname = dt.Rows[0]["FullName"].ToString();
            FullNameInput.Text = fullname;

            var password = dt.Rows[0]["Password"].ToString();
            UserPasswordInput.Text = password;

            var phone = dt.Rows[0]["Phone"].ToString();
            UserPhoneInput.Text = phone;

            var email = dt.Rows[0]["Email"].ToString();
            UserEmailInput.Text = email;

            var specialization = dt.Rows[0]["Specialization"].ToString();
            UserSpecializationInput.Text = specialization;

            var TypeID = dt.Rows[0]["TypeID"].ToString();
            this.UserTypeComboBox.SelectedValue = TypeID;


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
                var query = "select * from Users where FullName " +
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

        private void f2_Click(object sender, EventArgs e)
        {
            UserTypeManager utm = new UserTypeManager();
            utm.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

