namespace Account_System.PL.Users
{
    partial class Form_Users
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Users));
            this.group_user = new System.Windows.Forms.GroupBox();
            this.rb_users_limit = new System.Windows.Forms.RadioButton();
            this.rb_admin = new System.Windows.Forms.RadioButton();
            this.chk_users_status_user = new System.Windows.Forms.CheckBox();
            this.txt_users_email = new System.Windows.Forms.TextBox();
            this.txt_users_phone = new System.Windows.Forms.TextBox();
            this.txt_users_password = new System.Windows.Forms.TextBox();
            this.txt_users_user = new System.Windows.Forms.TextBox();
            this.txt_users_fullName = new System.Windows.Forms.TextBox();
            this.txt_users_no = new System.Windows.Forms.TextBox();
            this.label_txt_users_status_user = new System.Windows.Forms.Label();
            this.label_txt_users_email = new System.Windows.Forms.Label();
            this.label_txt_users_phone = new System.Windows.Forms.Label();
            this.label_txt_users_password = new System.Windows.Forms.Label();
            this.label_txt_users_user = new System.Windows.Forms.Label();
            this.label_txt_users_fullName = new System.Windows.Forms.Label();
            this.label_txt_users_no = new System.Windows.Forms.Label();
            this.group_image = new System.Windows.Forms.GroupBox();
            this.btn_users_browse = new System.Windows.Forms.Button();
            this.btn_users_clear = new System.Windows.Forms.Button();
            this.pb_users = new System.Windows.Forms.PictureBox();
            this.group_dgv_users = new System.Windows.Forms.GroupBox();
            this.dgv_users = new System.Windows.Forms.DataGridView();
            this.group_users_buttons = new System.Windows.Forms.GroupBox();
            this.btn_users_new = new System.Windows.Forms.Button();
            this.btn_users_save = new System.Windows.Forms.Button();
            this.btn_users_delete = new System.Windows.Forms.Button();
            this.btn_users_edit = new System.Windows.Forms.Button();
            this.btn_users_exit = new System.Windows.Forms.Button();
            this.group_user.SuspendLayout();
            this.group_image.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_users)).BeginInit();
            this.group_dgv_users.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).BeginInit();
            this.group_users_buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // group_user
            // 
            this.group_user.Controls.Add(this.rb_users_limit);
            this.group_user.Controls.Add(this.rb_admin);
            this.group_user.Controls.Add(this.chk_users_status_user);
            this.group_user.Controls.Add(this.txt_users_email);
            this.group_user.Controls.Add(this.txt_users_phone);
            this.group_user.Controls.Add(this.txt_users_password);
            this.group_user.Controls.Add(this.txt_users_user);
            this.group_user.Controls.Add(this.txt_users_fullName);
            this.group_user.Controls.Add(this.txt_users_no);
            this.group_user.Controls.Add(this.label_txt_users_status_user);
            this.group_user.Controls.Add(this.label_txt_users_email);
            this.group_user.Controls.Add(this.label_txt_users_phone);
            this.group_user.Controls.Add(this.label_txt_users_password);
            this.group_user.Controls.Add(this.label_txt_users_user);
            this.group_user.Controls.Add(this.label_txt_users_fullName);
            this.group_user.Controls.Add(this.label_txt_users_no);
            this.group_user.Location = new System.Drawing.Point(180, 12);
            this.group_user.Name = "group_user";
            this.group_user.Size = new System.Drawing.Size(342, 225);
            this.group_user.TabIndex = 6;
            this.group_user.TabStop = false;
            this.group_user.Text = "Users";
            this.group_user.Enter += new System.EventHandler(this.group_user_Enter);
            // 
            // rb_users_limit
            // 
            this.rb_users_limit.AutoSize = true;
            this.rb_users_limit.Location = new System.Drawing.Point(272, 174);
            this.rb_users_limit.Name = "rb_users_limit";
            this.rb_users_limit.Size = new System.Drawing.Size(46, 17);
            this.rb_users_limit.TabIndex = 15;
            this.rb_users_limit.TabStop = true;
            this.rb_users_limit.Text = "Limit";
            this.rb_users_limit.UseVisualStyleBackColor = true;
            // 
            // rb_admin
            // 
            this.rb_admin.AutoSize = true;
            this.rb_admin.Location = new System.Drawing.Point(212, 174);
            this.rb_admin.Name = "rb_admin";
            this.rb_admin.Size = new System.Drawing.Size(54, 17);
            this.rb_admin.TabIndex = 14;
            this.rb_admin.TabStop = true;
            this.rb_admin.Text = "Admin";
            this.rb_admin.UseVisualStyleBackColor = true;
            // 
            // chk_users_status_user
            // 
            this.chk_users_status_user.AutoSize = true;
            this.chk_users_status_user.Location = new System.Drawing.Point(125, 175);
            this.chk_users_status_user.Name = "chk_users_status_user";
            this.chk_users_status_user.Size = new System.Drawing.Size(65, 17);
            this.chk_users_status_user.TabIndex = 13;
            this.chk_users_status_user.Text = "Enabled";
            this.chk_users_status_user.UseVisualStyleBackColor = true;
            // 
            // txt_users_email
            // 
            this.txt_users_email.Enabled = false;
            this.txt_users_email.Location = new System.Drawing.Point(125, 149);
            this.txt_users_email.Name = "txt_users_email";
            this.txt_users_email.Size = new System.Drawing.Size(192, 20);
            this.txt_users_email.TabIndex = 12;
            this.txt_users_email.Validated += new System.EventHandler(this.textBox6_Validated);
            // 
            // txt_users_phone
            // 
            this.txt_users_phone.Enabled = false;
            this.txt_users_phone.Location = new System.Drawing.Point(125, 123);
            this.txt_users_phone.Name = "txt_users_phone";
            this.txt_users_phone.Size = new System.Drawing.Size(192, 20);
            this.txt_users_phone.TabIndex = 11;
            // 
            // txt_users_password
            // 
            this.txt_users_password.Enabled = false;
            this.txt_users_password.Location = new System.Drawing.Point(125, 97);
            this.txt_users_password.Name = "txt_users_password";
            this.txt_users_password.Size = new System.Drawing.Size(192, 20);
            this.txt_users_password.TabIndex = 10;
            // 
            // txt_users_user
            // 
            this.txt_users_user.Enabled = false;
            this.txt_users_user.Location = new System.Drawing.Point(125, 71);
            this.txt_users_user.Name = "txt_users_user";
            this.txt_users_user.Size = new System.Drawing.Size(192, 20);
            this.txt_users_user.TabIndex = 9;
            // 
            // txt_users_fullName
            // 
            this.txt_users_fullName.Enabled = false;
            this.txt_users_fullName.Location = new System.Drawing.Point(125, 45);
            this.txt_users_fullName.Name = "txt_users_fullName";
            this.txt_users_fullName.Size = new System.Drawing.Size(192, 20);
            this.txt_users_fullName.TabIndex = 8;
            // 
            // txt_users_no
            // 
            this.txt_users_no.Enabled = false;
            this.txt_users_no.Location = new System.Drawing.Point(125, 19);
            this.txt_users_no.Name = "txt_users_no";
            this.txt_users_no.Size = new System.Drawing.Size(192, 20);
            this.txt_users_no.TabIndex = 7;
            // 
            // label_txt_users_status_user
            // 
            this.label_txt_users_status_user.AutoSize = true;
            this.label_txt_users_status_user.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_status_user.Location = new System.Drawing.Point(23, 174);
            this.label_txt_users_status_user.Name = "label_txt_users_status_user";
            this.label_txt_users_status_user.Size = new System.Drawing.Size(81, 17);
            this.label_txt_users_status_user.TabIndex = 6;
            this.label_txt_users_status_user.Text = "Status User";
            // 
            // label_txt_users_email
            // 
            this.label_txt_users_email.AutoSize = true;
            this.label_txt_users_email.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_email.Location = new System.Drawing.Point(23, 152);
            this.label_txt_users_email.Name = "label_txt_users_email";
            this.label_txt_users_email.Size = new System.Drawing.Size(40, 17);
            this.label_txt_users_email.TabIndex = 5;
            this.label_txt_users_email.Text = "Email";
            // 
            // label_txt_users_phone
            // 
            this.label_txt_users_phone.AutoSize = true;
            this.label_txt_users_phone.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_phone.Location = new System.Drawing.Point(23, 126);
            this.label_txt_users_phone.Name = "label_txt_users_phone";
            this.label_txt_users_phone.Size = new System.Drawing.Size(71, 17);
            this.label_txt_users_phone.TabIndex = 4;
            this.label_txt_users_phone.Text = "Phone No.";
            // 
            // label_txt_users_password
            // 
            this.label_txt_users_password.AutoSize = true;
            this.label_txt_users_password.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_password.Location = new System.Drawing.Point(23, 100);
            this.label_txt_users_password.Name = "label_txt_users_password";
            this.label_txt_users_password.Size = new System.Drawing.Size(68, 17);
            this.label_txt_users_password.TabIndex = 3;
            this.label_txt_users_password.Text = "Password";
            // 
            // label_txt_users_user
            // 
            this.label_txt_users_user.AutoSize = true;
            this.label_txt_users_user.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_user.Location = new System.Drawing.Point(23, 74);
            this.label_txt_users_user.Name = "label_txt_users_user";
            this.label_txt_users_user.Size = new System.Drawing.Size(76, 17);
            this.label_txt_users_user.TabIndex = 2;
            this.label_txt_users_user.Text = "User Name";
            this.label_txt_users_user.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // label_txt_users_fullName
            // 
            this.label_txt_users_fullName.AutoSize = true;
            this.label_txt_users_fullName.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_fullName.Location = new System.Drawing.Point(23, 48);
            this.label_txt_users_fullName.Name = "label_txt_users_fullName";
            this.label_txt_users_fullName.Size = new System.Drawing.Size(68, 17);
            this.label_txt_users_fullName.TabIndex = 1;
            this.label_txt_users_fullName.Text = "Full Name";
            // 
            // label_txt_users_no
            // 
            this.label_txt_users_no.AutoSize = true;
            this.label_txt_users_no.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_txt_users_no.Location = new System.Drawing.Point(23, 22);
            this.label_txt_users_no.Name = "label_txt_users_no";
            this.label_txt_users_no.Size = new System.Drawing.Size(61, 17);
            this.label_txt_users_no.TabIndex = 0;
            this.label_txt_users_no.Text = "User No.";
            // 
            // group_image
            // 
            this.group_image.Controls.Add(this.btn_users_browse);
            this.group_image.Controls.Add(this.btn_users_clear);
            this.group_image.Controls.Add(this.pb_users);
            this.group_image.Location = new System.Drawing.Point(12, 12);
            this.group_image.Name = "group_image";
            this.group_image.Size = new System.Drawing.Size(166, 225);
            this.group_image.TabIndex = 7;
            this.group_image.TabStop = false;
            // 
            // btn_users_browse
            // 
            this.btn_users_browse.Enabled = false;
            this.btn_users_browse.Location = new System.Drawing.Point(6, 176);
            this.btn_users_browse.Name = "btn_users_browse";
            this.btn_users_browse.Size = new System.Drawing.Size(75, 23);
            this.btn_users_browse.TabIndex = 2;
            this.btn_users_browse.Text = "Browse";
            this.btn_users_browse.UseVisualStyleBackColor = true;
            this.btn_users_browse.Click += new System.EventHandler(this.btn_users_browse_Click);
            // 
            // btn_users_clear
            // 
            this.btn_users_clear.Enabled = false;
            this.btn_users_clear.Location = new System.Drawing.Point(87, 176);
            this.btn_users_clear.Name = "btn_users_clear";
            this.btn_users_clear.Size = new System.Drawing.Size(75, 23);
            this.btn_users_clear.TabIndex = 1;
            this.btn_users_clear.Text = "Clear";
            this.btn_users_clear.UseVisualStyleBackColor = true;
            this.btn_users_clear.Click += new System.EventHandler(this.btn_users_clear_Click);
            // 
            // pb_users
            // 
            this.pb_users.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb_users.Location = new System.Drawing.Point(3, 16);
            this.pb_users.Name = "pb_users";
            this.pb_users.Size = new System.Drawing.Size(160, 206);
            this.pb_users.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_users.TabIndex = 0;
            this.pb_users.TabStop = false;
            // 
            // group_dgv_users
            // 
            this.group_dgv_users.Controls.Add(this.dgv_users);
            this.group_dgv_users.Location = new System.Drawing.Point(12, 243);
            this.group_dgv_users.Name = "group_dgv_users";
            this.group_dgv_users.Size = new System.Drawing.Size(510, 161);
            this.group_dgv_users.TabIndex = 8;
            this.group_dgv_users.TabStop = false;
            this.group_dgv_users.Text = "Users";
            // 
            // dgv_users
            // 
            this.dgv_users.AllowUserToAddRows = false;
            this.dgv_users.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_users.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_users.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_users.Location = new System.Drawing.Point(3, 16);
            this.dgv_users.Name = "dgv_users";
            this.dgv_users.RowHeadersVisible = false;
            this.dgv_users.Size = new System.Drawing.Size(504, 142);
            this.dgv_users.TabIndex = 0;
            this.dgv_users.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_users_CellContentClick);
            this.dgv_users.DoubleClick += new System.EventHandler(this.dgv_users_DoubleClick);
            // 
            // group_users_buttons
            // 
            this.group_users_buttons.Controls.Add(this.btn_users_new);
            this.group_users_buttons.Controls.Add(this.btn_users_save);
            this.group_users_buttons.Controls.Add(this.btn_users_delete);
            this.group_users_buttons.Controls.Add(this.btn_users_edit);
            this.group_users_buttons.Controls.Add(this.btn_users_exit);
            this.group_users_buttons.Location = new System.Drawing.Point(12, 410);
            this.group_users_buttons.Name = "group_users_buttons";
            this.group_users_buttons.Size = new System.Drawing.Size(510, 64);
            this.group_users_buttons.TabIndex = 9;
            this.group_users_buttons.TabStop = false;
            // 
            // btn_users_new
            // 
            this.btn_users_new.Image = ((System.Drawing.Image)(resources.GetObject("btn_users_new.Image")));
            this.btn_users_new.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_users_new.Location = new System.Drawing.Point(410, 29);
            this.btn_users_new.Name = "btn_users_new";
            this.btn_users_new.Size = new System.Drawing.Size(75, 23);
            this.btn_users_new.TabIndex = 4;
            this.btn_users_new.Text = "New";
            this.btn_users_new.UseVisualStyleBackColor = true;
            this.btn_users_new.Click += new System.EventHandler(this.btn_users_new_Click);
            // 
            // btn_users_save
            // 
            this.btn_users_save.Enabled = false;
            this.btn_users_save.Image = ((System.Drawing.Image)(resources.GetObject("btn_users_save.Image")));
            this.btn_users_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_users_save.Location = new System.Drawing.Point(329, 29);
            this.btn_users_save.Name = "btn_users_save";
            this.btn_users_save.Size = new System.Drawing.Size(75, 23);
            this.btn_users_save.TabIndex = 3;
            this.btn_users_save.Text = "Save";
            this.btn_users_save.UseVisualStyleBackColor = true;
            this.btn_users_save.Click += new System.EventHandler(this.btn_users_save_Click);
            // 
            // btn_users_delete
            // 
            this.btn_users_delete.Enabled = false;
            this.btn_users_delete.Image = ((System.Drawing.Image)(resources.GetObject("btn_users_delete.Image")));
            this.btn_users_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_users_delete.Location = new System.Drawing.Point(167, 29);
            this.btn_users_delete.Name = "btn_users_delete";
            this.btn_users_delete.Size = new System.Drawing.Size(75, 23);
            this.btn_users_delete.TabIndex = 2;
            this.btn_users_delete.Text = "Delete";
            this.btn_users_delete.UseVisualStyleBackColor = true;
            this.btn_users_delete.Click += new System.EventHandler(this.btn_users_delete_Click);
            // 
            // btn_users_edit
            // 
            this.btn_users_edit.Enabled = false;
            this.btn_users_edit.Image = ((System.Drawing.Image)(resources.GetObject("btn_users_edit.Image")));
            this.btn_users_edit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_users_edit.Location = new System.Drawing.Point(248, 29);
            this.btn_users_edit.Name = "btn_users_edit";
            this.btn_users_edit.Size = new System.Drawing.Size(75, 23);
            this.btn_users_edit.TabIndex = 1;
            this.btn_users_edit.Text = "Edit";
            this.btn_users_edit.UseVisualStyleBackColor = true;
            this.btn_users_edit.Click += new System.EventHandler(this.btn_users_edit_Click);
            // 
            // btn_users_exit
            // 
            this.btn_users_exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_users_exit.Image")));
            this.btn_users_exit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_users_exit.Location = new System.Drawing.Point(6, 29);
            this.btn_users_exit.Name = "btn_users_exit";
            this.btn_users_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_users_exit.TabIndex = 0;
            this.btn_users_exit.Text = "Exit";
            this.btn_users_exit.UseVisualStyleBackColor = true;
            this.btn_users_exit.Click += new System.EventHandler(this.btn_users_exit_Click);
            // 
            // Form_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(537, 486);
            this.Controls.Add(this.group_users_buttons);
            this.Controls.Add(this.group_dgv_users);
            this.Controls.Add(this.group_image);
            this.Controls.Add(this.group_user);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Users";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Users";
            this.Load += new System.EventHandler(this.Form_Users_Load);
            this.group_user.ResumeLayout(false);
            this.group_user.PerformLayout();
            this.group_image.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_users)).EndInit();
            this.group_dgv_users.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).EndInit();
            this.group_users_buttons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox group_user;
        private System.Windows.Forms.CheckBox chk_users_status_user;
        private System.Windows.Forms.TextBox txt_users_email;
        private System.Windows.Forms.TextBox txt_users_phone;
        private System.Windows.Forms.TextBox txt_users_password;
        private System.Windows.Forms.TextBox txt_users_user;
        private System.Windows.Forms.TextBox txt_users_fullName;
        private System.Windows.Forms.TextBox txt_users_no;
        private System.Windows.Forms.Label label_txt_users_status_user;
        private System.Windows.Forms.Label label_txt_users_email;
        private System.Windows.Forms.Label label_txt_users_phone;
        private System.Windows.Forms.Label label_txt_users_password;
        private System.Windows.Forms.Label label_txt_users_user;
        private System.Windows.Forms.Label label_txt_users_fullName;
        private System.Windows.Forms.Label label_txt_users_no;
        private System.Windows.Forms.GroupBox group_image;
        private System.Windows.Forms.Button btn_users_browse;
        private System.Windows.Forms.Button btn_users_clear;
        private System.Windows.Forms.PictureBox pb_users;
        private System.Windows.Forms.GroupBox group_dgv_users;
        private System.Windows.Forms.DataGridView dgv_users;
        private System.Windows.Forms.GroupBox group_users_buttons;
        private System.Windows.Forms.Button btn_users_new;
        private System.Windows.Forms.Button btn_users_save;
        private System.Windows.Forms.Button btn_users_delete;
        private System.Windows.Forms.Button btn_users_edit;
        private System.Windows.Forms.Button btn_users_exit;
        private System.Windows.Forms.RadioButton rb_users_limit;
        private System.Windows.Forms.RadioButton rb_admin;
    }
}