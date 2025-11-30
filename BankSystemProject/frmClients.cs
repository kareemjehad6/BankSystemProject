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
    public partial class frmClients : Form
    {
        public frmClients()
        {
            InitializeComponent();
        }

        private void frmClients_Load(object sender, EventArgs e)
        {
            DataTable Table = clsCustomer.ListCustomer();
            dataGridView1.DataSource = Table;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = true;
            }

        }

        private void btnSerch_Click(object sender, EventArgs e)
        {
            
            string ClientID = txtClientID.Text.Trim();

            // 1️⃣ التحقق إذا الحقل فارغ
            if (string.IsNullOrEmpty(ClientID))
            {
                MessageBox.Show("Please Enter ClientID!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClientID.Focus();
                return;
            }

            // 2️⃣ التحقق إذا يحتوي على حروف أو رموز
            if (!ClientID.All(char.IsDigit))
            {
                MessageBox.Show("ClientID must contain only digits!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClientID.Focus();
                return;
            }
            dataGridView1.ClearSelection();

            bool found = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["CustomerID"].Value != null &&
                    row.Cells["CustomerID"].Value.ToString() == ClientID)
                {
                    row.Selected = true;   // يحدد الصف
                    dataGridView1.FirstDisplayedScrollingRowIndex = row.Index; // يظهر الصف
                    found = true;
                    break;
                }
            }

            if (!found)
                MessageBox.Show("Client not found", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        
        }

        private void btnAddNewClient_Click(object sender, EventArgs e)
        {
           frmAddOrUpdateClients frm = new frmAddOrUpdateClients(-1);
            frm.ShowDialog();

            dataGridView1.DataSource = clsCustomer.ListCustomer();
        }

        private void btnUpdateClient_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please choise record from table first !");
                return;
            }

            // 2) أخذ قيمة الـ ID من الصف المحدد
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CustomerID"].Value);
            frmAddOrUpdateClients frm = new frmAddOrUpdateClients(ID);
            frm.ShowDialog();
            dataGridView1.DataSource = clsCustomer.ListCustomer();

        }
    }
}
