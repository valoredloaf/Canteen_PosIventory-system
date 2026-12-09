namespace Canteen_PosIventory_system
{
    partial class frmStockOut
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
            this.cbProduct = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSaveItem = new System.Windows.Forms.Button();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.tbCurrent = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.lbl_createaccount = new System.Windows.Forms.Label();
            this.nuQuantity = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cbReason = new System.Windows.Forms.ComboBox();
            this.grp_createaccount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // grp_createaccount
            // 
            this.grp_createaccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.grp_createaccount.Controls.Add(this.cbReason);
            this.grp_createaccount.Controls.Add(this.label2);
            this.grp_createaccount.Controls.Add(this.nuQuantity);
            this.grp_createaccount.Controls.Add(this.cbProduct);
            this.grp_createaccount.Controls.Add(this.label1);
            this.grp_createaccount.Controls.Add(this.btnSaveItem);
            this.grp_createaccount.Controls.Add(this.lbl_fname);
            this.grp_createaccount.Controls.Add(this.tbCurrent);
            this.grp_createaccount.Controls.Add(this.lbl_password);
            this.grp_createaccount.Controls.Add(this.lbl_createaccount);
            this.grp_createaccount.Location = new System.Drawing.Point(12, 13);
            this.grp_createaccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Name = "grp_createaccount";
            this.grp_createaccount.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Size = new System.Drawing.Size(476, 409);
            this.grp_createaccount.TabIndex = 13;
            this.grp_createaccount.TabStop = false;
            // 
            // cbProduct
            // 
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(147, 132);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(249, 28);
            this.cbProduct.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Product:";
            // 
            // btnSaveItem
            // 
            this.btnSaveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSaveItem.Location = new System.Drawing.Point(180, 340);
            this.btnSaveItem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSaveItem.Name = "btnSaveItem";
            this.btnSaveItem.Size = new System.Drawing.Size(117, 46);
            this.btnSaveItem.TabIndex = 14;
            this.btnSaveItem.Text = "Save";
            this.btnSaveItem.UseVisualStyleBackColor = false;
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Location = new System.Drawing.Point(28, 180);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(111, 20);
            this.lbl_fname.TabIndex = 1;
            this.lbl_fname.Text = "Current Stock:";
            // 
            // tbCurrent
            // 
            this.tbCurrent.Location = new System.Drawing.Point(147, 174);
            this.tbCurrent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbCurrent.Name = "tbCurrent";
            this.tbCurrent.ReadOnly = true;
            this.tbCurrent.Size = new System.Drawing.Size(108, 26);
            this.tbCurrent.TabIndex = 12;
            // 
            // lbl_password
            // 
            this.lbl_password.AutoSize = true;
            this.lbl_password.Location = new System.Drawing.Point(29, 220);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(72, 20);
            this.lbl_password.TabIndex = 8;
            this.lbl_password.Text = "Quantity:";
            // 
            // lbl_createaccount
            // 
            this.lbl_createaccount.BackColor = System.Drawing.Color.Maroon;
            this.lbl_createaccount.ForeColor = System.Drawing.Color.White;
            this.lbl_createaccount.Location = new System.Drawing.Point(0, 40);
            this.lbl_createaccount.Name = "lbl_createaccount";
            this.lbl_createaccount.Size = new System.Drawing.Size(476, 32);
            this.lbl_createaccount.TabIndex = 0;
            this.lbl_createaccount.Text = "Stock Out";
            this.lbl_createaccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nuQuantity
            // 
            this.nuQuantity.Location = new System.Drawing.Point(147, 218);
            this.nuQuantity.Name = "nuQuantity";
            this.nuQuantity.Size = new System.Drawing.Size(108, 26);
            this.nuQuantity.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 267);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 24;
            this.label2.Text = "Reason:";
            // 
            // cbReason
            // 
            this.cbReason.FormattingEnabled = true;
            this.cbReason.Location = new System.Drawing.Point(147, 264);
            this.cbReason.Name = "cbReason";
            this.cbReason.Size = new System.Drawing.Size(203, 28);
            this.cbReason.TabIndex = 25;
            // 
            // frmStockOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 450);
            this.Controls.Add(this.grp_createaccount);
            this.Name = "frmStockOut";
            this.Text = "Stock Out";
            this.grp_createaccount.ResumeLayout(false);
            this.grp_createaccount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_createaccount;
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSaveItem;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.TextBox tbCurrent;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.Label lbl_createaccount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nuQuantity;
        private System.Windows.Forms.ComboBox cbReason;
    }
}