namespace Canteen_PosIventory_system
{
    partial class frmAddProduct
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
            this.addP = new System.Windows.Forms.GroupBox();
            this.tbCPrice = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbUPrice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbPCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.lbl_lname = new System.Windows.Forms.Label();
            this.btnSaveItem = new System.Windows.Forms.Button();
            this.tbItemName = new System.Windows.Forms.TextBox();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.lbl_createaccount = new System.Windows.Forms.Label();
            this.tbThreshold = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.addP.SuspendLayout();
            this.SuspendLayout();
            // 
            // addP
            // 
            this.addP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.addP.Controls.Add(this.tbThreshold);
            this.addP.Controls.Add(this.label4);
            this.addP.Controls.Add(this.tbCPrice);
            this.addP.Controls.Add(this.label3);
            this.addP.Controls.Add(this.tbUPrice);
            this.addP.Controls.Add(this.label2);
            this.addP.Controls.Add(this.tbPCode);
            this.addP.Controls.Add(this.label1);
            this.addP.Controls.Add(this.cbCategory);
            this.addP.Controls.Add(this.lbl_lname);
            this.addP.Controls.Add(this.btnSaveItem);
            this.addP.Controls.Add(this.tbItemName);
            this.addP.Controls.Add(this.lbl_fname);
            this.addP.Controls.Add(this.lbl_createaccount);
            this.addP.Location = new System.Drawing.Point(8, -1);
            this.addP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.addP.Name = "addP";
            this.addP.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.addP.Size = new System.Drawing.Size(473, 469);
            this.addP.TabIndex = 13;
            this.addP.TabStop = false;
            this.addP.Enter += new System.EventHandler(this.grp_createaccount_Enter);
            // 
            // tbCPrice
            // 
            this.tbCPrice.Location = new System.Drawing.Point(316, 323);
            this.tbCPrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbCPrice.Name = "tbCPrice";
            this.tbCPrice.Size = new System.Drawing.Size(101, 26);
            this.tbCPrice.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(229, 326);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 20);
            this.label3.TabIndex = 20;
            this.label3.Text = "Cost Price:";
            // 
            // tbUPrice
            // 
            this.tbUPrice.Location = new System.Drawing.Point(111, 323);
            this.tbUPrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbUPrice.Name = "tbUPrice";
            this.tbUPrice.Size = new System.Drawing.Size(93, 26);
            this.tbUPrice.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 326);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "Unit Price:";
            // 
            // tbPCode
            // 
            this.tbPCode.Location = new System.Drawing.Point(147, 132);
            this.tbPCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbPCode.Name = "tbPCode";
            this.tbPCode.Size = new System.Drawing.Size(249, 26);
            this.tbPCode.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Product Code:";
            // 
            // cbCategory
            // 
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(147, 225);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(228, 28);
            this.cbCategory.TabIndex = 15;
            // 
            // lbl_lname
            // 
            this.lbl_lname.AutoSize = true;
            this.lbl_lname.Location = new System.Drawing.Point(29, 225);
            this.lbl_lname.Name = "lbl_lname";
            this.lbl_lname.Size = new System.Drawing.Size(77, 20);
            this.lbl_lname.TabIndex = 3;
            this.lbl_lname.Text = "Category:";
            // 
            // btnSaveItem
            // 
            this.btnSaveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSaveItem.Location = new System.Drawing.Point(176, 395);
            this.btnSaveItem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSaveItem.Name = "btnSaveItem";
            this.btnSaveItem.Size = new System.Drawing.Size(117, 46);
            this.btnSaveItem.TabIndex = 14;
            this.btnSaveItem.Text = "Save";
            this.btnSaveItem.UseVisualStyleBackColor = false;
            // 
            // tbItemName
            // 
            this.tbItemName.Location = new System.Drawing.Point(147, 177);
            this.tbItemName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbItemName.Name = "tbItemName";
            this.tbItemName.Size = new System.Drawing.Size(249, 26);
            this.tbItemName.TabIndex = 4;
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Location = new System.Drawing.Point(28, 180);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(114, 20);
            this.lbl_fname.TabIndex = 1;
            this.lbl_fname.Text = "Product Name:";
            // 
            // lbl_createaccount
            // 
            this.lbl_createaccount.BackColor = System.Drawing.Color.Maroon;
            this.lbl_createaccount.ForeColor = System.Drawing.Color.White;
            this.lbl_createaccount.Location = new System.Drawing.Point(0, 40);
            this.lbl_createaccount.Name = "lbl_createaccount";
            this.lbl_createaccount.Size = new System.Drawing.Size(476, 32);
            this.lbl_createaccount.TabIndex = 0;
            this.lbl_createaccount.Text = "Add New Product";
            this.lbl_createaccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_createaccount.Click += new System.EventHandler(this.lbl_createaccount_Click);
            // 
            // tbThreshold
            // 
            this.tbThreshold.Location = new System.Drawing.Point(205, 274);
            this.tbThreshold.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbThreshold.Name = "tbThreshold";
            this.tbThreshold.Size = new System.Drawing.Size(93, 26);
            this.tbThreshold.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Low Stock Threshold:";
            // 
            // frmAddProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 449);
            this.Controls.Add(this.addP);
            this.Name = "frmAddProduct";
            this.Text = "Add Product";
            this.addP.ResumeLayout(false);
            this.addP.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox addP;
        private System.Windows.Forms.TextBox tbCPrice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbUPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbPCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Label lbl_lname;
        private System.Windows.Forms.Button btnSaveItem;
        private System.Windows.Forms.TextBox tbItemName;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.Label lbl_createaccount;
        private System.Windows.Forms.TextBox tbThreshold;
        private System.Windows.Forms.Label label4;
    }
}