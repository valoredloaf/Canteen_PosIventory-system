namespace Canteen_PosIventory_system
{
    partial class FrmCreateAccount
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
            this.lbl_createaccount = new System.Windows.Forms.Label();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.lbl_mname = new System.Windows.Forms.Label();
            this.lbl_lname = new System.Windows.Forms.Label();
            this.txt_fname = new System.Windows.Forms.TextBox();
            this.txt_mname = new System.Windows.Forms.TextBox();
            this.txt_lname = new System.Windows.Forms.TextBox();
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_password = new System.Windows.Forms.Label();
            this.lbl_confirmpass = new System.Windows.Forms.Label();
            this.grp_createaccount = new System.Windows.Forms.GroupBox();
            this.btn_signin = new System.Windows.Forms.Button();
            this.txt_confirmpass = new System.Windows.Forms.TextBox();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.grp_createaccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_createaccount
            // 
            this.lbl_createaccount.BackColor = System.Drawing.Color.Maroon;
            this.lbl_createaccount.ForeColor = System.Drawing.Color.White;
            this.lbl_createaccount.Location = new System.Drawing.Point(0, 32);
            this.lbl_createaccount.Name = "lbl_createaccount";
            this.lbl_createaccount.Size = new System.Drawing.Size(500, 26);
            this.lbl_createaccount.TabIndex = 0;
            this.lbl_createaccount.Text = "CREATE ACCOUNT";
            this.lbl_createaccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Location = new System.Drawing.Point(52, 98);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(72, 16);
            this.lbl_fname.TabIndex = 1;
            this.lbl_fname.Text = "First Name";
            this.lbl_fname.Click += new System.EventHandler(this.lbl_fname_Click);
            // 
            // lbl_mname
            // 
            this.lbl_mname.AutoSize = true;
            this.lbl_mname.Location = new System.Drawing.Point(52, 146);
            this.lbl_mname.Name = "lbl_mname";
            this.lbl_mname.Size = new System.Drawing.Size(88, 16);
            this.lbl_mname.TabIndex = 2;
            this.lbl_mname.Text = "Middle Name";
            this.lbl_mname.Click += new System.EventHandler(this.lbl_mname_Click);
            // 
            // lbl_lname
            // 
            this.lbl_lname.AutoSize = true;
            this.lbl_lname.Location = new System.Drawing.Point(52, 185);
            this.lbl_lname.Name = "lbl_lname";
            this.lbl_lname.Size = new System.Drawing.Size(72, 16);
            this.lbl_lname.TabIndex = 3;
            this.lbl_lname.Text = "Last Name";
            this.lbl_lname.Click += new System.EventHandler(this.lbl_lname_Click);
            // 
            // txt_fname
            // 
            this.txt_fname.Location = new System.Drawing.Point(221, 92);
            this.txt_fname.Name = "txt_fname";
            this.txt_fname.Size = new System.Drawing.Size(222, 22);
            this.txt_fname.TabIndex = 4;
            this.txt_fname.TextChanged += new System.EventHandler(this.txt_fname_TextChanged);
            // 
            // txt_mname
            // 
            this.txt_mname.Location = new System.Drawing.Point(221, 140);
            this.txt_mname.Name = "txt_mname";
            this.txt_mname.Size = new System.Drawing.Size(222, 22);
            this.txt_mname.TabIndex = 5;
            this.txt_mname.TextChanged += new System.EventHandler(this.txt_mname_TextChanged);
            // 
            // txt_lname
            // 
            this.txt_lname.Location = new System.Drawing.Point(221, 185);
            this.txt_lname.Name = "txt_lname";
            this.txt_lname.Size = new System.Drawing.Size(222, 22);
            this.txt_lname.TabIndex = 6;
            this.txt_lname.TextChanged += new System.EventHandler(this.txt_lname_TextChanged);
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Location = new System.Drawing.Point(52, 225);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(76, 16);
            this.lbl_username.TabIndex = 7;
            this.lbl_username.Text = "User Name";
            this.lbl_username.Click += new System.EventHandler(this.lbl_username_Click);
            // 
            // lbl_password
            // 
            this.lbl_password.AutoSize = true;
            this.lbl_password.Location = new System.Drawing.Point(52, 267);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(67, 16);
            this.lbl_password.TabIndex = 8;
            this.lbl_password.Text = "Password";
            this.lbl_password.Click += new System.EventHandler(this.lbl_password_Click);
            // 
            // lbl_confirmpass
            // 
            this.lbl_confirmpass.AutoSize = true;
            this.lbl_confirmpass.Location = new System.Drawing.Point(52, 307);
            this.lbl_confirmpass.Name = "lbl_confirmpass";
            this.lbl_confirmpass.Size = new System.Drawing.Size(115, 16);
            this.lbl_confirmpass.TabIndex = 9;
            this.lbl_confirmpass.Text = "Confirm Password";
            this.lbl_confirmpass.Click += new System.EventHandler(this.lbl_confirmpass_Click);
            // 
            // grp_createaccount
            // 
            this.grp_createaccount.Controls.Add(this.lbl_mname);
            this.grp_createaccount.Controls.Add(this.txt_lname);
            this.grp_createaccount.Controls.Add(this.lbl_lname);
            this.grp_createaccount.Controls.Add(this.btn_signin);
            this.grp_createaccount.Controls.Add(this.txt_fname);
            this.grp_createaccount.Controls.Add(this.txt_confirmpass);
            this.grp_createaccount.Controls.Add(this.lbl_fname);
            this.grp_createaccount.Controls.Add(this.txt_mname);
            this.grp_createaccount.Controls.Add(this.lbl_confirmpass);
            this.grp_createaccount.Controls.Add(this.txt_password);
            this.grp_createaccount.Controls.Add(this.lbl_password);
            this.grp_createaccount.Controls.Add(this.lbl_createaccount);
            this.grp_createaccount.Controls.Add(this.txt_username);
            this.grp_createaccount.Controls.Add(this.lbl_username);
            this.grp_createaccount.Location = new System.Drawing.Point(45, 37);
            this.grp_createaccount.Name = "grp_createaccount";
            this.grp_createaccount.Size = new System.Drawing.Size(500, 420);
            this.grp_createaccount.TabIndex = 10;
            this.grp_createaccount.TabStop = false;
            this.grp_createaccount.Text = "Sign-in Form";
            this.grp_createaccount.Enter += new System.EventHandler(this.grp_createaccount_Enter);
            // 
            // btn_signin
            // 
            this.btn_signin.Location = new System.Drawing.Point(221, 374);
            this.btn_signin.Name = "btn_signin";
            this.btn_signin.Size = new System.Drawing.Size(75, 37);
            this.btn_signin.TabIndex = 14;
            this.btn_signin.Text = "Sign-in";
            this.btn_signin.UseVisualStyleBackColor = true;
            this.btn_signin.Click += new System.EventHandler(this.btn_signin_Click);
            // 
            // txt_confirmpass
            // 
            this.txt_confirmpass.Location = new System.Drawing.Point(221, 301);
            this.txt_confirmpass.Name = "txt_confirmpass";
            this.txt_confirmpass.Size = new System.Drawing.Size(222, 22);
            this.txt_confirmpass.TabIndex = 13;
            this.txt_confirmpass.TextChanged += new System.EventHandler(this.txt_confirmpass_TextChanged);
            // 
            // txt_password
            // 
            this.txt_password.Location = new System.Drawing.Point(221, 264);
            this.txt_password.Name = "txt_password";
            this.txt_password.Size = new System.Drawing.Size(222, 22);
            this.txt_password.TabIndex = 12;
            this.txt_password.TextChanged += new System.EventHandler(this.txt_password_TextChanged);
            // 
            // txt_username
            // 
            this.txt_username.Location = new System.Drawing.Point(221, 225);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(222, 22);
            this.txt_username.TabIndex = 11;
            this.txt_username.TextChanged += new System.EventHandler(this.txt_username_TextChanged);
            // 
            // FrmCreateAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(601, 502);
            this.Controls.Add(this.grp_createaccount);
            this.Name = "FrmCreateAccount";
            this.Text = "CreateAccount";
            this.grp_createaccount.ResumeLayout(false);
            this.grp_createaccount.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_createaccount;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.Label lbl_mname;
        private System.Windows.Forms.Label lbl_lname;
        private System.Windows.Forms.TextBox txt_fname;
        private System.Windows.Forms.TextBox txt_mname;
        private System.Windows.Forms.TextBox txt_lname;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.Label lbl_confirmpass;
        private System.Windows.Forms.GroupBox grp_createaccount;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.TextBox txt_confirmpass;
        private System.Windows.Forms.Button btn_signin;
    }
}