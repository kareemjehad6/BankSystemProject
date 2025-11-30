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
    public partial class frmAddOrUpdateClients : Form
    {
        int ClientID = 0;
        clsCustomer Customer;
        public frmAddOrUpdateClients(int ClinetId)
        {
            InitializeComponent();
            ClientID = ClinetId;
            txtClinetID.Enabled = false;
        }
       
        private void _LoadData()
        {
            if (ClientID == -1)
            {
                lblCaption.Text = "AddClient";
                Customer = new clsCustomer();
            }
            else
            {
                lblCaption.Text = "Update Client" + ClientID;
                Customer = clsCustomer.FindCustomer(ClientID);
                if (Customer != null)
                {
                    txtClinetID.Text = Customer.CustomerID.ToString();
                    txtName.Text = Customer.Name;
                    txtEmail.Text = Customer.Email ;
                    txtPhone.Text = Customer.Phone;
                }
            }
        }
        private void frmAddOrUpdateClients_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {
            Customer.Name = txtName.Text;
            Customer.Email = txtEmail.Text;
            Customer.Phone = txtPhone.Text;
            if(Customer.Save())
            {
                MessageBox.Show("Data saved successfullt");
            }
            else 
            {
                MessageBox.Show("Data is not saved successfullt !");
            }
            lblCaption.Text = " Update Client  " + Customer.CustomerID;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
