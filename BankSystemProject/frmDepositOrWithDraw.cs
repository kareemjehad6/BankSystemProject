using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankSystemProject
{
   public  enum enProcess { Deposit=1 , WithDraw=2  }
    
    public partial class frmDepositOrWithDraw : Form
    {
        enProcess Process = enProcess.Deposit;
        public frmDepositOrWithDraw(enProcess process)
        {
            InitializeComponent();
            Process = process;
        }
        clsAccount Account;

        private void frmDepositOrWithDraw_Load(object sender, EventArgs e)
        {
            
            if (Process == enProcess.Deposit)
            {
                lblCaption.Text = " Deposit Account";
                btnDepositOrWith.Text = "Deposit";
            }
            else
            {
                lblCaption.Text = "WithDraw Account";
                btnDepositOrWith.Text = "WithDraw";
            }

            grbAccountInfo.Visible = false;
            grbProcess.Visible = false;
        }
        private void btnSerch_Click(object sender, EventArgs e)
        {
            string AccountNumber = txtAccountID.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(AccountNumber))
            {
                MessageBox.Show("Please Enter AccountID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountID.Focus();
                return;
            }

           
            if (!int.TryParse(txtAccountID.Text, out int  AccountID))
            {
                MessageBox.Show("رقم الحساب غير صالح!");
                return;
            }


             Account = clsAccount.FindAccount(AccountID);
            if (Account == null)
            {
                MessageBox.Show("Account whith AccountID " + AccountID + " Not found !");
                return;
            }

            lblAccountID.Text = Account.AccountID.ToString();
            lblCustomerID.Text = Account.CustomerID.ToString();
            lblBalance.Text = Account.Balance.ToString();
            lblIsActive.Text = Account.IsActive ? "Active" : "InActive";
            grbAccountInfo.Visible= true;

            grbProcess.Visible= true;



        }

        private void btnDepositOrWith_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAmount.Text))
            {
                MessageBox.Show("Please Enter Amount!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountID.Focus();
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal Amount))
            {
                MessageBox.Show("Non Valid!");
                return;
            }

            if (Amount <= 0)
            {
                MessageBox.Show("The amount must be greater than 0 ");
                return;
            }


            //
            if (Process == enProcess.Deposit)
            {
                if (Account.Deposit(Amount))
                {
                    MessageBox.Show("Data Saved Success");
                    lblBalance.Text = Account.Balance.ToString();
                    return;
                }
                else
                {
                    MessageBox.Show("Erroe in Deposit !");
                }
            }

            if (Amount > Account.Balance)
            {
                MessageBox.Show("The amount is greater than balance !");
                return;
            }

            if (Account.WithDraw(Amount))
            {
                MessageBox.Show("Data Saved Success");
                lblBalance.Text = Account.Balance.ToString();
                return;
            }
            else
            {
                MessageBox.Show("Erroe in WithDraw !");
            }
        }

       
    }
}
