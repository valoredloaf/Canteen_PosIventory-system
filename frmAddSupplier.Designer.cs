namespace Canteen_PosIventory_system
{
    partial class frmAddSupplier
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
            this.grp_createaccount = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.tbFname = new System.Windows.Forms.TextBox();
            this.tbAddress = new System.Windows.Forms.TextBox();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.lbl_confirmpass = new System.Windows.Forms.Label();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.lbl_createaccount = new System.Windows.Forms.Label();
            this.lbl_lname = new System.Windows.Forms.Label();
            this.tbLname = new System.Windows.Forms.TextBox();
            this.grp_createaccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_createaccount
            // 
            this.grp_createaccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.grp_createaccount.Controls.Add(this.lbl_lname);
            this.grp_createaccount.Controls.Add(this.btnSave);
            this.grp_createaccount.Controls.Add(this.tbFname);
            this.grp_createaccount.Controls.Add(this.tbAddress);
            this.grp_createaccount.Controls.Add(this.lbl_fname);
            this.grp_createaccount.Controls.Add(this.tbLname);
            this.grp_createaccount.Controls.Add(this.lbl_confirmpass);
            this.grp_createaccount.Controls.Add(this.tbEmail);
            this.grp_createaccount.Controls.Add(this.lbl_password);
            this.grp_createaccount.Controls.Add(this.lbl_createaccount);
            this.grp_createaccount.Location = new System.Drawing.Point(25, 13);
            this.grp_createaccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Name = "grp_createaccount";
            this.grp_createaccount.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Size = new System.Drawing.Size(548, 424);
            this.grp_createaccount.TabIndex = 11;
            this.grp_createaccount.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSave.Location = new System.Drawing.Point(218, 377);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 46);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // tbFname
            // 
            this.tbFname.Location = new System.Drawing.Point(206, 119);
            this.tbFname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbFname.Name = "tbFname";
            this.tbFname.Size = new System.Drawing.Size(249, 26);
            this.tbFname.TabIndex = 4;
            // 
            // tbAddress
            // 
            this.tbAddress.Location = new System.Drawing.Point(203, 267);
            this.tbAddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbAddress.Multiline = true;
            this.tbAddress.Name = "tbAddress";
            this.tbAddress.Size = new System.Drawing.Size(249, 92);
            this.tbAddress.TabIndex = 13;
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Location = new System.Drawing.Point(47, 122);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(86, 20);
            this.lbl_fname.TabIndex = 1;
            this.lbl_fname.Text = "First Name";
            // 
            // lbl_confirmpass
            // 
            this.lbl_confirmpass.AutoSize = true;
            this.lbl_confirmpass.Location = new System.Drawing.Point(47, 267);
            this.lbl_confirmpass.Name = "lbl_confirmpass";
            this.lbl_confirmpass.Size = new System.Drawing.Size(68, 20);
            this.lbl_confirmpass.TabIndex = 9;
            this.lbl_confirmpass.Text = "Address";
            // 
            // tbEmail
            // 
            this.tbEmail.Location = new System.Drawing.Point(205, 210);
            this.tbEmail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(249, 26);
            this.tbEmail.TabIndex = 12;
            // 
            // lbl_password
            // 
            this.lbl_password.AutoSize = true;
            this.lbl_password.Location = new System.Drawing.Point(48, 216);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(48, 20);
            this.lbl_password.TabIndex = 8;
            this.lbl_password.Text = "Email";
            // 
            // lbl_createaccount
            // 
            this.lbl_createaccount.BackColor = System.Drawing.Color.Maroon;
            this.lbl_createaccount.ForeColor = System.Drawing.Color.White;
            this.lbl_createaccount.Location = new System.Drawing.Point(0, 40);
            this.lbl_createaccount.Name = "lbl_createaccount";
            this.lbl_createaccount.Size = new System.Drawing.Size(562, 32);
            this.lbl_createaccount.TabIndex = 0;
            this.lbl_createaccount.Text = "Add Supplier";
            this.lbl_createaccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_lname
            // 
            this.lbl_lname.AutoSize = true;
            this.lbl_lname.Location = new System.Drawing.Point(48, 167);
            this.lbl_lname.Name = "lbl_lname";
            this.lbl_lname.Size = new System.Drawing.Size(86, 20);
            this.lbl_lname.TabIndex = 3;
            this.lbl_lname.Text = "Last Name";
            // 
            // tbLname
            // 
            this.tbLname.Location = new System.Drawing.Point(206, 167);
            this.tbLname.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbLname.Name = "tbLname";
            this.tbLname.Size = new System.Drawing.Size(249, 26);
            this.tbLname.TabIndex = 5;
            // 
            // frmAddSupplier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 450);
            this.Controls.Add(this.grp_createaccount);
            this.Name = "frmAddSupplier";
            this.Text = "frmSupplier";
            this.grp_createaccount.ResumeLayout(false);
            this.grp_createaccount.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_createaccount;
        private System.Windows.Forms.Label lbl_lname;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox tbFname;
        private System.Windows.Forms.TextBox tbAddress;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.TextBox tbLname;
        private System.Windows.Forms.Label lbl_confirmpass;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.Label lbl_createaccount;
    }
}