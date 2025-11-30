namespace BankSystemProject
{
    partial class frmDepositOrWithDraw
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
            this.lblCaption = new System.Windows.Forms.Label();
            this.grbAccountInfo = new System.Windows.Forms.GroupBox();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblCustomerID = new System.Windows.Forms.Label();
            this.lblAccountID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAccountID = new System.Windows.Forms.TextBox();
            this.btnSerch = new System.Windows.Forms.Button();
            this.grbProcess = new System.Windows.Forms.GroupBox();
            this.btnDepositOrWith = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.grbAccountInfo.SuspendLayout();
            this.grbProcess.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCaption
            // 
            this.lblCaption.AutoSize = true;
            this.lblCaption.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblCaption.Font = new System.Drawing.Font("Tahoma", 30F);
            this.lblCaption.ForeColor = System.Drawing.Color.White;
            this.lblCaption.Location = new System.Drawing.Point(175, 33);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(382, 60);
            this.lblCaption.TabIndex = 7;
            this.lblCaption.Text = "Deposit Account";
            // 
            // grbAccountInfo
            // 
            this.grbAccountInfo.Controls.Add(this.lblIsActive);
            this.grbAccountInfo.Controls.Add(this.lblBalance);
            this.grbAccountInfo.Controls.Add(this.lblCustomerID);
            this.grbAccountInfo.Controls.Add(this.lblAccountID);
            this.grbAccountInfo.Controls.Add(this.label6);
            this.grbAccountInfo.Controls.Add(this.label5);
            this.grbAccountInfo.Controls.Add(this.label4);
            this.grbAccountInfo.Controls.Add(this.label3);
            this.grbAccountInfo.Location = new System.Drawing.Point(99, 234);
            this.grbAccountInfo.Name = "grbAccountInfo";
            this.grbAccountInfo.Size = new System.Drawing.Size(598, 447);
            this.grbAccountInfo.TabIndex = 8;
            this.grbAccountInfo.TabStop = false;
            this.grbAccountInfo.Text = "AccountInfo";
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblIsActive.Location = new System.Drawing.Point(393, 355);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(66, 41);
            this.lblIsActive.TabIndex = 12;
            this.lblIsActive.Text = "???";
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblBalance.Location = new System.Drawing.Point(393, 256);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(66, 41);
            this.lblBalance.TabIndex = 11;
            this.lblBalance.Text = "???";
            // 
            // lblCustomerID
            // 
            this.lblCustomerID.AutoSize = true;
            this.lblCustomerID.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblCustomerID.Location = new System.Drawing.Point(393, 157);
            this.lblCustomerID.Name = "lblCustomerID";
            this.lblCustomerID.Size = new System.Drawing.Size(66, 41);
            this.lblCustomerID.TabIndex = 10;
            this.lblCustomerID.Text = "???";
            // 
            // lblAccountID
            // 
            this.lblAccountID.AutoSize = true;
            this.lblAccountID.Font = new System.Drawing.Font("Tahoma", 20F);
            this.lblAccountID.Location = new System.Drawing.Point(393, 58);
            this.lblAccountID.Name = "lblAccountID";
            this.lblAccountID.Size = new System.Drawing.Size(66, 41);
            this.lblAccountID.TabIndex = 9;
            this.lblAccountID.Text = "???";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label6.Location = new System.Drawing.Point(6, 355);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 41);
            this.label6.TabIndex = 8;
            this.label6.Text = "IsActive";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label5.Location = new System.Drawing.Point(13, 256);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 41);
            this.label5.TabIndex = 7;
            this.label5.Text = "Balance";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label4.Location = new System.Drawing.Point(6, 157);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(196, 41);
            this.label4.TabIndex = 6;
            this.label4.Text = "CustomerID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label3.Location = new System.Drawing.Point(13, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 41);
            this.label3.TabIndex = 5;
            this.label3.Text = "AccountID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label1.Location = new System.Drawing.Point(92, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 41);
            this.label1.TabIndex = 4;
            this.label1.Text = "AccountID";
            // 
            // txtAccountID
            // 
            this.txtAccountID.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAccountID.Location = new System.Drawing.Point(298, 155);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.Size = new System.Drawing.Size(151, 44);
            this.txtAccountID.TabIndex = 5;
            // 
            // btnSerch
            // 
            this.btnSerch.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnSerch.Location = new System.Drawing.Point(529, 148);
            this.btnSerch.Name = "btnSerch";
            this.btnSerch.Size = new System.Drawing.Size(148, 59);
            this.btnSerch.TabIndex = 6;
            this.btnSerch.Text = "Serch";
            this.btnSerch.UseVisualStyleBackColor = true;
            this.btnSerch.Click += new System.EventHandler(this.btnSerch_Click);
            // 
            // grbProcess
            // 
            this.grbProcess.Controls.Add(this.btnDepositOrWith);
            this.grbProcess.Controls.Add(this.txtAmount);
            this.grbProcess.Controls.Add(this.label7);
            this.grbProcess.Location = new System.Drawing.Point(90, 704);
            this.grbProcess.Name = "grbProcess";
            this.grbProcess.Size = new System.Drawing.Size(639, 103);
            this.grbProcess.TabIndex = 9;
            this.grbProcess.TabStop = false;
            this.grbProcess.Text = "Process";
            // 
            // btnDepositOrWith
            // 
            this.btnDepositOrWith.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnDepositOrWith.Location = new System.Drawing.Point(400, 9);
            this.btnDepositOrWith.Name = "btnDepositOrWith";
            this.btnDepositOrWith.Size = new System.Drawing.Size(202, 84);
            this.btnDepositOrWith.TabIndex = 14;
            this.btnDepositOrWith.Text = "Deposit";
            this.btnDepositOrWith.UseVisualStyleBackColor = true;
            this.btnDepositOrWith.Click += new System.EventHandler(this.btnDepositOrWith_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAmount.Location = new System.Drawing.Point(203, 30);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(151, 44);
            this.txtAmount.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label7.Location = new System.Drawing.Point(-5, 21);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(165, 51);
            this.label7.TabIndex = 12;
            this.label7.Text = "Amount";
            // 
            // frmDepositOrWithDraw
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 827);
            this.Controls.Add(this.grbProcess);
            this.Controls.Add(this.grbAccountInfo);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.btnSerch);
            this.Controls.Add(this.txtAccountID);
            this.Controls.Add(this.label1);
            this.Name = "frmDepositOrWithDraw";
            this.Text = "Transactions";
            this.Load += new System.EventHandler(this.frmDepositOrWithDraw_Load);
            this.grbAccountInfo.ResumeLayout(false);
            this.grbAccountInfo.PerformLayout();
            this.grbProcess.ResumeLayout(false);
            this.grbProcess.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.GroupBox grbAccountInfo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblCustomerID;
        private System.Windows.Forms.Label lblAccountID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAccountID;
        private System.Windows.Forms.Button btnSerch;
        private System.Windows.Forms.GroupBox grbProcess;
        private System.Windows.Forms.Button btnDepositOrWith;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label7;
    }
}