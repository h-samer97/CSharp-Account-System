namespace Account_System.PL.SYSForms
{
    partial class curr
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(curr));
            this.grp_cash_cash = new System.Windows.Forms.GroupBox();
            this.dgv_curr = new System.Windows.Forms.DataGridView();
            this.btn_curr_edit = new System.Windows.Forms.Button();
            this.grp_curr_input = new System.Windows.Forms.GroupBox();
            this.rb_curr_local = new System.Windows.Forms.RadioButton();
            this.rb_curr_frign = new System.Windows.Forms.RadioButton();
            this.txt_curr_part = new System.Windows.Forms.TextBox();
            this.txt_curr_exch = new System.Windows.Forms.TextBox();
            this.txt_curr_symbol = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_curr_acc_name = new System.Windows.Forms.TextBox();
            this.txt_curr_acc_no = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grp_cash_ctrl = new System.Windows.Forms.GroupBox();
            this.btn_curr_exit = new System.Windows.Forms.Button();
            this.btn_curr_delete = new System.Windows.Forms.Button();
            this.btn_curr_new = new System.Windows.Forms.Button();
            this.btn_curr_save = new System.Windows.Forms.Button();
            this.grp_cash_cash.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_curr)).BeginInit();
            this.grp_curr_input.SuspendLayout();
            this.grp_cash_ctrl.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_cash_cash
            // 
            this.grp_cash_cash.Controls.Add(this.dgv_curr);
            this.grp_cash_cash.Location = new System.Drawing.Point(27, 12);
            this.grp_cash_cash.Name = "grp_cash_cash";
            this.grp_cash_cash.Size = new System.Drawing.Size(517, 139);
            this.grp_cash_cash.TabIndex = 3;
            this.grp_cash_cash.TabStop = false;
            this.grp_cash_cash.Text = "Cash";
            // 
            // dgv_curr
            // 
            this.dgv_curr.AllowUserToAddRows = false;
            this.dgv_curr.AllowUserToDeleteRows = false;
            this.dgv_curr.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_curr.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_curr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_curr.Location = new System.Drawing.Point(3, 16);
            this.dgv_curr.Name = "dgv_curr";
            this.dgv_curr.RowHeadersVisible = false;
            this.dgv_curr.Size = new System.Drawing.Size(511, 120);
            this.dgv_curr.TabIndex = 0;
            this.dgv_curr.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_curr_CellClick);
            // 
            // btn_curr_edit
            // 
            this.btn_curr_edit.Enabled = false;
            this.btn_curr_edit.Location = new System.Drawing.Point(288, 29);
            this.btn_curr_edit.Name = "btn_curr_edit";
            this.btn_curr_edit.Size = new System.Drawing.Size(79, 28);
            this.btn_curr_edit.TabIndex = 8;
            this.btn_curr_edit.Text = "Edit";
            this.btn_curr_edit.UseVisualStyleBackColor = true;
            this.btn_curr_edit.Click += new System.EventHandler(this.btn_curr_edit_Click);
            // 
            // grp_curr_input
            // 
            this.grp_curr_input.Controls.Add(this.rb_curr_local);
            this.grp_curr_input.Controls.Add(this.rb_curr_frign);
            this.grp_curr_input.Controls.Add(this.txt_curr_part);
            this.grp_curr_input.Controls.Add(this.txt_curr_exch);
            this.grp_curr_input.Controls.Add(this.txt_curr_symbol);
            this.grp_curr_input.Controls.Add(this.label5);
            this.grp_curr_input.Controls.Add(this.label6);
            this.grp_curr_input.Controls.Add(this.label2);
            this.grp_curr_input.Controls.Add(this.label4);
            this.grp_curr_input.Controls.Add(this.txt_curr_acc_name);
            this.grp_curr_input.Controls.Add(this.txt_curr_acc_no);
            this.grp_curr_input.Controls.Add(this.label3);
            this.grp_curr_input.Controls.Add(this.label1);
            this.grp_curr_input.Location = new System.Drawing.Point(27, 157);
            this.grp_curr_input.Name = "grp_curr_input";
            this.grp_curr_input.Size = new System.Drawing.Size(517, 235);
            this.grp_curr_input.TabIndex = 4;
            this.grp_curr_input.TabStop = false;
            this.grp_curr_input.Text = "Inputs";
            // 
            // rb_curr_local
            // 
            this.rb_curr_local.AutoSize = true;
            this.rb_curr_local.Location = new System.Drawing.Point(397, 199);
            this.rb_curr_local.Name = "rb_curr_local";
            this.rb_curr_local.Size = new System.Drawing.Size(73, 17);
            this.rb_curr_local.TabIndex = 6;
            this.rb_curr_local.TabStop = true;
            this.rb_curr_local.Text = "Curr Local";
            this.rb_curr_local.UseVisualStyleBackColor = true;
            // 
            // rb_curr_frign
            // 
            this.rb_curr_frign.AutoSize = true;
            this.rb_curr_frign.Location = new System.Drawing.Point(250, 198);
            this.rb_curr_frign.Name = "rb_curr_frign";
            this.rb_curr_frign.Size = new System.Drawing.Size(70, 17);
            this.rb_curr_frign.TabIndex = 5;
            this.rb_curr_frign.TabStop = true;
            this.rb_curr_frign.Text = "Curr Frign";
            this.rb_curr_frign.UseVisualStyleBackColor = true;
            // 
            // txt_curr_part
            // 
            this.txt_curr_part.Enabled = false;
            this.txt_curr_part.Location = new System.Drawing.Point(250, 159);
            this.txt_curr_part.Name = "txt_curr_part";
            this.txt_curr_part.Size = new System.Drawing.Size(232, 20);
            this.txt_curr_part.TabIndex = 4;
            // 
            // txt_curr_exch
            // 
            this.txt_curr_exch.Location = new System.Drawing.Point(250, 124);
            this.txt_curr_exch.Name = "txt_curr_exch";
            this.txt_curr_exch.Size = new System.Drawing.Size(232, 20);
            this.txt_curr_exch.TabIndex = 3;
            // 
            // txt_curr_symbol
            // 
            this.txt_curr_symbol.Enabled = false;
            this.txt_curr_symbol.Location = new System.Drawing.Point(250, 88);
            this.txt_curr_symbol.Name = "txt_curr_symbol";
            this.txt_curr_symbol.Size = new System.Drawing.Size(232, 20);
            this.txt_curr_symbol.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(47, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "Currencies Exch";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(47, 91);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Currencies Symple";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Currencies Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Currencies Part";
            // 
            // txt_curr_acc_name
            // 
            this.txt_curr_acc_name.Location = new System.Drawing.Point(250, 52);
            this.txt_curr_acc_name.Name = "txt_curr_acc_name";
            this.txt_curr_acc_name.Size = new System.Drawing.Size(232, 20);
            this.txt_curr_acc_name.TabIndex = 1;
            // 
            // txt_curr_acc_no
            // 
            this.txt_curr_acc_no.Enabled = false;
            this.txt_curr_acc_no.Location = new System.Drawing.Point(250, 19);
            this.txt_curr_acc_no.Name = "txt_curr_acc_no";
            this.txt_curr_acc_no.Size = new System.Drawing.Size(232, 20);
            this.txt_curr_acc_no.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(47, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Currencies Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Currencies NO";
            // 
            // grp_cash_ctrl
            // 
            this.grp_cash_ctrl.Controls.Add(this.btn_curr_edit);
            this.grp_cash_ctrl.Controls.Add(this.btn_curr_exit);
            this.grp_cash_ctrl.Controls.Add(this.btn_curr_delete);
            this.grp_cash_ctrl.Controls.Add(this.btn_curr_new);
            this.grp_cash_ctrl.Controls.Add(this.btn_curr_save);
            this.grp_cash_ctrl.Location = new System.Drawing.Point(24, 398);
            this.grp_cash_ctrl.Name = "grp_cash_ctrl";
            this.grp_cash_ctrl.Size = new System.Drawing.Size(517, 88);
            this.grp_cash_ctrl.TabIndex = 5;
            this.grp_cash_ctrl.TabStop = false;
            // 
            // btn_curr_exit
            // 
            this.btn_curr_exit.Location = new System.Drawing.Point(50, 29);
            this.btn_curr_exit.Name = "btn_curr_exit";
            this.btn_curr_exit.Size = new System.Drawing.Size(62, 28);
            this.btn_curr_exit.TabIndex = 11;
            this.btn_curr_exit.Text = "Exit";
            this.btn_curr_exit.UseVisualStyleBackColor = true;
            this.btn_curr_exit.Click += new System.EventHandler(this.btn_curr_exit_Click);
            // 
            // btn_curr_delete
            // 
            this.btn_curr_delete.Location = new System.Drawing.Point(213, 29);
            this.btn_curr_delete.Name = "btn_curr_delete";
            this.btn_curr_delete.Size = new System.Drawing.Size(69, 28);
            this.btn_curr_delete.TabIndex = 10;
            this.btn_curr_delete.Text = "Delete";
            this.btn_curr_delete.UseVisualStyleBackColor = true;
            this.btn_curr_delete.Click += new System.EventHandler(this.btn_curr_delete_Click);
            // 
            // btn_curr_new
            // 
            this.btn_curr_new.Location = new System.Drawing.Point(448, 29);
            this.btn_curr_new.Name = "btn_curr_new";
            this.btn_curr_new.Size = new System.Drawing.Size(63, 28);
            this.btn_curr_new.TabIndex = 9;
            this.btn_curr_new.Text = "New";
            this.btn_curr_new.UseVisualStyleBackColor = true;
            this.btn_curr_new.Click += new System.EventHandler(this.btn_cash_new_Click);
            // 
            // btn_curr_save
            // 
            this.btn_curr_save.Location = new System.Drawing.Point(373, 29);
            this.btn_curr_save.Name = "btn_curr_save";
            this.btn_curr_save.Size = new System.Drawing.Size(69, 28);
            this.btn_curr_save.TabIndex = 7;
            this.btn_curr_save.Text = "Save";
            this.btn_curr_save.UseVisualStyleBackColor = true;
            this.btn_curr_save.Click += new System.EventHandler(this.btn_curr_save_Click);
            // 
            // curr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(573, 480);
            this.Controls.Add(this.grp_cash_cash);
            this.Controls.Add(this.grp_curr_input);
            this.Controls.Add(this.grp_cash_ctrl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "curr";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Currencies";
            this.Load += new System.EventHandler(this.curr_Load);
            this.grp_cash_cash.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_curr)).EndInit();
            this.grp_curr_input.ResumeLayout(false);
            this.grp_curr_input.PerformLayout();
            this.grp_cash_ctrl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.GroupBox grp_cash_cash;
        public System.Windows.Forms.DataGridView dgv_curr;
        private System.Windows.Forms.Button btn_curr_edit;
        public System.Windows.Forms.GroupBox grp_curr_input;
        private System.Windows.Forms.TextBox txt_curr_acc_name;
        public System.Windows.Forms.TextBox txt_curr_acc_no;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grp_cash_ctrl;
        private System.Windows.Forms.Button btn_curr_exit;
        private System.Windows.Forms.Button btn_curr_delete;
        private System.Windows.Forms.Button btn_curr_new;
        private System.Windows.Forms.Button btn_curr_save;
        private System.Windows.Forms.RadioButton rb_curr_local;
        private System.Windows.Forms.RadioButton rb_curr_frign;
        public System.Windows.Forms.TextBox txt_curr_part;
        private System.Windows.Forms.TextBox txt_curr_exch;
        public System.Windows.Forms.TextBox txt_curr_symbol;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}