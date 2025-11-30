using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankSystemProject
{
    public partial class frmAddOrUpdateUsers : Form
    {
        int UserID;
        clsUser User;
        public frmAddOrUpdateUsers(int UserId)
        {
            InitializeComponent();
            UserID = UserId;
        }

        private void frmAddOrUpdateUsers_Load(object sender, EventArgs e)
        {


            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");

            txtUserID.Enabled = false;
            if (UserID==-1)
            {
                lblCaption.Text = "Add New User ";
                User = new clsUser();
                return;
            }


            lblCaption.Text = " Update User ";
            User = clsUser.FindUser(UserID);
            if (User == null)
            {
                MessageBox.Show("User not foind !");
                return;
            }
            txtUserID.Text = User.UserID.ToString();
            txtUserName.Text = User.UserName.ToString();    
            txtPassWord.Text = User.Password.ToString();
            txtFullName.Text = User.FullName.ToString();
            cmbRole.SelectedIndex = User.Role - 1;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            User.UserName = txtUserName.Text;
            User.Password = txtPassWord.Text;
            User.FullName = txtFullName.Text;
            User.Role = (byte)(cmbRole.SelectedIndex + 1);

            if (User.Save())
            {
                MessageBox.Show("Data saved successfullt");
            }
            else
            {
                MessageBox.Show("Data is not saved successfullt !");
            }
            lblCaption.Text = " Update Client  " + User.UserID;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
