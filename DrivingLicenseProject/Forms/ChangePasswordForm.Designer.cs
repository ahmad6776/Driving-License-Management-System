namespace DrivingLicenseProject
{
    partial class ChangePasswordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangePasswordForm));
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.texNewPassword = new System.Windows.Forms.TextBox();
            this.texConfirmPassword = new System.Windows.Forms.TextBox();
            this.laConfirmPassword = new System.Windows.Forms.Label();
            this.laPassword = new System.Windows.Forms.Label();
            this.picCurrentPassword = new System.Windows.Forms.PictureBox();
            this.texCurrentPassword = new System.Windows.Forms.TextBox();
            this.laCurrentPassword = new System.Windows.Forms.Label();
            this.btnAddPersonClose = new System.Windows.Forms.Button();
            this.btnAddPersonSave = new System.Windows.Forms.Button();
            this.ctrlUserCard1 = new DrivingLicenseProject.ctrlUserCard();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCurrentPassword)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(258, 747);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(26, 33);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 148;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(258, 704);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(26, 27);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 147;
            this.pictureBox1.TabStop = false;
            // 
            // texNewPassword
            // 
            this.texNewPassword.Location = new System.Drawing.Point(302, 709);
            this.texNewPassword.Name = "texNewPassword";
            this.texNewPassword.PasswordChar = '*';
            this.texNewPassword.Size = new System.Drawing.Size(204, 22);
            this.texNewPassword.TabIndex = 145;
            // 
            // texConfirmPassword
            // 
            this.texConfirmPassword.Location = new System.Drawing.Point(302, 753);
            this.texConfirmPassword.Name = "texConfirmPassword";
            this.texConfirmPassword.PasswordChar = '*';
            this.texConfirmPassword.Size = new System.Drawing.Size(204, 22);
            this.texConfirmPassword.TabIndex = 146;
            this.texConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.texConfirmPassword_Validating);
            // 
            // laConfirmPassword
            // 
            this.laConfirmPassword.AutoSize = true;
            this.laConfirmPassword.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laConfirmPassword.Location = new System.Drawing.Point(32, 753);
            this.laConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laConfirmPassword.Name = "laConfirmPassword";
            this.laConfirmPassword.Size = new System.Drawing.Size(209, 27);
            this.laConfirmPassword.TabIndex = 144;
            this.laConfirmPassword.Text = "Confirm Password :";
            // 
            // laPassword
            // 
            this.laPassword.AutoSize = true;
            this.laPassword.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPassword.Location = new System.Drawing.Point(69, 709);
            this.laPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laPassword.Name = "laPassword";
            this.laPassword.Size = new System.Drawing.Size(172, 27);
            this.laPassword.TabIndex = 143;
            this.laPassword.Text = "New Password :";
            // 
            // picCurrentPassword
            // 
            this.picCurrentPassword.Image = ((System.Drawing.Image)(resources.GetObject("picCurrentPassword.Image")));
            this.picCurrentPassword.Location = new System.Drawing.Point(258, 653);
            this.picCurrentPassword.Name = "picCurrentPassword";
            this.picCurrentPassword.Size = new System.Drawing.Size(26, 27);
            this.picCurrentPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCurrentPassword.TabIndex = 151;
            this.picCurrentPassword.TabStop = false;
            // 
            // texCurrentPassword
            // 
            this.texCurrentPassword.Location = new System.Drawing.Point(302, 658);
            this.texCurrentPassword.Name = "texCurrentPassword";
            this.texCurrentPassword.PasswordChar = '*';
            this.texCurrentPassword.Size = new System.Drawing.Size(204, 22);
            this.texCurrentPassword.TabIndex = 150;
            this.texCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.texCurrentPassword_Validating);
            // 
            // laCurrentPassword
            // 
            this.laCurrentPassword.AutoSize = true;
            this.laCurrentPassword.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laCurrentPassword.Location = new System.Drawing.Point(35, 658);
            this.laCurrentPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laCurrentPassword.Name = "laCurrentPassword";
            this.laCurrentPassword.Size = new System.Drawing.Size(206, 27);
            this.laCurrentPassword.TabIndex = 149;
            this.laCurrentPassword.Text = "Current Password :";
            // 
            // btnAddPersonClose
            // 
            this.btnAddPersonClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddPersonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPersonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPersonClose.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPersonClose.Image")));
            this.btnAddPersonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddPersonClose.Location = new System.Drawing.Point(1100, 752);
            this.btnAddPersonClose.Name = "btnAddPersonClose";
            this.btnAddPersonClose.Size = new System.Drawing.Size(118, 58);
            this.btnAddPersonClose.TabIndex = 153;
            this.btnAddPersonClose.Text = "Close";
            this.btnAddPersonClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddPersonClose.UseVisualStyleBackColor = true;
            this.btnAddPersonClose.Click += new System.EventHandler(this.btnAddPersonClose_Click);
            // 
            // btnAddPersonSave
            // 
            this.btnAddPersonSave.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddPersonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPersonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPersonSave.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPersonSave.Image")));
            this.btnAddPersonSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddPersonSave.Location = new System.Drawing.Point(1100, 673);
            this.btnAddPersonSave.Name = "btnAddPersonSave";
            this.btnAddPersonSave.Size = new System.Drawing.Size(118, 58);
            this.btnAddPersonSave.TabIndex = 152;
            this.btnAddPersonSave.Text = "Save";
            this.btnAddPersonSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddPersonSave.UseVisualStyleBackColor = true;
            this.btnAddPersonSave.Click += new System.EventHandler(this.btnAddPersonSave_Click);
            // 
            // ctrlUserCard1
            // 
            this.ctrlUserCard1.Location = new System.Drawing.Point(12, 12);
            this.ctrlUserCard1.Name = "ctrlUserCard1";
            this.ctrlUserCard1.Size = new System.Drawing.Size(1255, 630);
            this.ctrlUserCard1.TabIndex = 0;
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1279, 822);
            this.Controls.Add(this.btnAddPersonClose);
            this.Controls.Add(this.btnAddPersonSave);
            this.Controls.Add(this.picCurrentPassword);
            this.Controls.Add(this.texCurrentPassword);
            this.Controls.Add(this.laCurrentPassword);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.texNewPassword);
            this.Controls.Add(this.texConfirmPassword);
            this.Controls.Add(this.laConfirmPassword);
            this.Controls.Add(this.laPassword);
            this.Controls.Add(this.ctrlUserCard1);
            this.Name = "ChangePasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ChangePasswordForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCurrentPassword)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlUserCard ctrlUserCard1;
        protected System.Windows.Forms.PictureBox pictureBox3;
        protected System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox texNewPassword;
        private System.Windows.Forms.TextBox texConfirmPassword;
        private System.Windows.Forms.Label laConfirmPassword;
        private System.Windows.Forms.Label laPassword;
        protected System.Windows.Forms.PictureBox picCurrentPassword;
        private System.Windows.Forms.TextBox texCurrentPassword;
        private System.Windows.Forms.Label laCurrentPassword;
        protected System.Windows.Forms.Button btnAddPersonClose;
        protected System.Windows.Forms.Button btnAddPersonSave;
    }
}