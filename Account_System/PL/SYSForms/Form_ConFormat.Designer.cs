namespace Account_System.PL.SYSForms
{
    partial class Delete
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Delete));
            this.btn_NewServer = new System.Windows.Forms.Button();
            this.btn_SaveServer = new System.Windows.Forms.Button();
            this.btn_BrowseServer = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.txt_UserDB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_ServerName = new System.Windows.Forms.TextBox();
            this.txt_PassDB = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_DB = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txt_ConnMode = new System.Windows.Forms.TextBox();
            this.flowLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_NewServer
            // 
            this.btn_NewServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_NewServer.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_NewServer.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_NewServer.Location = new System.Drawing.Point(258, 3);
            this.btn_NewServer.Name = "btn_NewServer";
            this.btn_NewServer.Size = new System.Drawing.Size(79, 29);
            this.btn_NewServer.TabIndex = 8;
            this.btn_NewServer.Text = "New";
            this.btn_NewServer.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_NewServer.UseVisualStyleBackColor = true;
            this.btn_NewServer.Click += new System.EventHandler(this.btn_NewServer_Click);
            // 
            // btn_SaveServer
            // 
            this.btn_SaveServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SaveServer.Enabled = false;
            this.btn_SaveServer.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SaveServer.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_SaveServer.Location = new System.Drawing.Point(173, 3);
            this.btn_SaveServer.Name = "btn_SaveServer";
            this.btn_SaveServer.Size = new System.Drawing.Size(79, 29);
            this.btn_SaveServer.TabIndex = 6;
            this.btn_SaveServer.Text = "Save";
            this.btn_SaveServer.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_SaveServer.UseVisualStyleBackColor = true;
            this.btn_SaveServer.Click += new System.EventHandler(this.btn_SaveServer_Click);
            // 
            // btn_BrowseServer
            // 
            this.btn_BrowseServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_BrowseServer.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_BrowseServer.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_BrowseServer.Location = new System.Drawing.Point(3, 3);
            this.btn_BrowseServer.Name = "btn_BrowseServer";
            this.btn_BrowseServer.Size = new System.Drawing.Size(79, 29);
            this.btn_BrowseServer.TabIndex = 9;
            this.btn_BrowseServer.Text = "View";
            this.btn_BrowseServer.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_BrowseServer.UseVisualStyleBackColor = true;
            this.btn_BrowseServer.Click += new System.EventHandler(this.btn_BrowseServer_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_delete.Location = new System.Drawing.Point(343, 3);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(79, 29);
            this.btn_delete.TabIndex = 7;
            this.btn_delete.Text = "Delete";
            this.btn_delete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_ExitServer_Click);
            // 
            // btn_Exit
            // 
            this.btn_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Exit.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Exit.Location = new System.Drawing.Point(88, 3);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(79, 29);
            this.btn_Exit.TabIndex = 10;
            this.btn_Exit.Text = "Exit";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.Controls.Add(this.btn_BrowseServer);
            this.flowLayoutPanel1.Controls.Add(this.btn_Exit);
            this.flowLayoutPanel1.Controls.Add(this.btn_SaveServer);
            this.flowLayoutPanel1.Controls.Add(this.btn_NewServer);
            this.flowLayoutPanel1.Controls.Add(this.btn_delete);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(12, 230);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(425, 52);
            this.flowLayoutPanel1.TabIndex = 11;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // txt_UserDB
            // 
            this.txt_UserDB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_UserDB.Enabled = false;
            this.txt_UserDB.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_UserDB.Location = new System.Drawing.Point(149, 126);
            this.txt_UserDB.Name = "txt_UserDB";
            this.txt_UserDB.Size = new System.Drawing.Size(264, 28);
            this.txt_UserDB.TabIndex = 4;
            this.txt_UserDB.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            this.txt_UserDB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_UserDB_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Connection Mode";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_ServerName
            // 
            this.txt_ServerName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_ServerName.Enabled = false;
            this.txt_ServerName.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ServerName.Location = new System.Drawing.Point(149, 85);
            this.txt_ServerName.Name = "txt_ServerName";
            this.txt_ServerName.Size = new System.Drawing.Size(264, 28);
            this.txt_ServerName.TabIndex = 2;
            this.txt_ServerName.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            this.txt_ServerName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_ServerName_KeyDown);
            // 
            // txt_PassDB
            // 
            this.txt_PassDB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_PassDB.Enabled = false;
            this.txt_PassDB.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_PassDB.Location = new System.Drawing.Point(149, 167);
            this.txt_PassDB.Name = "txt_PassDB";
            this.txt_PassDB.Size = new System.Drawing.Size(264, 28);
            this.txt_PassDB.TabIndex = 5;
            this.txt_PassDB.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            this.txt_PassDB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_PassDB_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 41);
            this.label5.TabIndex = 4;
            this.label5.Text = "Server Name";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 41);
            this.label4.TabIndex = 3;
            this.label4.Text = "DataBase";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 41);
            this.label3.TabIndex = 2;
            this.label3.Text = "User";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txt_DB
            // 
            this.txt_DB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_DB.Enabled = false;
            this.txt_DB.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_DB.Location = new System.Drawing.Point(149, 44);
            this.txt_DB.Name = "txt_DB";
            this.txt_DB.Size = new System.Drawing.Size(264, 28);
            this.txt_DB.TabIndex = 3;
            this.txt_DB.TextChanged += new System.EventHandler(this.txt_DB_TextChanged);
            this.txt_DB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_DB_KeyDown);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.18518F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.81481F));
            this.tableLayoutPanel1.Controls.Add(this.txt_ConnMode, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_DB, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txt_PassDB, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.txt_ServerName, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_UserDB, 1, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(416, 205);
            this.tableLayoutPanel1.TabIndex = 12;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // txt_ConnMode
            // 
            this.txt_ConnMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_ConnMode.Enabled = false;
            this.txt_ConnMode.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ConnMode.Location = new System.Drawing.Point(149, 3);
            this.txt_ConnMode.Name = "txt_ConnMode";
            this.txt_ConnMode.Size = new System.Drawing.Size(264, 28);
            this.txt_ConnMode.TabIndex = 1;
            this.txt_ConnMode.TextChanged += new System.EventHandler(this.txt_ConnMode_TextChanged);
            this.txt_ConnMode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_ConnMode_KeyDown);
            // 
            // Delete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 299);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Delete";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configration DB";
            this.Load += new System.EventHandler(this.Form_ConFormat_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_NewServer;
        private System.Windows.Forms.Button btn_SaveServer;
        private System.Windows.Forms.Button btn_BrowseServer;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox txt_UserDB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_ServerName;
        private System.Windows.Forms.TextBox txt_PassDB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_DB;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txt_ConnMode;
    }
}