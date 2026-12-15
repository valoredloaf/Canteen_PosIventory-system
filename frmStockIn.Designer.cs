namespace Canteen_PosIventory_system
{
    partial class frmStockIn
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSaveItem = new System.Windows.Forms.Button();
            this.lbl_createaccount = new System.Windows.Forms.Label();
            this.nuQuant = new System.Windows.Forms.NumericUpDown();
            this.grp_createaccount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQuant)).BeginInit();
            this.SuspendLayout();
            // 
            // grp_createaccount
            // 
            this.grp_createaccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.grp_createaccount.Controls.Add(this.nuQuant);
            this.grp_createaccount.Controls.Add(this.cbProduct);
            this.grp_createaccount.Controls.Add(this.label2);
            this.grp_createaccount.Controls.Add(this.label1);
            this.grp_createaccount.Controls.Add(this.btnSaveItem);
            this.grp_createaccount.Controls.Add(this.lbl_createaccount);
            this.grp_createaccount.Location = new System.Drawing.Point(-1, 1);
            this.grp_createaccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Name = "grp_createaccount";
            this.grp_createaccount.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_createaccount.Size = new System.Drawing.Size(476, 409);
            this.grp_createaccount.TabIndex = 12;
            this.grp_createaccount.TabStop = false;
            this.grp_createaccount.Enter += new System.EventHandler(this.grp_createaccount_Enter);
            // 
            // cbProduct
            // 
            this.cbProduct.FormattingEnabled = true;
            this.cbProduct.Location = new System.Drawing.Point(147, 132);
            this.cbProduct.Name = "cbProduct";
            this.cbProduct.Size = new System.Drawing.Size(249, 28);
            this.cbProduct.TabIndex = 22;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 194);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "Quantity: ";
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
            // lbl_createaccount
            // 
            this.lbl_createaccount.BackColor = System.Drawing.Color.Maroon;
            this.lbl_createaccount.ForeColor = System.Drawing.Color.White;
            this.lbl_createaccount.Location = new System.Drawing.Point(0, 40);
            this.lbl_createaccount.Name = "lbl_createaccount";
            this.lbl_createaccount.Size = new System.Drawing.Size(476, 32);
            this.lbl_createaccount.TabIndex = 0;
            this.lbl_createaccount.Text = "Stock In";
            this.lbl_createaccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_createaccount.Click += new System.EventHandler(this.lbl_createaccount_Click);
            // 
            // nuQuant
            // 
            this.nuQuant.Location = new System.Drawing.Point(147, 192);
            this.nuQuant.Name = "nuQuant";
            this.nuQuant.Size = new System.Drawing.Size(120, 26);
            this.nuQuant.TabIndex = 23;
            // 
            // frmStockIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(475, 395);
            this.Controls.Add(this.grp_createaccount);
            this.Name = "frmStockIn";
            this.Text = "Stock In";
            this.grp_createaccount.ResumeLayout(false);
            this.grp_createaccount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuQuant)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_createaccount;
        private System.Windows.Forms.Button btnSaveItem;
        private System.Windows.Forms.Label lbl_createaccount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbProduct;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nuQuant;
    }
}