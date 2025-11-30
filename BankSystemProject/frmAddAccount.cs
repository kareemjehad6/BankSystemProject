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
    public partial class frmAddAccount : Form
    {
        public frmAddAccount()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            



            int customerID = Convert.ToInt32(txtCustomerID.Text); // تحويل النص إلى رق

            if (!clsCustomer.IsExit(customerID))
            {
                MessageBox.Show("CustomerID shoud be exixts \n");
                return;
            }


            decimal Balance= Convert.ToDecimal(txtBalance.Text);

            if (Balance < 0)
            {
                MessageBox.Show("Balance must be greater than 0  \n");
                return;
            }

            clsAccount Account = new clsAccount();
            Account.CustomerID = customerID;
            Account.Balance = Balance;
            if (Account.Save())
                MessageBox.Show("Account with ID " + Account.AccountID + " Added Successfully\n");
            else MessageBox.Show("Error\n");


            lblCaption.Text = "Update Account";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();

        }
    }
}
