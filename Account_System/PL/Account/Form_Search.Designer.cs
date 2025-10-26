namespace Account_System.PL.Account
{
    partial class Form_Search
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Search));
            this.grp_search = new System.Windows.Forms.GroupBox();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.grp_resulte = new System.Windows.Forms.GroupBox();
            this.dgv_search = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_search_exit = new System.Windows.Forms.Button();
            this.grp_search.SuspendLayout();
            this.grp_resulte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_search)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_search
            // 
            this.grp_search.Controls.Add(this.txt_search);
            this.grp_search.Location = new System.Drawing.Point(12, 12);
            this.grp_search.Name = "grp_search";
            this.grp_search.Size = new System.Drawing.Size(490, 68);
            this.grp_search.TabIndex = 0;
            this.grp_search.TabStop = false;
            this.grp_search.Text = "Search";
            // 
            // txt_search
            // 
            this.txt_search.Location = new System.Drawing.Point(52, 28);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(393, 20);
            this.txt_search.TabIndex = 0;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // grp_resulte
            // 
            this.grp_resulte.Controls.Add(this.dgv_search);
            this.grp_resulte.Location = new System.Drawing.Point(12, 86);
            this.grp_resulte.Name = "grp_resulte";
            this.grp_resulte.Size = new System.Drawing.Size(490, 204);
            this.grp_resulte.TabIndex = 1;
            this.grp_resulte.TabStop = false;
            this.grp_resulte.Text = "Search Resulte";
            // 
            // dgv_search
            // 
            this.dgv_search.AllowUserToAddRows = false;
            this.dgv_search.AllowUserToDeleteRows = false;
            this.dgv_search.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_search.BackgroundColor = System.Drawing.Color.Beige;
            this.dgv_search.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_search.Location = new System.Drawing.Point(3, 16);
            this.dgv_search.Name = "dgv_search";
            this.dgv_search.RowHeadersVisible = false;
            this.dgv_search.Size = new System.Drawing.Size(484, 185);
            this.dgv_search.TabIndex = 0;
            this.dgv_search.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_search_CellClick);
            this.dgv_search.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_search_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_search_exit);
            this.groupBox1.Location = new System.Drawing.Point(13, 296);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(489, 77);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // btn_search_exit
            // 
            this.btn_search_exit.Location = new System.Drawing.Point(216, 36);
            this.btn_search_exit.Name = "btn_search_exit";
            this.btn_search_exit.Size = new System.Drawing.Size(75, 23);
            this.btn_search_exit.TabIndex = 0;
            this.btn_search_exit.Text = "Exit";
            this.btn_search_exit.UseVisualStyleBackColor = true;
            this.btn_search_exit.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form_Search
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(514, 392);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grp_resulte);
            this.Controls.Add(this.grp_search);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Search";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Search Account";
            this.grp_search.ResumeLayout(false);
            this.grp_search.PerformLayout();
            this.grp_resulte.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_search)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_search;
        private System.Windows.Forms.GroupBox grp_resulte;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_search_exit;
        public System.Windows.Forms.TextBox txt_search;
        public System.Windows.Forms.DataGridView dgv_search;
    }
}