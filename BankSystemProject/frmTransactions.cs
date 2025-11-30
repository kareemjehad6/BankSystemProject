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
    public partial class frmTransactions : Form
    {
        public frmTransactions()
        {
            InitializeComponent();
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


            if (!int.TryParse(txtAccountID.Text, out int AccountID))
            {
                MessageBox.Show("رقم الحساب غير صالح!");
                return;
            }


          clsAccount  Account = clsAccount.FindAccount(AccountID);
            if (Account == null)
            {
                MessageBox.Show("Account whith AccountID " + AccountID + " Not found !");
                return;
            }

            dataGridView1.DataSource = clsTransaction.GetAllTransactionsForAccount(AccountID);


        }
    }
}
