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
    public partial class frmLogIN : Form
    {
        public frmLogIN()
        {
            InitializeComponent();
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.LogIn(txtUserName.Text,txtPassWord.Text);
            if (User != null)
            {
                clsUtilieties.CurrentUser = User;
                frmMainMenue MainMenue = new frmMainMenue();
                MainMenue.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("UserName or PassWord not valid  !\n");
                txtUserName.Text = "";
                txtPassWord.Text = "";
                return;
            }
        }
    }
}
