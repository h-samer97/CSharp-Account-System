namespace Account_System.PL.Account
{
    partial class Form_Accounts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Accounts));
            this.grp_acc_manual = new System.Windows.Forms.GroupBox();
            this.treeview_acc = new System.Windows.Forms.TreeView();
            this.grp_acc_res = new System.Windows.Forms.GroupBox();
            this.txt_account_tag = new System.Windows.Forms.TextBox();
            this.cb_account_type = new System.Windows.Forms.ComboBox();
            this.cb_account_report = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.grp_acc_inputs = new System.Windows.Forms.GroupBox();
            this.txt_acc_parent_no = new System.Windows.Forms.TextBox();
            this.txt_acc_account_name = new System.Windows.Forms.TextBox();
            this.txt_acc_account_level = new System.Windows.Forms.TextBox();
            this.txt_acc_account_debit = new System.Windows.Forms.TextBox();
            this.txt_acc_account_creadit = new System.Windows.Forms.TextBox();
            this.txt_acc_account_balance = new System.Windows.Forms.TextBox();
            this.txt_acc_account_no = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.acc_account_debit = new System.Windows.Forms.Label();
            this.acc_account_creadit = new System.Windows.Forms.Label();
            this.acc_account_balance = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grp_acc_buttons = new System.Windows.Forms.GroupBox();
            this.btn_acc_delete = new System.Windows.Forms.Button();
            this.btn_acc_exit = new System.Windows.Forms.Button();
            this.btn_acc_save = new System.Windows.Forms.Button();
            this.btn_acc_edit = new System.Windows.Forms.Button();
            this.btn_acc_new = new System.Windows.Forms.Button();
            this.grp_acc_manual.SuspendLayout();
            this.grp_acc_res.SuspendLayout();
            this.grp_acc_inputs.SuspendLayout();
            this.grp_acc_buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_acc_manual
            // 
            this.grp_acc_manual.Controls.Add(this.treeview_acc);
            this.grp_acc_manual.Location = new System.Drawing.Point(590, 12);
            this.grp_acc_manual.Name = "grp_acc_manual";
            this.grp_acc_manual.Size = new System.Drawing.Size(326, 400);
            this.grp_acc_manual.TabIndex = 0;
            this.grp_acc_manual.TabStop = false;
            this.grp_acc_manual.Text = "Accounting Manual";
            this.grp_acc_manual.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // treeview_acc
            // 
            this.treeview_acc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeview_acc.Location = new System.Drawing.Point(3, 16);
            this.treeview_acc.Name = "treeview_acc";
            this.treeview_acc.Size = new System.Drawing.Size(320, 381);
            this.treeview_acc.TabIndex = 0;
            this.treeview_acc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeview_acc_AfterSelect);
            // 
            // grp_acc_res
            // 
            this.grp_acc_res.Controls.Add(this.txt_account_tag);
            this.grp_acc_res.Controls.Add(this.cb_account_type);
            this.grp_acc_res.Controls.Add(this.cb_account_report);
            this.grp_acc_res.Controls.Add(this.label9);
            this.grp_acc_res.Controls.Add(this.label8);
            this.grp_acc_res.Location = new System.Drawing.Point(12, 251);
            this.grp_acc_res.Name = "grp_acc_res";
            this.grp_acc_res.Size = new System.Drawing.Size(572, 161);
            this.grp_acc_res.TabIndex = 1;
            this.grp_acc_res.TabStop = false;
            this.grp_acc_res.Text = "Setting Account";
            this.grp_acc_res.Enter += new System.EventHandler(this.grp_acc_buttons_Enter);
            // 
            // txt_account_tag
            // 
            this.txt_account_tag.Location = new System.Drawing.Point(129, 90);
            this.txt_account_tag.Name = "txt_account_tag";
            this.txt_account_tag.Size = new System.Drawing.Size(37, 20);
            this.txt_account_tag.TabIndex = 14;
            this.txt_account_tag.Visible = false;
            this.txt_account_tag.TextChanged += new System.EventHandler(this.txt_account_tag_TextChanged);
            // 
            // cb_account_type
            // 
            this.cb_account_type.Enabled = false;
            this.cb_account_type.FormattingEnabled = true;
            this.cb_account_type.Location = new System.Drawing.Point(126, 54);
            this.cb_account_type.Name = "cb_account_type";
            this.cb_account_type.Size = new System.Drawing.Size(257, 21);
            this.cb_account_type.TabIndex = 10;
            // 
            // cb_account_report
            // 
            this.cb_account_report.Enabled = false;
            this.cb_account_report.FormattingEnabled = true;
            this.cb_account_report.Location = new System.Drawing.Point(126, 18);
            this.cb_account_report.Name = "cb_account_report";
            this.cb_account_report.Size = new System.Drawing.Size(257, 21);
            this.cb_account_report.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(43, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 13);
            this.label9.TabIndex = 2;
            this.label9.Text = "Account Type";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(53, 21);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(39, 13);
            this.label8.TabIndex = 1;
            this.label8.Text = "Report";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // grp_acc_inputs
            // 
            this.grp_acc_inputs.Controls.Add(this.txt_acc_parent_no);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_name);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_level);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_debit);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_creadit);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_balance);
            this.grp_acc_inputs.Controls.Add(this.txt_acc_account_no);
            this.grp_acc_inputs.Controls.Add(this.label7);
            this.grp_acc_inputs.Controls.Add(this.label6);
            this.grp_acc_inputs.Controls.Add(this.label5);
            this.grp_acc_inputs.Controls.Add(this.acc_account_debit);
            this.grp_acc_inputs.Controls.Add(this.acc_account_creadit);
            this.grp_acc_inputs.Controls.Add(this.acc_account_balance);
            this.grp_acc_inputs.Controls.Add(this.label1);
            this.grp_acc_inputs.Location = new System.Drawing.Point(12, 12);
            this.grp_acc_inputs.Name = "grp_acc_inputs";
            this.grp_acc_inputs.Size = new System.Drawing.Size(572, 233);
            this.grp_acc_inputs.TabIndex = 1;
            this.grp_acc_inputs.TabStop = false;
            this.grp_acc_inputs.Text = "Inputs";
            // 
            // txt_acc_parent_no
            // 
            this.txt_acc_parent_no.Enabled = false;
            this.txt_acc_parent_no.Location = new System.Drawing.Point(173, 48);
            this.txt_acc_parent_no.Name = "txt_acc_parent_no";
            this.txt_acc_parent_no.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_parent_no.TabIndex = 3;
            // 
            // txt_acc_account_name
            // 
            this.txt_acc_account_name.Enabled = false;
            this.txt_acc_account_name.Location = new System.Drawing.Point(173, 76);
            this.txt_acc_account_name.Name = "txt_acc_account_name";
            this.txt_acc_account_name.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_name.TabIndex = 4;
            this.txt_acc_account_name.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // txt_acc_account_level
            // 
            this.txt_acc_account_level.Enabled = false;
            this.txt_acc_account_level.Location = new System.Drawing.Point(173, 102);
            this.txt_acc_account_level.Name = "txt_acc_account_level";
            this.txt_acc_account_level.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_level.TabIndex = 5;
            // 
            // txt_acc_account_debit
            // 
            this.txt_acc_account_debit.Enabled = false;
            this.txt_acc_account_debit.Location = new System.Drawing.Point(173, 134);
            this.txt_acc_account_debit.Name = "txt_acc_account_debit";
            this.txt_acc_account_debit.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_debit.TabIndex = 6;
            // 
            // txt_acc_account_creadit
            // 
            this.txt_acc_account_creadit.Enabled = false;
            this.txt_acc_account_creadit.Location = new System.Drawing.Point(173, 163);
            this.txt_acc_account_creadit.Name = "txt_acc_account_creadit";
            this.txt_acc_account_creadit.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_creadit.TabIndex = 7;
            // 
            // txt_acc_account_balance
            // 
            this.txt_acc_account_balance.Enabled = false;
            this.txt_acc_account_balance.Location = new System.Drawing.Point(173, 193);
            this.txt_acc_account_balance.Name = "txt_acc_account_balance";
            this.txt_acc_account_balance.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_balance.TabIndex = 8;
            // 
            // txt_acc_account_no
            // 
            this.txt_acc_account_no.Enabled = false;
            this.txt_acc_account_no.Location = new System.Drawing.Point(173, 20);
            this.txt_acc_account_no.Name = "txt_acc_account_no";
            this.txt_acc_account_no.Size = new System.Drawing.Size(257, 20);
            this.txt_acc_account_no.TabIndex = 2;
            this.txt_acc_account_no.TextChanged += new System.EventHandler(this.txt_acc_account_no_TextChanged);
            this.txt_acc_account_no.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_acc_account_no_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(43, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Parent Account";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(46, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Account Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(48, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Account Level";
            // 
            // acc_account_debit
            // 
            this.acc_account_debit.AutoSize = true;
            this.acc_account_debit.Location = new System.Drawing.Point(51, 141);
            this.acc_account_debit.Name = "acc_account_debit";
            this.acc_account_debit.Size = new System.Drawing.Size(32, 13);
            this.acc_account_debit.TabIndex = 3;
            this.acc_account_debit.Text = "Debit";
            // 
            // acc_account_creadit
            // 
            this.acc_account_creadit.AutoSize = true;
            this.acc_account_creadit.Location = new System.Drawing.Point(48, 170);
            this.acc_account_creadit.Name = "acc_account_creadit";
            this.acc_account_creadit.Size = new System.Drawing.Size(44, 13);
            this.acc_account_creadit.TabIndex = 2;
            this.acc_account_creadit.Text = "Creadet";
            // 
            // acc_account_balance
            // 
            this.acc_account_balance.AutoSize = true;
            this.acc_account_balance.Location = new System.Drawing.Point(51, 200);
            this.acc_account_balance.Name = "acc_account_balance";
            this.acc_account_balance.Size = new System.Drawing.Size(46, 13);
            this.acc_account_balance.TabIndex = 1;
            this.acc_account_balance.Text = "Balance";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Account Number";
            // 
            // grp_acc_buttons
            // 
            this.grp_acc_buttons.Controls.Add(this.btn_acc_delete);
            this.grp_acc_buttons.Controls.Add(this.btn_acc_exit);
            this.grp_acc_buttons.Controls.Add(this.btn_acc_save);
            this.grp_acc_buttons.Controls.Add(this.btn_acc_edit);
            this.grp_acc_buttons.Controls.Add(this.btn_acc_new);
            this.grp_acc_buttons.Location = new System.Drawing.Point(85, 418);
            this.grp_acc_buttons.Name = "grp_acc_buttons";
            this.grp_acc_buttons.Size = new System.Drawing.Size(464, 61);
            this.grp_acc_buttons.TabIndex = 2;
            this.grp_acc_buttons.TabStop = false;
            // 
            // btn_acc_delete
            // 
            this.btn_acc_delete.Location = new System.Drawing.Point(140, 19);
            this.btn_acc_delete.Name = "btn_acc_delete";
            this.btn_acc_delete.Size = new System.Drawing.Size(75, 23);
            this.btn_acc_delete.TabIndex = 4;
            this.btn_acc_delete.Text = "Delete";
            this.btn_acc_delete.UseVisualStyleBackColor = true;
            this.btn_acc_delete.Click += new System.EventHandler(this.btn_acc_delete_Click);
            // 
            // btn_acc_exit
            // 
            this.btn_acc_exit.Location = new System.Drawing.Point(6, 19);
            this.btn_acc_exit.Name = "btn_acc_exit";
            this.btn_acc_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_acc_exit.TabIndex = 3;
            this.btn_acc_exit.Text = "Exit";
            this.btn_acc_exit.UseVisualStyleBackColor = true;
            this.btn_acc_exit.Click += new System.EventHandler(this.btn_acc_exit_Click);
            // 
            // btn_acc_save
            // 
            this.btn_acc_save.Enabled = false;
            this.btn_acc_save.Location = new System.Drawing.Point(302, 20);
            this.btn_acc_save.Name = "btn_acc_save";
            this.btn_acc_save.Size = new System.Drawing.Size(75, 23);
            this.btn_acc_save.TabIndex = 11;
            this.btn_acc_save.Text = "Save";
            this.btn_acc_save.UseVisualStyleBackColor = true;
            this.btn_acc_save.Click += new System.EventHandler(this.btn_acc_save_Click);
            // 
            // btn_acc_edit
            // 
            this.btn_acc_edit.Location = new System.Drawing.Point(221, 19);
            this.btn_acc_edit.Name = "btn_acc_edit";
            this.btn_acc_edit.Size = new System.Drawing.Size(75, 23);
            this.btn_acc_edit.TabIndex = 1;
            this.btn_acc_edit.Text = "Edit";
            this.btn_acc_edit.UseVisualStyleBackColor = true;
            this.btn_acc_edit.Click += new System.EventHandler(this.btn_acc_edit_Click);
            // 
            // btn_acc_new
            // 
            this.btn_acc_new.Location = new System.Drawing.Point(383, 20);
            this.btn_acc_new.Name = "btn_acc_new";
            this.btn_acc_new.Size = new System.Drawing.Size(75, 23);
            this.btn_acc_new.TabIndex = 0;
            this.btn_acc_new.Text = "New";
            this.btn_acc_new.UseVisualStyleBackColor = true;
            this.btn_acc_new.Click += new System.EventHandler(this.btn_acc_new_Click);
            // 
            // Form_Accounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 494);
            this.Controls.Add(this.grp_acc_buttons);
            this.Controls.Add(this.grp_acc_res);
            this.Controls.Add(this.grp_acc_inputs);
            this.Controls.Add(this.grp_acc_manual);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Accounts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Accounts";
            this.grp_acc_manual.ResumeLayout(false);
            this.grp_acc_res.ResumeLayout(false);
            this.grp_acc_res.PerformLayout();
            this.grp_acc_inputs.ResumeLayout(false);
            this.grp_acc_inputs.PerformLayout();
            this.grp_acc_buttons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_acc_manual;
        private System.Windows.Forms.GroupBox grp_acc_res;
        private System.Windows.Forms.GroupBox grp_acc_inputs;
        private System.Windows.Forms.TreeView treeview_acc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label acc_account_debit;
        private System.Windows.Forms.Label acc_account_creadit;
        private System.Windows.Forms.Label acc_account_balance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_acc_parent_no;
        private System.Windows.Forms.TextBox txt_acc_account_name;
        private System.Windows.Forms.TextBox txt_acc_account_level;
        private System.Windows.Forms.TextBox txt_acc_account_debit;
        private System.Windows.Forms.TextBox txt_acc_account_creadit;
        private System.Windows.Forms.TextBox txt_acc_account_balance;
        private System.Windows.Forms.TextBox txt_acc_account_no;
        private System.Windows.Forms.ComboBox cb_account_type;
        private System.Windows.Forms.ComboBox cb_account_report;
        private System.Windows.Forms.GroupBox grp_acc_buttons;
        private System.Windows.Forms.Button btn_acc_delete;
        private System.Windows.Forms.Button btn_acc_exit;
        private System.Windows.Forms.Button btn_acc_save;
        private System.Windows.Forms.Button btn_acc_edit;
        private System.Windows.Forms.Button btn_acc_new;
        private System.Windows.Forms.TextBox txt_account_tag;
    }
}