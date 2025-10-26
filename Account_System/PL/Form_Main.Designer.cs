namespace Account_System.PL
{
    partial class Form_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Main));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.switchUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restoreBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectConfigToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copmanyDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.boxiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.banksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currencyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountManualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.قيداليوميةالعامToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exchangeBondToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ستدالقبضToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printAccountingManuallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountStatementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.حركةالصندوقToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ميزانالمراجعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.الميزانيةالعموميةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.الأرباحوالخسائرToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.User = new System.Windows.Forms.ToolStripStatusLabel();
            this.LBL_User = new System.Windows.Forms.ToolStripStatusLabel();
            this.grp_acc = new System.Windows.Forms.GroupBox();
            this.dgv_acc_list = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.grp_acc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_acc_list)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.configToolStripMenuItem,
            this.accountsToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(950, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.switchUserToolStripMenuItem,
            this.backupToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("fileToolStripMenuItem.Image")));
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // switchUserToolStripMenuItem
            // 
            this.switchUserToolStripMenuItem.Enabled = false;
            this.switchUserToolStripMenuItem.Name = "switchUserToolStripMenuItem";
            this.switchUserToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.switchUserToolStripMenuItem.Text = "Switch User";
            // 
            // backupToolStripMenuItem
            // 
            this.backupToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createBackupToolStripMenuItem,
            this.restoreBackupToolStripMenuItem});
            this.backupToolStripMenuItem.Name = "backupToolStripMenuItem";
            this.backupToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.backupToolStripMenuItem.Text = "Backup";
            // 
            // createBackupToolStripMenuItem
            // 
            this.createBackupToolStripMenuItem.Name = "createBackupToolStripMenuItem";
            this.createBackupToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.createBackupToolStripMenuItem.Text = "Create Backup";
            this.createBackupToolStripMenuItem.Click += new System.EventHandler(this.createBackupToolStripMenuItem_Click);
            // 
            // restoreBackupToolStripMenuItem
            // 
            this.restoreBackupToolStripMenuItem.Name = "restoreBackupToolStripMenuItem";
            this.restoreBackupToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.restoreBackupToolStripMenuItem.Text = "Restore Backup";
            this.restoreBackupToolStripMenuItem.Click += new System.EventHandler(this.restoreBackupToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // configToolStripMenuItem
            // 
            this.configToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connectConfigToolStripMenuItem,
            this.copmanyDataToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.connectDataToolStripMenuItem,
            this.boxiesToolStripMenuItem,
            this.banksToolStripMenuItem,
            this.currencyToolStripMenuItem});
            this.configToolStripMenuItem.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.configToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("configToolStripMenuItem.Image")));
            this.configToolStripMenuItem.Name = "configToolStripMenuItem";
            this.configToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.configToolStripMenuItem.Text = "Config";
            // 
            // connectConfigToolStripMenuItem
            // 
            this.connectConfigToolStripMenuItem.Enabled = false;
            this.connectConfigToolStripMenuItem.Name = "connectConfigToolStripMenuItem";
            this.connectConfigToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.connectConfigToolStripMenuItem.Text = "Connect Config";
            // 
            // copmanyDataToolStripMenuItem
            // 
            this.copmanyDataToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("copmanyDataToolStripMenuItem.Image")));
            this.copmanyDataToolStripMenuItem.Name = "copmanyDataToolStripMenuItem";
            this.copmanyDataToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.copmanyDataToolStripMenuItem.Text = "Company Data";
            this.copmanyDataToolStripMenuItem.Click += new System.EventHandler(this.copmanyDataToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("usersToolStripMenuItem.Image")));
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.usersToolStripMenuItem.Text = "Users";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // connectDataToolStripMenuItem
            // 
            this.connectDataToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("connectDataToolStripMenuItem.Image")));
            this.connectDataToolStripMenuItem.Name = "connectDataToolStripMenuItem";
            this.connectDataToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.connectDataToolStripMenuItem.Text = "Contact Data";
            this.connectDataToolStripMenuItem.Click += new System.EventHandler(this.connectDataToolStripMenuItem_Click);
            // 
            // boxiesToolStripMenuItem
            // 
            this.boxiesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("boxiesToolStripMenuItem.Image")));
            this.boxiesToolStripMenuItem.Name = "boxiesToolStripMenuItem";
            this.boxiesToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.boxiesToolStripMenuItem.Text = "Boxes";
            this.boxiesToolStripMenuItem.Click += new System.EventHandler(this.boxiesToolStripMenuItem_Click);
            // 
            // banksToolStripMenuItem
            // 
            this.banksToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("banksToolStripMenuItem.Image")));
            this.banksToolStripMenuItem.Name = "banksToolStripMenuItem";
            this.banksToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.banksToolStripMenuItem.Text = "Banks";
            this.banksToolStripMenuItem.Click += new System.EventHandler(this.banksToolStripMenuItem_Click);
            // 
            // currencyToolStripMenuItem
            // 
            this.currencyToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("currencyToolStripMenuItem.Image")));
            this.currencyToolStripMenuItem.Name = "currencyToolStripMenuItem";
            this.currencyToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.currencyToolStripMenuItem.Text = "Currency";
            this.currencyToolStripMenuItem.Click += new System.EventHandler(this.currencyToolStripMenuItem_Click);
            // 
            // accountsToolStripMenuItem
            // 
            this.accountsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.accountManualToolStripMenuItem,
            this.قيداليوميةالعامToolStripMenuItem,
            this.exchangeBondToolStripMenuItem,
            this.ستدالقبضToolStripMenuItem});
            this.accountsToolStripMenuItem.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accountsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("accountsToolStripMenuItem.Image")));
            this.accountsToolStripMenuItem.Name = "accountsToolStripMenuItem";
            this.accountsToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.accountsToolStripMenuItem.Text = "Accounts";
            // 
            // accountManualToolStripMenuItem
            // 
            this.accountManualToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("accountManualToolStripMenuItem.Image")));
            this.accountManualToolStripMenuItem.Name = "accountManualToolStripMenuItem";
            this.accountManualToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.accountManualToolStripMenuItem.Text = "Account Manual";
            this.accountManualToolStripMenuItem.Click += new System.EventHandler(this.accountManualToolStripMenuItem_Click);
            // 
            // قيداليوميةالعامToolStripMenuItem
            // 
            this.قيداليوميةالعامToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("قيداليوميةالعامToolStripMenuItem.Image")));
            this.قيداليوميةالعامToolStripMenuItem.Name = "قيداليوميةالعامToolStripMenuItem";
            this.قيداليوميةالعامToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.J)));
            this.قيداليوميةالعامToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.قيداليوميةالعامToolStripMenuItem.Text = "قيد اليومية العام";
            this.قيداليوميةالعامToolStripMenuItem.Click += new System.EventHandler(this.قيداليوميةالعامToolStripMenuItem_Click);
            // 
            // exchangeBondToolStripMenuItem
            // 
            this.exchangeBondToolStripMenuItem.Name = "exchangeBondToolStripMenuItem";
            this.exchangeBondToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.exchangeBondToolStripMenuItem.Text = "Exchange Bond";
            this.exchangeBondToolStripMenuItem.Click += new System.EventHandler(this.exchangeBondToolStripMenuItem_Click);
            // 
            // ستدالقبضToolStripMenuItem
            // 
            this.ستدالقبضToolStripMenuItem.Name = "ستدالقبضToolStripMenuItem";
            this.ستدالقبضToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.ستدالقبضToolStripMenuItem.Text = "ستد القبض";
            this.ستدالقبضToolStripMenuItem.Click += new System.EventHandler(this.ستدالقبضToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.printAccountingManuallToolStripMenuItem,
            this.accountStatementToolStripMenuItem,
            this.حركةالصندوقToolStripMenuItem,
            this.ميزانالمراجعةToolStripMenuItem,
            this.الميزانيةالعموميةToolStripMenuItem,
            this.الأرباحوالخسائرToolStripMenuItem});
            this.reportsToolStripMenuItem.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("reportsToolStripMenuItem.Image")));
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.reportsToolStripMenuItem.Text = "Reports";
            this.reportsToolStripMenuItem.Click += new System.EventHandler(this.reportsToolStripMenuItem_Click);
            // 
            // printAccountingManuallToolStripMenuItem
            // 
            this.printAccountingManuallToolStripMenuItem.Name = "printAccountingManuallToolStripMenuItem";
            this.printAccountingManuallToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.printAccountingManuallToolStripMenuItem.Text = "Print Accounting Manuall";
            this.printAccountingManuallToolStripMenuItem.Click += new System.EventHandler(this.printAccountingManuallToolStripMenuItem_Click);
            // 
            // accountStatementToolStripMenuItem
            // 
            this.accountStatementToolStripMenuItem.Name = "accountStatementToolStripMenuItem";
            this.accountStatementToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.accountStatementToolStripMenuItem.Text = "Account Statement";
            this.accountStatementToolStripMenuItem.Click += new System.EventHandler(this.accountStatementToolStripMenuItem_Click);
            // 
            // حركةالصندوقToolStripMenuItem
            // 
            this.حركةالصندوقToolStripMenuItem.Name = "حركةالصندوقToolStripMenuItem";
            this.حركةالصندوقToolStripMenuItem.ShowShortcutKeys = false;
            this.حركةالصندوقToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.حركةالصندوقToolStripMenuItem.Text = "حركة الصندوق";
            this.حركةالصندوقToolStripMenuItem.Click += new System.EventHandler(this.حركةالصندوقToolStripMenuItem_Click);
            // 
            // ميزانالمراجعةToolStripMenuItem
            // 
            this.ميزانالمراجعةToolStripMenuItem.Name = "ميزانالمراجعةToolStripMenuItem";
            this.ميزانالمراجعةToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.ميزانالمراجعةToolStripMenuItem.Text = "ميزان المراجعة";
            // 
            // الميزانيةالعموميةToolStripMenuItem
            // 
            this.الميزانيةالعموميةToolStripMenuItem.Name = "الميزانيةالعموميةToolStripMenuItem";
            this.الميزانيةالعموميةToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.الميزانيةالعموميةToolStripMenuItem.Text = "الميزانية العمومية";
            this.الميزانيةالعموميةToolStripMenuItem.Click += new System.EventHandler(this.الميزانيةالعموميةToolStripMenuItem_Click);
            // 
            // الأرباحوالخسائرToolStripMenuItem
            // 
            this.الأرباحوالخسائرToolStripMenuItem.Name = "الأرباحوالخسائرToolStripMenuItem";
            this.الأرباحوالخسائرToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.الأرباحوالخسائرToolStripMenuItem.Text = "الأرباح والخسائر";
            this.الأرباحوالخسائرToolStripMenuItem.Click += new System.EventHandler(this.الأرباحوالخسائرToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helpToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("helpToolStripMenuItem.Image")));
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.User,
            this.LBL_User});
            this.statusStrip1.Location = new System.Drawing.Point(0, 411);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(950, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // User
            // 
            this.User.Name = "User";
            this.User.Size = new System.Drawing.Size(65, 17);
            this.User.Text = "User Name";
            this.User.Click += new System.EventHandler(this.toolStripStatusLabel1_Click);
            // 
            // LBL_User
            // 
            this.LBL_User.Name = "LBL_User";
            this.LBL_User.Size = new System.Drawing.Size(0, 17);
            // 
            // grp_acc
            // 
            this.grp_acc.Controls.Add(this.dgv_acc_list);
            this.grp_acc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grp_acc.Location = new System.Drawing.Point(0, 24);
            this.grp_acc.Name = "grp_acc";
            this.grp_acc.Size = new System.Drawing.Size(950, 387);
            this.grp_acc.TabIndex = 2;
            this.grp_acc.TabStop = false;
            this.grp_acc.Text = "Accounts List";
            // 
            // dgv_acc_list
            // 
            this.dgv_acc_list.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_acc_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_acc_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_acc_list.Location = new System.Drawing.Point(3, 18);
            this.dgv_acc_list.Name = "dgv_acc_list";
            this.dgv_acc_list.Size = new System.Drawing.Size(944, 366);
            this.dgv_acc_list.TabIndex = 0;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 433);
            this.Controls.Add(this.grp_acc);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Main";
            this.Text = "Simple Accounting System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.grp_acc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_acc_list)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem switchUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createBackupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restoreBackupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectConfigToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copmanyDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem boxiesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem banksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currencyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountManualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem قيداليوميةالعامToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exchangeBondToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ستدالقبضToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printAccountingManuallToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountStatementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem حركةالصندوقToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ميزانالمراجعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem الميزانيةالعموميةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem الأرباحوالخسائرToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel User;
        private System.Windows.Forms.ToolStripStatusLabel LBL_User;
        private System.Windows.Forms.GroupBox grp_acc;
        private System.Windows.Forms.DataGridView dgv_acc_list;
    }
}