namespace Account_System.BL.SYSForms
{
    partial class Form_Restore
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Restore));
            this.btn_exit_bak = new System.Windows.Forms.Button();
            this.btn_restore_bak = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_exit_bak
            // 
            this.btn_exit_bak.Location = new System.Drawing.Point(12, 77);
            this.btn_exit_bak.Name = "btn_exit_bak";
            this.btn_exit_bak.Size = new System.Drawing.Size(75, 23);
            this.btn_exit_bak.TabIndex = 0;
            this.btn_exit_bak.Text = "Exit";
            this.btn_exit_bak.UseVisualStyleBackColor = true;
            this.btn_exit_bak.Click += new System.EventHandler(this.btn_exit_bak_Click);
            // 
            // btn_restore_bak
            // 
            this.btn_restore_bak.Location = new System.Drawing.Point(111, 77);
            this.btn_restore_bak.Name = "btn_restore_bak";
            this.btn_restore_bak.Size = new System.Drawing.Size(161, 23);
            this.btn_restore_bak.TabIndex = 1;
            this.btn_restore_bak.Text = "Restore";
            this.btn_restore_bak.UseVisualStyleBackColor = true;
            this.btn_restore_bak.Click += new System.EventHandler(this.btn_restore_bak_Click);
            // 
            // Form_Restore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 120);
            this.Controls.Add(this.btn_restore_bak);
            this.Controls.Add(this.btn_exit_bak);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Restore";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Restore a Backup";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_exit_bak;
        private System.Windows.Forms.Button btn_restore_bak;
    }
}