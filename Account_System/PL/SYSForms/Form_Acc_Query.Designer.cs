namespace Account_System.PL.SYSForms
{
    partial class Form_Acc_Query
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Acc_Query));
            this.grp_type_restriction = new System.Windows.Forms.GroupBox();
            this.chk_exch = new System.Windows.Forms.CheckBox();
            this.chk_Receipt = new System.Windows.Forms.CheckBox();
            this.chk_daily = new System.Windows.Forms.CheckBox();
            this.grp_period = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();
            this.grp_curr = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_curr = new System.Windows.Forms.TextBox();
            this.cb_curr = new System.Windows.Forms.ComboBox();
            this.grp_acc = new System.Windows.Forms.GroupBox();
            this.btn_acc_number = new System.Windows.Forms.Button();
            this.txt_acc_name = new System.Windows.Forms.TextBox();
            this.txt_acc_number = new System.Windows.Forms.TextBox();
            this.grp_btn = new System.Windows.Forms.GroupBox();
            this.btn_view = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.grp_type_restriction.SuspendLayout();
            this.grp_period.SuspendLayout();
            this.grp_curr.SuspendLayout();
            this.grp_acc.SuspendLayout();
            this.grp_btn.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_type_restriction
            // 
            this.grp_type_restriction.Controls.Add(this.chk_exch);
            this.grp_type_restriction.Controls.Add(this.chk_Receipt);
            this.grp_type_restriction.Controls.Add(this.chk_daily);
            this.grp_type_restriction.Location = new System.Drawing.Point(12, 10);
            this.grp_type_restriction.Name = "grp_type_restriction";
            this.grp_type_restriction.Size = new System.Drawing.Size(468, 66);
            this.grp_type_restriction.TabIndex = 0;
            this.grp_type_restriction.TabStop = false;
            this.grp_type_restriction.Text = "Type Restriction";
            // 
            // chk_exch
            // 
            this.chk_exch.AutoSize = true;
            this.chk_exch.Location = new System.Drawing.Point(297, 30);
            this.chk_exch.Name = "chk_exch";
            this.chk_exch.Size = new System.Drawing.Size(102, 17);
            this.chk_exch.TabIndex = 2;
            this.chk_exch.Text = "Exchange Bond";
            this.chk_exch.UseVisualStyleBackColor = true;
            // 
            // chk_Receipt
            // 
            this.chk_Receipt.AutoSize = true;
            this.chk_Receipt.Location = new System.Drawing.Point(149, 30);
            this.chk_Receipt.Name = "chk_Receipt";
            this.chk_Receipt.Size = new System.Drawing.Size(91, 17);
            this.chk_Receipt.TabIndex = 1;
            this.chk_Receipt.Text = "Receipt Bond";
            this.chk_Receipt.UseVisualStyleBackColor = true;
            this.chk_Receipt.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // chk_daily
            // 
            this.chk_daily.AutoSize = true;
            this.chk_daily.Location = new System.Drawing.Point(34, 30);
            this.chk_daily.Name = "chk_daily";
            this.chk_daily.Size = new System.Drawing.Size(49, 17);
            this.chk_daily.TabIndex = 0;
            this.chk_daily.Text = "Daily";
            this.chk_daily.UseVisualStyleBackColor = true;
            // 
            // grp_period
            // 
            this.grp_period.Controls.Add(this.label2);
            this.grp_period.Controls.Add(this.label1);
            this.grp_period.Controls.Add(this.dtp_to);
            this.grp_period.Controls.Add(this.dtp_from);
            this.grp_period.Location = new System.Drawing.Point(12, 82);
            this.grp_period.Name = "grp_period";
            this.grp_period.Size = new System.Drawing.Size(468, 100);
            this.grp_period.TabIndex = 1;
            this.grp_period.TabStop = false;
            this.grp_period.Text = "Period";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "To";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "From";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dtp_to
            // 
            this.dtp_to.Location = new System.Drawing.Point(96, 62);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(200, 20);
            this.dtp_to.TabIndex = 1;
            // 
            // dtp_from
            // 
            this.dtp_from.Location = new System.Drawing.Point(96, 25);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(200, 20);
            this.dtp_from.TabIndex = 0;
            // 
            // grp_curr
            // 
            this.grp_curr.Controls.Add(this.label4);
            this.grp_curr.Controls.Add(this.label3);
            this.grp_curr.Controls.Add(this.txt_curr);
            this.grp_curr.Controls.Add(this.cb_curr);
            this.grp_curr.Location = new System.Drawing.Point(12, 188);
            this.grp_curr.Name = "grp_curr";
            this.grp_curr.Size = new System.Drawing.Size(468, 100);
            this.grp_curr.TabIndex = 1;
            this.grp_curr.TabStop = false;
            this.grp_curr.Text = "Currencies";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Exchange";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Currencies";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txt_curr
            // 
            this.txt_curr.Location = new System.Drawing.Point(96, 56);
            this.txt_curr.Name = "txt_curr";
            this.txt_curr.Size = new System.Drawing.Size(200, 20);
            this.txt_curr.TabIndex = 1;
            // 
            // cb_curr
            // 
            this.cb_curr.FormattingEnabled = true;
            this.cb_curr.Location = new System.Drawing.Point(96, 19);
            this.cb_curr.Name = "cb_curr";
            this.cb_curr.Size = new System.Drawing.Size(200, 21);
            this.cb_curr.TabIndex = 0;
            this.cb_curr.SelectedIndexChanged += new System.EventHandler(this.cb_curr_SelectedIndexChanged);
            // 
            // grp_acc
            // 
            this.grp_acc.AutoSize = true;
            this.grp_acc.Controls.Add(this.btn_acc_number);
            this.grp_acc.Controls.Add(this.txt_acc_name);
            this.grp_acc.Controls.Add(this.txt_acc_number);
            this.grp_acc.Location = new System.Drawing.Point(12, 294);
            this.grp_acc.Name = "grp_acc";
            this.grp_acc.Size = new System.Drawing.Size(468, 93);
            this.grp_acc.TabIndex = 1;
            this.grp_acc.TabStop = false;
            this.grp_acc.Text = "Account";
            // 
            // btn_acc_number
            // 
            this.btn_acc_number.Location = new System.Drawing.Point(246, 19);
            this.btn_acc_number.Name = "btn_acc_number";
            this.btn_acc_number.Size = new System.Drawing.Size(49, 20);
            this.btn_acc_number.TabIndex = 2;
            this.btn_acc_number.Text = "Search";
            this.btn_acc_number.UseVisualStyleBackColor = true;
            this.btn_acc_number.Click += new System.EventHandler(this.btn_acc_number_Click);
            // 
            // txt_acc_name
            // 
            this.txt_acc_name.Location = new System.Drawing.Point(96, 54);
            this.txt_acc_name.Name = "txt_acc_name";
            this.txt_acc_name.Size = new System.Drawing.Size(200, 20);
            this.txt_acc_name.TabIndex = 1;
            // 
            // txt_acc_number
            // 
            this.txt_acc_number.Location = new System.Drawing.Point(96, 19);
            this.txt_acc_number.Name = "txt_acc_number";
            this.txt_acc_number.Size = new System.Drawing.Size(144, 20);
            this.txt_acc_number.TabIndex = 0;
            // 
            // grp_btn
            // 
            this.grp_btn.Controls.Add(this.btn_view);
            this.grp_btn.Controls.Add(this.btn_exit);
            this.grp_btn.Location = new System.Drawing.Point(12, 393);
            this.grp_btn.Name = "grp_btn";
            this.grp_btn.Size = new System.Drawing.Size(468, 59);
            this.grp_btn.TabIndex = 1;
            this.grp_btn.TabStop = false;
            // 
            // btn_view
            // 
            this.btn_view.Location = new System.Drawing.Point(34, 19);
            this.btn_view.Name = "btn_view";
            this.btn_view.Size = new System.Drawing.Size(70, 26);
            this.btn_view.TabIndex = 1;
            this.btn_view.Text = "View";
            this.btn_view.UseVisualStyleBackColor = true;
            this.btn_view.Click += new System.EventHandler(this.btn_view_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.Location = new System.Drawing.Point(127, 18);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(67, 27);
            this.btn_exit.TabIndex = 0;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // Form_Acc_Query
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 459);
            this.Controls.Add(this.grp_period);
            this.Controls.Add(this.grp_curr);
            this.Controls.Add(this.grp_acc);
            this.Controls.Add(this.grp_btn);
            this.Controls.Add(this.grp_type_restriction);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Acc_Query";
            this.Text = "Form_Acc_Query";
            this.Load += new System.EventHandler(this.Form_Acc_Query_Load);
            this.grp_type_restriction.ResumeLayout(false);
            this.grp_type_restriction.PerformLayout();
            this.grp_period.ResumeLayout(false);
            this.grp_period.PerformLayout();
            this.grp_curr.ResumeLayout(false);
            this.grp_curr.PerformLayout();
            this.grp_acc.ResumeLayout(false);
            this.grp_acc.PerformLayout();
            this.grp_btn.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_type_restriction;
        private System.Windows.Forms.CheckBox chk_exch;
        private System.Windows.Forms.CheckBox chk_Receipt;
        private System.Windows.Forms.CheckBox chk_daily;
        private System.Windows.Forms.GroupBox grp_period;
        private System.Windows.Forms.GroupBox grp_curr;
        private System.Windows.Forms.GroupBox grp_btn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_curr;
        private System.Windows.Forms.ComboBox cb_curr;
        private System.Windows.Forms.Button btn_acc_number;
        private System.Windows.Forms.TextBox txt_acc_name;
        private System.Windows.Forms.TextBox txt_acc_number;
        private System.Windows.Forms.Button btn_view;
        private System.Windows.Forms.Button btn_exit;
        public System.Windows.Forms.GroupBox grp_acc;
    }
}