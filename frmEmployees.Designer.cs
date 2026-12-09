namespace Canteen_PosIventory_system
{
    partial class frmEmployees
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployees));
            this.pnl_employees = new System.Windows.Forms.Panel();
            this.lbl_totalEmployees = new System.Windows.Forms.Label();
            this.lbl_prompt = new System.Windows.Forms.Label();
            this.grp_empdetails = new System.Windows.Forms.GroupBox();
            this.lbl_empStatus = new System.Windows.Forms.Label();
            this.lbl_hireDate = new System.Windows.Forms.Label();
            this.lbl_empPosition = new System.Windows.Forms.Label();
            this.lbl_empDept = new System.Windows.Forms.Label();
            this.lbl_empName = new System.Windows.Forms.Label();
            this.pic_employee = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.cmb_dept = new System.Windows.Forms.ComboBox();
            this.lbl_dept = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.lbl_search = new System.Windows.Forms.Label();
            this.pnl_employees.SuspendLayout();
            this.grp_empdetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_employee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_employees
            // 
            this.pnl_employees.Controls.Add(this.lbl_totalEmployees);
            this.pnl_employees.Controls.Add(this.lbl_prompt);
            this.pnl_employees.Controls.Add(this.grp_empdetails);
            this.pnl_employees.Controls.Add(this.dataGridView1);
            this.pnl_employees.Controls.Add(this.btn_delete);
            this.pnl_employees.Controls.Add(this.btn_edit);
            this.pnl_employees.Controls.Add(this.btn_add);
            this.pnl_employees.Controls.Add(this.cmb_dept);
            this.pnl_employees.Controls.Add(this.lbl_dept);
            this.pnl_employees.Controls.Add(this.txt_search);
            this.pnl_employees.Controls.Add(this.lbl_search);
            this.pnl_employees.Location = new System.Drawing.Point(25, 15);
            this.pnl_employees.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_employees.Name = "pnl_employees";
            this.pnl_employees.Size = new System.Drawing.Size(990, 582);
            this.pnl_employees.TabIndex = 9;
            // 
            // lbl_totalEmployees
            // 
            this.lbl_totalEmployees.AutoSize = true;
            this.lbl_totalEmployees.Location = new System.Drawing.Point(29, 470);
            this.lbl_totalEmployees.Name = "lbl_totalEmployees";
            this.lbl_totalEmployees.Size = new System.Drawing.Size(130, 20);
            this.lbl_totalEmployees.TabIndex = 19;
            this.lbl_totalEmployees.Text = "Total Employees:";
            // 
            // lbl_prompt
            // 
            this.lbl_prompt.BackColor = System.Drawing.Color.Brown;
            this.lbl_prompt.ForeColor = System.Drawing.Color.Transparent;
            this.lbl_prompt.Location = new System.Drawing.Point(29, 504);
            this.lbl_prompt.Name = "lbl_prompt";
            this.lbl_prompt.Size = new System.Drawing.Size(935, 29);
            this.lbl_prompt.TabIndex = 18;
            this.lbl_prompt.Text = "SELECTED: Darren Watkins";
            this.lbl_prompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grp_empdetails
            // 
            this.grp_empdetails.Controls.Add(this.lbl_empStatus);
            this.grp_empdetails.Controls.Add(this.lbl_hireDate);
            this.grp_empdetails.Controls.Add(this.lbl_empPosition);
            this.grp_empdetails.Controls.Add(this.lbl_empDept);
            this.grp_empdetails.Controls.Add(this.lbl_empName);
            this.grp_empdetails.Controls.Add(this.pic_employee);
            this.grp_empdetails.Location = new System.Drawing.Point(600, 62);
            this.grp_empdetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_empdetails.Name = "grp_empdetails";
            this.grp_empdetails.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp_empdetails.Size = new System.Drawing.Size(364, 392);
            this.grp_empdetails.TabIndex = 17;
            this.grp_empdetails.TabStop = false;
            this.grp_empdetails.Text = "Employee Details";
            // 
            // lbl_empStatus
            // 
            this.lbl_empStatus.AutoSize = true;
            this.lbl_empStatus.Location = new System.Drawing.Point(19, 360);
            this.lbl_empStatus.Name = "lbl_empStatus";
            this.lbl_empStatus.Size = new System.Drawing.Size(60, 20);
            this.lbl_empStatus.TabIndex = 5;
            this.lbl_empStatus.Text = "Status:";
            // 
            // lbl_hireDate
            // 
            this.lbl_hireDate.AutoSize = true;
            this.lbl_hireDate.Location = new System.Drawing.Point(19, 326);
            this.lbl_hireDate.Name = "lbl_hireDate";
            this.lbl_hireDate.Size = new System.Drawing.Size(81, 20);
            this.lbl_hireDate.TabIndex = 4;
            this.lbl_hireDate.Text = "Hire Date:";
            // 
            // lbl_empPosition
            // 
            this.lbl_empPosition.AutoSize = true;
            this.lbl_empPosition.Location = new System.Drawing.Point(19, 291);
            this.lbl_empPosition.Name = "lbl_empPosition";
            this.lbl_empPosition.Size = new System.Drawing.Size(69, 20);
            this.lbl_empPosition.TabIndex = 3;
            this.lbl_empPosition.Text = "Position:";
            // 
            // lbl_empDept
            // 
            this.lbl_empDept.AutoSize = true;
            this.lbl_empDept.Location = new System.Drawing.Point(19, 255);
            this.lbl_empDept.Name = "lbl_empDept";
            this.lbl_empDept.Size = new System.Drawing.Size(48, 20);
            this.lbl_empDept.TabIndex = 2;
            this.lbl_empDept.Text = "Dept:";
            // 
            // lbl_empName
            // 
            this.lbl_empName.AutoSize = true;
            this.lbl_empName.Location = new System.Drawing.Point(19, 220);
            this.lbl_empName.Name = "lbl_empName";
            this.lbl_empName.Size = new System.Drawing.Size(55, 20);
            this.lbl_empName.TabIndex = 1;
            this.lbl_empName.Text = "Name:";
            // 
            // pic_employee
            // 
            this.pic_employee.Image = ((System.Drawing.Image)(resources.GetObject("pic_employee.Image")));
            this.pic_employee.Location = new System.Drawing.Point(115, 26);
            this.pic_employee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pic_employee.Name = "pic_employee";
            this.pic_employee.Size = new System.Drawing.Size(140, 165);
            this.pic_employee.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_employee.TabIndex = 0;
            this.pic_employee.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(29, 62);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(548, 392);
            this.dataGridView1.TabIndex = 16;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(802, 29);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(136, 29);
            this.btn_delete.TabIndex = 15;
            this.btn_delete.Text = "Delete";
            this.btn_delete.UseVisualStyleBackColor = true;
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(659, 26);
            this.btn_edit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(136, 29);
            this.btn_edit.TabIndex = 14;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = true;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(516, 26);
            this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(136, 29);
            this.btn_add.TabIndex = 13;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // cmb_dept
            // 
            this.cmb_dept.FormattingEnabled = true;
            this.cmb_dept.Location = new System.Drawing.Point(325, 25);
            this.cmb_dept.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmb_dept.Name = "cmb_dept";
            this.cmb_dept.Size = new System.Drawing.Size(112, 28);
            this.cmb_dept.TabIndex = 12;
            this.cmb_dept.Text = "All";
            // 
            // lbl_dept
            // 
            this.lbl_dept.AutoSize = true;
            this.lbl_dept.Location = new System.Drawing.Point(228, 29);
            this.lbl_dept.Name = "lbl_dept";
            this.lbl_dept.Size = new System.Drawing.Size(98, 20);
            this.lbl_dept.TabIndex = 11;
            this.lbl_dept.Text = "Department:";
            // 
            // txt_search
            // 
            this.txt_search.Location = new System.Drawing.Point(92, 25);
            this.txt_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(112, 26);
            this.txt_search.TabIndex = 10;
            // 
            // lbl_search
            // 
            this.lbl_search.AutoSize = true;
            this.lbl_search.Location = new System.Drawing.Point(26, 29);
            this.lbl_search.Name = "lbl_search";
            this.lbl_search.Size = new System.Drawing.Size(64, 20);
            this.lbl_search.TabIndex = 9;
            this.lbl_search.Text = "Search:";
            // 
            // frmEmployees
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 612);
            this.Controls.Add(this.pnl_employees);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmEmployees";
            this.Text = "frmEmployees";
            this.Load += new System.EventHandler(this.frmEmployees_Load);
            this.pnl_employees.ResumeLayout(false);
            this.pnl_employees.PerformLayout();
            this.grp_empdetails.ResumeLayout(false);
            this.grp_empdetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_employee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_employees;
        private System.Windows.Forms.GroupBox grp_empdetails;
        private System.Windows.Forms.Label lbl_empStatus;
        private System.Windows.Forms.Label lbl_hireDate;
        private System.Windows.Forms.Label lbl_empPosition;
        private System.Windows.Forms.Label lbl_empDept;
        private System.Windows.Forms.Label lbl_empName;
        private System.Windows.Forms.PictureBox pic_employee;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.ComboBox cmb_dept;
        private System.Windows.Forms.Label lbl_dept;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Label lbl_search;
        private System.Windows.Forms.Label lbl_prompt;
        private System.Windows.Forms.Label lbl_totalEmployees;
    }
}