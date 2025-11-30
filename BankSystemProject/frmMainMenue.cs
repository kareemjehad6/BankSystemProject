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
    public partial class frmMainMenue : Form
    {
        public frmMainMenue()
        {
            InitializeComponent();
        }



        private void LoadForm(Form frm)
        {
            panel1.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panel1.Controls.Add(frm);
            frm.Show();
        }

        private void btnAccounts_Click(object sender, EventArgs e)
        {
            LoadForm(new frmAccounts());
        }

        private void btnCLients_Click(object sender, EventArgs e)
        {
            LoadForm(new frmClients());
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            LoadForm(new frmDepositOrWithDraw(enProcess.Deposit));
        }

        private void btnWithDraw_Click(object sender, EventArgs e)
        {
            LoadForm(new frmDepositOrWithDraw(enProcess.WithDraw));
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            LoadForm(new frmTransfer());
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            LoadForm(new frmTransactions()); 
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if(clsUtilieties.CurrentUser.Role!=1)
            {
                MessageBox.Show("Access denied !");
                return;
            }

            LoadForm(new frmUsers());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("هل تريد تسجيل الخروج؟", "تأكيد",
          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (dr == DialogResult.Yes)
            {
                // إلغاء الجلسة
                clsUtilieties.CurrentUser = null;

                // إظهار شاشة تسجيل الدخول
                frmLogIN login = new frmLogIN();
                login.Show();

                // إخفاء الشاشة الحالية (Main Form)
                this.Hide();
            }

        }
    }
}
