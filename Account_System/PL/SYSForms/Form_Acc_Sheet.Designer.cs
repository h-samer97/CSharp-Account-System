namespace Account_System.PL.SYSForms
{
    partial class Form_Acc_Sheet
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Acc_Sheet));
            this.dtp_start = new System.Windows.Forms.DateTimePicker();
            this.dtp_end = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_acc_name = new System.Windows.Forms.TextBox();
            this.txt_acc_no = new System.Windows.Forms.TextBox();
            this.txt_exch = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.grp_acc_check = new System.Windows.Forms.GroupBox();
            this.dgv_acc_check = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_credit = new System.Windows.Forms.TextBox();
            this.txt_debit = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_total = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.grp_btns = new System.Windows.Forms.GroupBox();
            this.btn_exit = new System.Windows.Forms.Button();
            this.btn_view = new System.Windows.Forms.Button();
            this.cb_curr = new System.Windows.Forms.ComboBox();
            this.grp_acc_check.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_acc_check)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.grp_btns.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtp_start
            // 
            this.dtp_start.Location = new System.Drawing.Point(48, 24);
            this.dtp_start.Name = "dtp_start";
            this.dtp_start.Size = new System.Drawing.Size(113, 20);
            this.dtp_start.TabIndex = 0;
            // 
            // dtp_end
            // 
            this.dtp_end.Location = new System.Drawing.Point(48, 63);
            this.dtp_end.Name = "dtp_end";
            this.dtp_end.Size = new System.Drawing.Size(113, 20);
            this.dtp_end.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "To";
            // 
            // txt_acc_name
            // 
            this.txt_acc_name.Location = new System.Drawing.Point(416, 66);
            this.txt_acc_name.Name = "txt_acc_name";
            this.txt_acc_name.Size = new System.Drawing.Size(100, 20);
            this.txt_acc_name.TabIndex = 5;
            // 
            // txt_acc_no
            // 
            this.txt_acc_no.Location = new System.Drawing.Point(416, 24);
            this.txt_acc_no.Name = "txt_acc_no";
            this.txt_acc_no.Size = new System.Drawing.Size(100, 20);
            this.txt_acc_no.TabIndex = 6;
            // 
            // txt_exch
            // 
            this.txt_exch.Enabled = false;
            this.txt_exch.Location = new System.Drawing.Point(228, 66);
            this.txt_exch.Name = "txt_exch";
            this.txt_exch.Size = new System.Drawing.Size(100, 20);
            this.txt_exch.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(170, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Exch";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(170, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Currnceis";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(343, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Account No.";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(334, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Account Name";
            // 
            // grp_acc_check
            // 
            this.grp_acc_check.Controls.Add(this.dgv_acc_check);
            this.grp_acc_check.Controls.Add(this.groupBox2);
            this.grp_acc_check.Controls.Add(this.label9);
            this.grp_acc_check.Location = new System.Drawing.Point(12, 124);
            this.grp_acc_check.Name = "grp_acc_check";
            this.grp_acc_check.Size = new System.Drawing.Size(504, 216);
            this.grp_acc_check.TabIndex = 12;
            this.grp_acc_check.TabStop = false;
            this.grp_acc_check.Text = "Check Account";
            // 
            // dgv_acc_check
            // 
            this.dgv_acc_check.AllowUserToAddRows = false;
            this.dgv_acc_check.AllowUserToDeleteRows = false;
            this.dgv_acc_check.AllowUserToOrderColumns = true;
            this.dgv_acc_check.AllowUserToResizeColumns = false;
            this.dgv_acc_check.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgv_acc_check.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_acc_check.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_acc_check.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_acc_check.Location = new System.Drawing.Point(3, 16);
            this.dgv_acc_check.Name = "dgv_acc_check";
            this.dgv_acc_check.RowHeadersVisible = false;
            this.dgv_acc_check.Size = new System.Drawing.Size(498, 197);
            this.dgv_acc_check.TabIndex = 14;
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(3, 222);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(501, 73);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(270, 173);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 13);
            this.label9.TabIndex = 2;
            this.label9.Text = "label9";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txt_credit);
            this.groupBox1.Controls.Add(this.txt_debit);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_total);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(15, 347);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(498, 66);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(339, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(31, 13);
            this.label10.TabIndex = 6;
            this.label10.Text = "Total";
            // 
            // txt_credit
            // 
            this.txt_credit.Enabled = false;
            this.txt_credit.Location = new System.Drawing.Point(213, 27);
            this.txt_credit.Name = "txt_credit";
            this.txt_credit.Size = new System.Drawing.Size(100, 20);
            this.txt_credit.TabIndex = 5;
            // 
            // txt_debit
            // 
            this.txt_debit.Enabled = false;
            this.txt_debit.Location = new System.Drawing.Point(61, 27);
            this.txt_debit.Name = "txt_debit";
            this.txt_debit.Size = new System.Drawing.Size(100, 20);
            this.txt_debit.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(172, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 13);
            this.label8.TabIndex = 1;
            this.label8.Text = "Credit";
            // 
            // txt_total
            // 
            this.txt_total.Enabled = false;
            this.txt_total.Location = new System.Drawing.Point(376, 27);
            this.txt_total.Name = "txt_total";
            this.txt_total.Size = new System.Drawing.Size(100, 20);
            this.txt_total.TabIndex = 3;
            this.txt_total.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Debit";
            // 
            // grp_btns
            // 
            this.grp_btns.Controls.Add(this.btn_exit);
            this.grp_btns.Controls.Add(this.btn_view);
            this.grp_btns.Location = new System.Drawing.Point(12, 419);
            this.grp_btns.Name = "grp_btns";
            this.grp_btns.Size = new System.Drawing.Size(498, 57);
            this.grp_btns.TabIndex = 14;
            this.grp_btns.TabStop = false;
            // 
            // btn_exit
            // 
            this.btn_exit.Location = new System.Drawing.Point(379, 19);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_exit.TabIndex = 1;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // btn_view
            // 
            this.btn_view.Location = new System.Drawing.Point(288, 19);
            this.btn_view.Name = "btn_view";
            this.btn_view.Size = new System.Drawing.Size(75, 23);
            this.btn_view.TabIndex = 0;
            this.btn_view.Text = "View";
            this.btn_view.UseVisualStyleBackColor = true;
            this.btn_view.Click += new System.EventHandler(this.btn_view_Click);
            // 
            // cb_curr
            // 
            this.cb_curr.FormattingEnabled = true;
            this.cb_curr.Location = new System.Drawing.Point(228, 23);
            this.cb_curr.Name = "cb_curr";
            this.cb_curr.Size = new System.Drawing.Size(100, 21);
            this.cb_curr.TabIndex = 15;
            // 
            // Form_Acc_Sheet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 488);
            this.Controls.Add(this.cb_curr);
            this.Controls.Add(this.grp_btns);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grp_acc_check);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_exch);
            this.Controls.Add(this.txt_acc_no);
            this.Controls.Add(this.txt_acc_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtp_end);
            this.Controls.Add(this.dtp_start);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Acc_Sheet";
            this.Text = "Check Account";
            this.Load += new System.EventHandler(this.Form_Acc_Sheet_Load);
            this.grp_acc_check.ResumeLayout(false);
            this.grp_acc_check.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_acc_check)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grp_btns.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.DateTimePicker dtp_start;
        public System.Windows.Forms.DateTimePicker dtp_end;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txt_acc_name;
        public System.Windows.Forms.TextBox txt_acc_no;
        public System.Windows.Forms.TextBox txt_exch;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.GroupBox grp_acc_check;
        public System.Windows.Forms.DataGridView dgv_acc_check;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox txt_total;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.TextBox txt_credit;
        public System.Windows.Forms.TextBox txt_debit;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.GroupBox grp_btns;
        public System.Windows.Forms.Label label10;
        public System.Windows.Forms.Button btn_exit;
        public System.Windows.Forms.Button btn_view;
        public System.Windows.Forms.ComboBox cb_curr;
    }
}