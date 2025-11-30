namespace BankSystemProject
{
    partial class frmAccounts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAccountID = new System.Windows.Forms.TextBox();
            this.btnSerch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddNewAccount = new System.Windows.Forms.Button();
            this.btnDisactive = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 179);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(917, 343);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label1.Location = new System.Drawing.Point(76, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "AccountID";
            // 
            // txtAccountID
            // 
            this.txtAccountID.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAccountID.Location = new System.Drawing.Point(282, 96);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.Size = new System.Drawing.Size(151, 44);
            this.txtAccountID.TabIndex = 2;
            // 
            // btnSerch
            // 
            this.btnSerch.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnSerch.Location = new System.Drawing.Point(513, 89);
            this.btnSerch.Name = "btnSerch";
            this.btnSerch.Size = new System.Drawing.Size(148, 59);
            this.btnSerch.TabIndex = 3;
            this.btnSerch.Text = "Serch";
            this.btnSerch.UseVisualStyleBackColor = true;
            this.btnSerch.Click += new System.EventHandler(this.btnSerch_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label2.Font = new System.Drawing.Font("Tahoma", 30F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(241, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(471, 60);
            this.label2.TabIndex = 4;
            this.label2.Text = "Accounts Managmet";
            // 
            // btnAddNewAccount
            // 
            this.btnAddNewAccount.Font = new System.Drawing.Font("Tahoma", 18F);
            this.btnAddNewAccount.Location = new System.Drawing.Point(462, 549);
            this.btnAddNewAccount.Name = "btnAddNewAccount";
            this.btnAddNewAccount.Size = new System.Drawing.Size(267, 78);
            this.btnAddNewAccount.TabIndex = 5;
            this.btnAddNewAccount.Text = "AddNewAccount";
            this.btnAddNewAccount.UseVisualStyleBackColor = true;
            this.btnAddNewAccount.Click += new System.EventHandler(this.btnAddNewAccount_Click);
            // 
            // btnDisactive
            // 
            this.btnDisactive.Font = new System.Drawing.Font("Tahoma", 18F);
            this.btnDisactive.Location = new System.Drawing.Point(140, 549);
            this.btnDisactive.Name = "btnDisactive";
            this.btnDisactive.Size = new System.Drawing.Size(267, 78);
            this.btnDisactive.TabIndex = 6;
            this.btnDisactive.Text = "DicactiveAccount";
            this.btnDisactive.UseVisualStyleBackColor = true;
            this.btnDisactive.Click += new System.EventHandler(this.btnDisactive_Click);
            // 
            // frmAccounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(923, 656);
            this.Controls.Add(this.btnDisactive);
            this.Controls.Add(this.btnAddNewAccount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSerch);
            this.Controls.Add(this.txtAccountID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "frmAccounts";
            this.Text = "frmAccounts";
            this.Load += new System.EventHandler(this.frmAccounts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAccountID;
        private System.Windows.Forms.Button btnSerch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddNewAccount;
        private System.Windows.Forms.Button btnDisactive;
    }
}