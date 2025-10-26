namespace Account_System.BL.SYSForms
{
    partial class Form_Backup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Backup));
            this.btn_exit_bak = new System.Windows.Forms.Button();
            this.btn_create_bak = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_exit_bak
            // 
            this.btn_exit_bak.Location = new System.Drawing.Point(12, 200);
            this.btn_exit_bak.Name = "btn_exit_bak";
            this.btn_exit_bak.Size = new System.Drawing.Size(75, 23);
            this.btn_exit_bak.TabIndex = 0;
            this.btn_exit_bak.Text = "Exit";
            this.btn_exit_bak.UseVisualStyleBackColor = true;
            // 
            // btn_create_bak
            // 
            this.btn_create_bak.Location = new System.Drawing.Point(116, 200);
            this.btn_create_bak.Name = "btn_create_bak";
            this.btn_create_bak.Size = new System.Drawing.Size(156, 23);
            this.btn_create_bak.TabIndex = 1;
            this.btn_create_bak.Text = "Create a Backup";
            this.btn_create_bak.UseVisualStyleBackColor = true;
            this.btn_create_bak.Click += new System.EventHandler(this.btn_create_bak_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(116, 93);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(47, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Form_Backup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_create_bak);
            this.Controls.Add(this.btn_exit_bak);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Backup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create a Backup";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_exit_bak;
        private System.Windows.Forms.Button btn_create_bak;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}