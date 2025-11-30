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
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsUser.ListUser();
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = true;
            }
        }

        private void btnSerch_Click(object sender, EventArgs e)
        {
            string UserID = txtUserID.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(UserID))
            {
                MessageBox.Show("Please Enter UserID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserID.Focus();
                return;
            }

            // 2️⃣ التحقق إذا يحتوي على حروف أو رموز
            if (!UserID.All(char.IsDigit))
            {
                MessageBox.Show("UserID must contain only digits!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserID.Focus();
                return;
            }
            dataGridView1.ClearSelection();

            bool found = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["UserID"].Value != null &&
                    row.Cells["UserID"].Value.ToString() == UserID)
                {
                    row.Selected = true;   // يحدد الصف
                    dataGridView1.FirstDisplayedScrollingRowIndex = row.Index; // يظهر الصف
                    found = true;
                    break;
                }
            }

            if (!found)
                MessageBox.Show("User not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddOrUpdateUsers frm = new frmAddOrUpdateUsers(-1);
            frm.ShowDialog();
            dataGridView1.DataSource = clsUser.ListUser();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {


            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please choise record from table first !");
                return;
            }

            // 2) أخذ قيمة الـ ID من الصف المحدد
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
            frmAddOrUpdateUsers frm = new frmAddOrUpdateUsers(ID);
            frm.ShowDialog();
            dataGridView1.DataSource = clsUser.ListUser();
           
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please choise record from table first !");
                return;
            }

            // 2) أخذ قيمة الـ ID من الصف المحدد
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);
            if(clsUtilieties.CurrentUser.UserID == ID)
            {
                MessageBox.Show("you cant delete your Account Admin ! Donky");
                return;
            }
            clsUser.DeletUser(ID);
            dataGridView1.DataSource = clsUser.ListUser();
        }
    }
}
