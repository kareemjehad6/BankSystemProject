namespace BankSystemProject
{
    partial class frmTransfer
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
            this.btnSerchS = new System.Windows.Forms.Button();
            this.txtAccountSource = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSerchD = new System.Windows.Forms.Button();
            this.txtAccountDist = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBalanceS = new System.Windows.Forms.Label();
            this.lblAccountIDS = new System.Windows.Forms.Label();
            this.lblBlanceD = new System.Windows.Forms.Label();
            this.lblAccountIDD = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCaption
            // 
            this.lblCaption.AutoSize = true;
            this.lblCaption.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblCaption.Font = new System.Drawing.Font("Tahoma", 30F);
            this.lblCaption.ForeColor = System.Drawing.Color.White;
            this.lblCaption.Location = new System.Drawing.Point(194, 54);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(422, 60);
            this.lblCaption.TabIndex = 11;
            this.lblCaption.Text = "Transfer Accounts";
            // 
            // btnSerchS
            // 
            this.btnSerchS.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnSerchS.Location = new System.Drawing.Point(594, 177);
            this.btnSerchS.Name = "btnSerchS";
            this.btnSerchS.Size = new System.Drawing.Size(148, 59);
            this.btnSerchS.TabIndex = 10;
            this.btnSerchS.Text = "Serch";
            this.btnSerchS.UseVisualStyleBackColor = true;
            this.btnSerchS.Click += new System.EventHandler(this.btnSerchS_Click);
            // 
            // txtAccountSource
            // 
            this.txtAccountSource.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAccountSource.Location = new System.Drawing.Point(363, 184);
            this.txtAccountSource.Name = "txtAccountSource";
            this.txtAccountSource.Size = new System.Drawing.Size(151, 44);
            this.txtAccountSource.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label1.Location = new System.Drawing.Point(49, 179);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 51);
            this.label1.TabIndex = 8;
            this.label1.Text = "AccountSource";
            // 
            // btnSerchD
            // 
            this.btnSerchD.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnSerchD.Location = new System.Drawing.Point(594, 431);
            this.btnSerchD.Name = "btnSerchD";
            this.btnSerchD.Size = new System.Drawing.Size(148, 59);
            this.btnSerchD.TabIndex = 14;
            this.btnSerchD.Text = "Serch";
            this.btnSerchD.UseVisualStyleBackColor = true;
            this.btnSerchD.Click += new System.EventHandler(this.btnSerchD_Click);
            // 
            // txtAccountDist
            // 
            this.txtAccountDist.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAccountDist.Location = new System.Drawing.Point(363, 438);
            this.txtAccountDist.Name = "txtAccountDist";
            this.txtAccountDist.Size = new System.Drawing.Size(151, 44);
            this.txtAccountDist.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label2.Location = new System.Drawing.Point(-7, 433);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(364, 51);
            this.label2.TabIndex = 12;
            this.label2.Text = "AccountDistination";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label3.Location = new System.Drawing.Point(69, 269);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 36);
            this.label3.TabIndex = 15;
            this.label3.Text = "AccountID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label4.Location = new System.Drawing.Point(76, 352);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 36);
            this.label4.TabIndex = 16;
            this.label4.Text = "Blance";
            // 
            // lblBalanceS
            // 
            this.lblBalanceS.AutoSize = true;
            this.lblBalanceS.Font = new System.Drawing.Font("Tahoma", 18F);
            this.lblBalanceS.Location = new System.Drawing.Point(280, 352);
            this.lblBalanceS.Name = "lblBalanceS";
            this.lblBalanceS.Size = new System.Drawing.Size(57, 36);
            this.lblBalanceS.TabIndex = 18;
            this.lblBalanceS.Text = "???";
            // 
            // lblAccountIDS
            // 
            this.lblAccountIDS.AutoSize = true;
            this.lblAccountIDS.Font = new System.Drawing.Font("Tahoma", 18F);
            this.lblAccountIDS.Location = new System.Drawing.Point(280, 269);
            this.lblAccountIDS.Name = "lblAccountIDS";
            this.lblAccountIDS.Size = new System.Drawing.Size(57, 36);
            this.lblAccountIDS.TabIndex = 17;
            this.lblAccountIDS.Text = "???";
            // 
            // lblBlanceD
            // 
            this.lblBlanceD.AutoSize = true;
            this.lblBlanceD.Font = new System.Drawing.Font("Tahoma", 18F);
            this.lblBlanceD.Location = new System.Drawing.Point(280, 611);
            this.lblBlanceD.Name = "lblBlanceD";
            this.lblBlanceD.Size = new System.Drawing.Size(57, 36);
            this.lblBlanceD.TabIndex = 22;
            this.lblBlanceD.Text = "???";
            // 
            // lblAccountIDD
            // 
            this.lblAccountIDD.AutoSize = true;
            this.lblAccountIDD.Font = new System.Drawing.Font("Tahoma", 18F);
            this.lblAccountIDD.Location = new System.Drawing.Point(280, 528);
            this.lblAccountIDD.Name = "lblAccountIDD";
            this.lblAccountIDD.Size = new System.Drawing.Size(57, 36);
            this.lblAccountIDD.TabIndex = 21;
            this.lblAccountIDD.Text = "???";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label7.Location = new System.Drawing.Point(76, 611);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 36);
            this.label7.TabIndex = 20;
            this.label7.Text = "Blance";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label8.Location = new System.Drawing.Point(69, 528);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(152, 36);
            this.label8.TabIndex = 19;
            this.label8.Text = "AccountID";
            // 
            // btnTransfer
            // 
            this.btnTransfer.Font = new System.Drawing.Font("Tahoma", 22F);
            this.btnTransfer.Location = new System.Drawing.Point(594, 711);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(167, 93);
            this.btnTransfer.TabIndex = 25;
            this.btnTransfer.Text = "Transfer";
            this.btnTransfer.UseVisualStyleBackColor = true;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 28F);
            this.txtAmount.Location = new System.Drawing.Point(397, 719);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(136, 64);
            this.txtAmount.TabIndex = 24;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 35F);
            this.label5.Location = new System.Drawing.Point(101, 711);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(233, 71);
            this.label5.TabIndex = 23;
            this.label5.Text = "Amount";
            // 
            // frmTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 834);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblBlanceD);
            this.Controls.Add(this.lblAccountIDD);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblBalanceS);
            this.Controls.Add(this.lblAccountIDS);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnSerchD);
            this.Controls.Add(this.txtAccountDist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.btnSerchS);
            this.Controls.Add(this.txtAccountSource);
            this.Controls.Add(this.label1);
            this.Name = "frmTransfer";
            this.Text = "frmTransfer";
            this.Load += new System.EventHandler(this.frmTransfer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnSerchS;
        private System.Windows.Forms.TextBox txtAccountSource;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSerchD;
        private System.Windows.Forms.TextBox txtAccountDist;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblBalanceS;
        private System.Windows.Forms.Label lblAccountIDS;
        private System.Windows.Forms.Label lblBlanceD;
        private System.Windows.Forms.Label lblAccountIDD;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label5;
    }
}