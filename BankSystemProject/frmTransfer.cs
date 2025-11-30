using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankSystemProject
{
    public partial class frmTransfer : Form
    {
        public frmTransfer()
        {
            InitializeComponent();
        }
        clsAccount AccountS;
        clsAccount AccountD;
        private void frmTransfer_Load(object sender, EventArgs e)
        {
            txtAccountDist.Enabled = false;
            txtAmount.Enabled = false;
            btnSerchD.Enabled = false;
            btnTransfer.Enabled = false;    
        }

        private void btnSerchS_Click(object sender, EventArgs e)
        {
            string AccountNumber = txtAccountSource.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(AccountNumber))
            {
                MessageBox.Show("Please Enter AccountID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountSource.Focus();
                return;
            }


            if (!int.TryParse(txtAccountSource.Text, out int AccountID))
            {
                MessageBox.Show("Non valid!");
                return;
            }


            AccountS = clsAccount.FindAccount(AccountID);
            if (AccountS == null)
            {
                MessageBox.Show("Account whith AccountID " + AccountID + " Not found !");
                return;
            }

            txtAccountSource.Enabled = false;
            btnSerchS.Enabled = false;
            lblAccountIDS.Text = AccountS.AccountID.ToString();
            lblBalanceS.Text = AccountS.Balance.ToString();

            txtAccountDist.Enabled = true;
            btnSerchD.Enabled = true;

        }

        private void btnSerchD_Click(object sender, EventArgs e)
        {
            string AccountNumber = txtAccountDist.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(AccountNumber))
            {
                MessageBox.Show("Please Enter AccountID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountDist.Focus();
                return;
            }


            if (!int.TryParse(txtAccountDist.Text, out int AccountID))
            {
                MessageBox.Show("Non valid!");
                return;
            }


            AccountD = clsAccount.FindAccount(AccountID);
            if (AccountD == null)
            {
                MessageBox.Show("Account whith AccountID " + AccountID + " Not found !");
                return;
            }



            lblAccountIDD.Text = AccountD.AccountID.ToString();
            lblBlanceD.Text  = AccountD.Balance.ToString();

            txtAmount.Enabled = true;
            btnTransfer.Enabled = true;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            string AmountStr = txtAmount.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(AmountStr))
            {
                MessageBox.Show("Please Enter Amount!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountSource.Focus();
                return;
            }


            if (!decimal.TryParse(txtAmount.Text, out decimal Amount))
            {
                MessageBox.Show("Non valid!");
                return;
            }

           if(Amount> AccountS.Balance)
            {
                MessageBox.Show("Amount shoud be less than Or equla AccountBalance !");
                return;
            }

            if (AccountS.Transfer(AccountD, Amount))
            {
                MessageBox.Show("Data Saved Success");
                lblBalanceS.Text = AccountS.Balance.ToString();
                lblBlanceD.Text= AccountD.Balance.ToString();
            }
            else
            {
                MessageBox.Show("Error ");
                return;
            }
            
        }
    }
}
