namespace Account_System.PL.SYSForms
{
    partial class Form_Cash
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Cash));
            this.grp_cash_cash = new System.Windows.Forms.GroupBox();
            this.dgv_cash_cash = new System.Windows.Forms.DataGridView();
            this.btn_cash_vshow = new System.Windows.Forms.Button();
            this.grp_cash_input = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_cash_acc_function = new System.Windows.Forms.TextBox();
            this.txt_cash_acc_name = new System.Windows.Forms.TextBox();
            this.txt_cash_acc_no = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grp_cash_ctrl = new System.Windows.Forms.GroupBox();
            this.btn_cash_exit = new System.Windows.Forms.Button();
            this.btn_cash_delete = new System.Windows.Forms.Button();
            this.btn_cash_new = new System.Windows.Forms.Button();
            this.btn_cash_save = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.grp_cash_cash.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_cash_cash)).BeginInit();
            this.grp_cash_input.SuspendLayout();
            this.grp_cash_ctrl.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_cash_cash
            // 
            this.grp_cash_cash.Controls.Add(this.dgv_cash_cash);
            this.grp_cash_cash.Location = new System.Drawing.Point(1, 3);
            this.grp_cash_cash.Name = "grp_cash_cash";
            this.grp_cash_cash.Size = new System.Drawing.Size(554, 196);
            this.grp_cash_cash.TabIndex = 0;
            this.grp_cash_cash.TabStop = false;
            this.grp_cash_cash.Text = "Cash";
            // 
            // dgv_cash_cash
            // 
            this.dgv_cash_cash.AllowUserToAddRows = false;
            this.dgv_cash_cash.AllowUserToDeleteRows = false;
            this.dgv_cash_cash.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_cash_cash.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_cash_cash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_cash_cash.Location = new System.Drawing.Point(3, 16);
            this.dgv_cash_cash.Name = "dgv_cash_cash";
            this.dgv_cash_cash.RowHeadersVisible = false;
            this.dgv_cash_cash.Size = new System.Drawing.Size(548, 177);
            this.dgv_cash_cash.TabIndex = 0;
            this.dgv_cash_cash.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_cash_cash_CellClick);
            this.dgv_cash_cash.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_cash_cash_CellContentClick);
            // 
            // btn_cash_vshow
            // 
            this.btn_cash_vshow.Location = new System.Drawing.Point(290, 29);
            this.btn_cash_vshow.Name = "btn_cash_vshow";
            this.btn_cash_vshow.Size = new System.Drawing.Size(79, 28);
            this.btn_cash_vshow.TabIndex = 1;
            this.btn_cash_vshow.Text = "Refresh";
            this.btn_cash_vshow.UseVisualStyleBackColor = true;
            this.btn_cash_vshow.Click += new System.EventHandler(this.btn_cash_vshow_Click);
            // 
            // grp_cash_input
            // 
            this.grp_cash_input.Controls.Add(this.label4);
            this.grp_cash_input.Controls.Add(this.label2);
            this.grp_cash_input.Controls.Add(this.txt_cash_acc_function);
            this.grp_cash_input.Controls.Add(this.txt_cash_acc_name);
            this.grp_cash_input.Controls.Add(this.txt_cash_acc_no);
            this.grp_cash_input.Controls.Add(this.label3);
            this.grp_cash_input.Controls.Add(this.label1);
            this.grp_cash_input.Location = new System.Drawing.Point(4, 205);
            this.grp_cash_input.Name = "grp_cash_input";
            this.grp_cash_input.Size = new System.Drawing.Size(554, 94);
            this.grp_cash_input.TabIndex = 1;
            this.grp_cash_input.TabStop = false;
            this.grp_cash_input.Text = "Inputs";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(257, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(9, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "|";
            // 
            // txt_cash_acc_function
            // 
            this.txt_cash_acc_function.Location = new System.Drawing.Point(190, 19);
            this.txt_cash_acc_function.Name = "txt_cash_acc_function";
            this.txt_cash_acc_function.Size = new System.Drawing.Size(61, 20);
            this.txt_cash_acc_function.TabIndex = 6;
            this.txt_cash_acc_function.Visible = false;
            this.txt_cash_acc_function.TextChanged += new System.EventHandler(this.txt_cash_acc_function_TextChanged);
            // 
            // txt_cash_acc_name
            // 
            this.txt_cash_acc_name.Location = new System.Drawing.Point(273, 52);
            this.txt_cash_acc_name.Name = "txt_cash_acc_name";
            this.txt_cash_acc_name.Size = new System.Drawing.Size(141, 20);
            this.txt_cash_acc_name.TabIndex = 2;
            // 
            // txt_cash_acc_no
            // 
            this.txt_cash_acc_no.Location = new System.Drawing.Point(273, 19);
            this.txt_cash_acc_no.Name = "txt_cash_acc_no";
            this.txt_cash_acc_no.Size = new System.Drawing.Size(141, 20);
            this.txt_cash_acc_no.TabIndex = 1;
            this.txt_cash_acc_no.TextChanged += new System.EventHandler(this.txt_cash_acc_no_TextChanged);
            this.txt_cash_acc_no.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_cash_acc_no_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(70, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Account_Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Account_NO";
            // 
            // grp_cash_ctrl
            // 
            this.grp_cash_ctrl.Controls.Add(this.btn_cash_vshow);
            this.grp_cash_ctrl.Controls.Add(this.btn_cash_exit);
            this.grp_cash_ctrl.Controls.Add(this.btn_cash_delete);
            this.grp_cash_ctrl.Controls.Add(this.btn_cash_new);
            this.grp_cash_ctrl.Controls.Add(this.btn_cash_save);
            this.grp_cash_ctrl.Location = new System.Drawing.Point(4, 305);
            this.grp_cash_ctrl.Name = "grp_cash_ctrl";
            this.grp_cash_ctrl.Size = new System.Drawing.Size(554, 88);
            this.grp_cash_ctrl.TabIndex = 2;
            this.grp_cash_ctrl.TabStop = false;
            // 
            // btn_cash_exit
            // 
            this.btn_cash_exit.Location = new System.Drawing.Point(11, 29);
            this.btn_cash_exit.Name = "btn_cash_exit";
            this.btn_cash_exit.Size = new System.Drawing.Size(86, 28);
            this.btn_cash_exit.TabIndex = 8;
            this.btn_cash_exit.Text = "Exit";
            this.btn_cash_exit.UseVisualStyleBackColor = true;
            this.btn_cash_exit.Click += new System.EventHandler(this.btn_cash_exit_Click);
            // 
            // btn_cash_delete
            // 
            this.btn_cash_delete.Location = new System.Drawing.Point(205, 29);
            this.btn_cash_delete.Name = "btn_cash_delete";
            this.btn_cash_delete.Size = new System.Drawing.Size(79, 28);
            this.btn_cash_delete.TabIndex = 7;
            this.btn_cash_delete.Text = "Delete";
            this.btn_cash_delete.UseVisualStyleBackColor = true;
            this.btn_cash_delete.Click += new System.EventHandler(this.btn_cash_delete_Click);
            // 
            // btn_cash_new
            // 
            this.btn_cash_new.Location = new System.Drawing.Point(461, 29);
            this.btn_cash_new.Name = "btn_cash_new";
            this.btn_cash_new.Size = new System.Drawing.Size(86, 28);
            this.btn_cash_new.TabIndex = 4;
            this.btn_cash_new.Text = "New";
            this.btn_cash_new.UseVisualStyleBackColor = true;
            this.btn_cash_new.Click += new System.EventHandler(this.btn_cash_new_Click);
            // 
            // btn_cash_save
            // 
            this.btn_cash_save.Location = new System.Drawing.Point(375, 29);
            this.btn_cash_save.Name = "btn_cash_save";
            this.btn_cash_save.Size = new System.Drawing.Size(80, 28);
            this.btn_cash_save.TabIndex = 5;
            this.btn_cash_save.Text = "Save";
            this.btn_cash_save.UseVisualStyleBackColor = true;
            this.btn_cash_save.Click += new System.EventHandler(this.btn_cash_save_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(420, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Enter To Search";
            // 
            // Form_Cash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 379);
            this.Controls.Add(this.grp_cash_ctrl);
            this.Controls.Add(this.grp_cash_input);
            this.Controls.Add(this.grp_cash_cash);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Cash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cash";
            this.Load += new System.EventHandler(this.Form_Cash_Load);
            this.grp_cash_cash.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_cash_cash)).EndInit();
            this.grp_cash_input.ResumeLayout(false);
            this.grp_cash_input.PerformLayout();
            this.grp_cash_ctrl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txt_cash_acc_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grp_cash_ctrl;
        private System.Windows.Forms.Button btn_cash_exit;
        private System.Windows.Forms.Button btn_cash_delete;
        private System.Windows.Forms.Button btn_cash_new;
        private System.Windows.Forms.Button btn_cash_save;
        public System.Windows.Forms.TextBox txt_cash_acc_function;
        public System.Windows.Forms.DataGridView dgv_cash_cash;
        public System.Windows.Forms.GroupBox grp_cash_cash;
        private System.Windows.Forms.Button btn_cash_vshow;
        public System.Windows.Forms.TextBox txt_cash_acc_no;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.GroupBox grp_cash_input;
        private System.Windows.Forms.Label label4;
    }
}