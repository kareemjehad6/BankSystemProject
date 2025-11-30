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
    public partial class frmAccounts : Form
    {
        public frmAccounts()
        {
            InitializeComponent();
          
        }

        private void frmAccounts_Load(object sender, EventArgs e)
        {
            DataTable Table = clsAccount.ListAccounts();
            dataGridView1.DataSource = Table;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = true;
            }
          

        }

        private void btnSerch_Click(object sender, EventArgs e)
        {
            string accountNumber = txtAccountID.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(accountNumber))
            {
                MessageBox.Show("Please Enter AccountID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountID.Focus();
                return;
            }

            // 2️⃣ التحقق إذا يحتوي على حروف أو رموز
            if (!accountNumber.All(char.IsDigit))
            {
                MessageBox.Show("AccountID must contain only digits!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountID.Focus();
                return;
            }
            dataGridView1.ClearSelection();

            bool found = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["AccountID"].Value != null &&
                    row.Cells["AccountID"].Value.ToString() == accountNumber)
                {
                    row.Selected = true;   // يحدد الصف
                    dataGridView1.FirstDisplayedScrollingRowIndex = row.Index; // يظهر الصف
                    found = true;
                    break;
                }
            }

            if (!found)
                MessageBox.Show("Account not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        
    }
        private void LoadAccounts()
        {
            dataGridView1.DataSource = clsAccount.ListAccounts();
        }
        private void btnAddNewAccount_Click(object sender, EventArgs e)
        {
            frmAddAccount Add =new frmAddAccount();
            Add.ShowDialog();

            LoadAccounts();
        }

        private void btnDisactive_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please choise record from table first !",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // جلب ID الحساب
            int accountID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AccountID"].Value);

            // تنفيذ عملية إلغاء التفعيل
            bool result = clsAccount.DeactivateAccount(accountID);

            if (result)
            {
                MessageBox.Show("Disactive Account Success!");
                LoadAccounts(); // إعادة تحميل الجدول بعد التغيير
            }
            else
            {
                MessageBox.Show("Error.");
            }
        }
    }
    }

