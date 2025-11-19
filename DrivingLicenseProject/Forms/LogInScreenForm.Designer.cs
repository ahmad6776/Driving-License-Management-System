namespace DrivingLicenseProject
{
    partial class LogInScreenForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogInScreenForm));
            this.texUserName = new Syncfusion.Windows.Forms.Tools.TextBoxExt();
            this.texPassword = new Syncfusion.Windows.Forms.Tools.TextBoxExt();
            this.laUserName = new System.Windows.Forms.Label();
            this.laPassword = new System.Windows.Forms.Label();
            this.checkRememberMe = new System.Windows.Forms.CheckBox();
            this.btnLogIn = new System.Windows.Forms.Button();
            this.laLogIntoYourAccount = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.texUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.texPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // texUserName
            // 
            this.texUserName.BeforeTouchSize = new System.Drawing.Size(204, 22);
            this.texUserName.Location = new System.Drawing.Point(598, 245);
            this.texUserName.Name = "texUserName";
            this.texUserName.Size = new System.Drawing.Size(204, 22);
            this.texUserName.TabIndex = 19;
            // 
            // texPassword
            // 
            this.texPassword.BeforeTouchSize = new System.Drawing.Size(204, 22);
            this.texPassword.Location = new System.Drawing.Point(598, 287);
            this.texPassword.Name = "texPassword";
            this.texPassword.Size = new System.Drawing.Size(204, 22);
            this.texPassword.TabIndex = 20;
            // 
            // laUserName
            // 
            this.laUserName.AutoSize = true;
            this.laUserName.Font = new System.Drawing.Font("Noto Sans", 12F);
            this.laUserName.Location = new System.Drawing.Point(475, 240);
            this.laUserName.Name = "laUserName";
            this.laUserName.Size = new System.Drawing.Size(117, 27);
            this.laUserName.TabIndex = 21;
            this.laUserName.Text = "UserName:";
            // 
            // laPassword
            // 
            this.laPassword.AutoSize = true;
            this.laPassword.Font = new System.Drawing.Font("Noto Sans", 12F);
            this.laPassword.Location = new System.Drawing.Point(475, 282);
            this.laPassword.Name = "laPassword";
            this.laPassword.Size = new System.Drawing.Size(108, 27);
            this.laPassword.TabIndex = 22;
            this.laPassword.Text = "Password:";
            // 
            // checkRememberMe
            // 
            this.checkRememberMe.AutoSize = true;
            this.checkRememberMe.Location = new System.Drawing.Point(598, 331);
            this.checkRememberMe.Name = "checkRememberMe";
            this.checkRememberMe.Size = new System.Drawing.Size(119, 20);
            this.checkRememberMe.TabIndex = 25;
            this.checkRememberMe.Text = "Remember Me";
            this.checkRememberMe.UseVisualStyleBackColor = true;
            // 
            // btnLogIn
            // 
            this.btnLogIn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLogIn.FlatAppearance.BorderSize = 0;
            this.btnLogIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogIn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnLogIn.Location = new System.Drawing.Point(708, 407);
            this.btnLogIn.Name = "btnLogIn";
            this.btnLogIn.Size = new System.Drawing.Size(94, 37);
            this.btnLogIn.TabIndex = 26;
            this.btnLogIn.Text = "LogIn";
            this.btnLogIn.UseVisualStyleBackColor = true;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            // 
            // laLogIntoYourAccount
            // 
            this.laLogIntoYourAccount.AutoSize = true;
            this.laLogIntoYourAccount.Font = new System.Drawing.Font("Noto Sans", 18F);
            this.laLogIntoYourAccount.Location = new System.Drawing.Point(476, 9);
            this.laLogIntoYourAccount.Name = "laLogIntoYourAccount";
            this.laLogIntoYourAccount.Size = new System.Drawing.Size(326, 41);
            this.laLogIntoYourAccount.TabIndex = 27;
            this.laLogIntoYourAccount.Text = "Login to your account";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-4, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(348, 607);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(1117, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(36, 37);
            this.btnClose.TabIndex = 29;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.button1_Click);
            // 
            // LogInScreenForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1159, 601);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.laLogIntoYourAccount);
            this.Controls.Add(this.btnLogIn);
            this.Controls.Add(this.checkRememberMe);
            this.Controls.Add(this.laPassword);
            this.Controls.Add(this.laUserName);
            this.Controls.Add(this.texPassword);
            this.Controls.Add(this.texUserName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LogInScreenForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LogInScreenForm";
            this.Load += new System.EventHandler(this.LogInScreenForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.texUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.texPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected Syncfusion.Windows.Forms.Tools.TextBoxExt texUserName;
        protected Syncfusion.Windows.Forms.Tools.TextBoxExt texPassword;
        private System.Windows.Forms.Label laUserName;
        private System.Windows.Forms.Label laPassword;
        private System.Windows.Forms.CheckBox checkRememberMe;
        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Label laLogIntoYourAccount;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnClose;
    }
}