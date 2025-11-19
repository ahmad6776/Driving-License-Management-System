namespace DrivingLicenseProject
{
    partial class AddUserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUserForm));
            this.tabCtrlAddUserInfo = new System.Windows.Forms.TabControl();
            this.tabPersonalInfo = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.ctrlPersonDetailsWithFilterBy1 = new DrivingLicenseProject.ctrlPersonDetailsWithFilterBy();
            this.tabLoginInfo = new System.Windows.Forms.TabPage();
            this.laUserIDInfo = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picName = new System.Windows.Forms.PictureBox();
            this.picNational = new System.Windows.Forms.PictureBox();
            this.checkIsActive = new System.Windows.Forms.CheckBox();
            this.texUserName = new System.Windows.Forms.TextBox();
            this.texPassword = new System.Windows.Forms.TextBox();
            this.texConfirmPassword = new System.Windows.Forms.TextBox();
            this.laUserID = new System.Windows.Forms.Label();
            this.laUserName = new System.Windows.Forms.Label();
            this.laConfirmPassword = new System.Windows.Forms.Label();
            this.laPassword = new System.Windows.Forms.Label();
            this.btnAddPersonClose = new System.Windows.Forms.Button();
            this.btnAddPersonSave = new System.Windows.Forms.Button();
            this.tabCtrlAddUserInfo.SuspendLayout();
            this.tabPersonalInfo.SuspendLayout();
            this.tabLoginInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNational)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCtrlAddUserInfo
            // 
            this.tabCtrlAddUserInfo.Controls.Add(this.tabPersonalInfo);
            this.tabCtrlAddUserInfo.Controls.Add(this.tabLoginInfo);
            this.tabCtrlAddUserInfo.Location = new System.Drawing.Point(9, 12);
            this.tabCtrlAddUserInfo.Name = "tabCtrlAddUserInfo";
            this.tabCtrlAddUserInfo.SelectedIndex = 0;
            this.tabCtrlAddUserInfo.Size = new System.Drawing.Size(1231, 694);
            this.tabCtrlAddUserInfo.TabIndex = 0;
            // 
            // tabPersonalInfo
            // 
            this.tabPersonalInfo.Controls.Add(this.button1);
            this.tabPersonalInfo.Controls.Add(this.ctrlPersonDetailsWithFilterBy1);
            this.tabPersonalInfo.Location = new System.Drawing.Point(4, 25);
            this.tabPersonalInfo.Name = "tabPersonalInfo";
            this.tabPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPersonalInfo.Size = new System.Drawing.Size(1223, 665);
            this.tabPersonalInfo.TabIndex = 0;
            this.tabPersonalInfo.Text = "Personal Info";
            this.tabPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(1070, 602);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 58);
            this.button1.TabIndex = 43;
            this.button1.Text = "Next";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ctrlPersonDetailsWithFilterBy1
            // 
            this.ctrlPersonDetailsWithFilterBy1.EditTextFilterByText = "";
            this.ctrlPersonDetailsWithFilterBy1.Location = new System.Drawing.Point(6, 6);
            this.ctrlPersonDetailsWithFilterBy1.Name = "ctrlPersonDetailsWithFilterBy1";
            this.ctrlPersonDetailsWithFilterBy1.Size = new System.Drawing.Size(1211, 590);
            this.ctrlPersonDetailsWithFilterBy1.TabIndex = 0;
            // 
            // tabLoginInfo
            // 
            this.tabLoginInfo.Controls.Add(this.laUserIDInfo);
            this.tabLoginInfo.Controls.Add(this.pictureBox3);
            this.tabLoginInfo.Controls.Add(this.pictureBox1);
            this.tabLoginInfo.Controls.Add(this.picName);
            this.tabLoginInfo.Controls.Add(this.picNational);
            this.tabLoginInfo.Controls.Add(this.checkIsActive);
            this.tabLoginInfo.Controls.Add(this.texUserName);
            this.tabLoginInfo.Controls.Add(this.texPassword);
            this.tabLoginInfo.Controls.Add(this.texConfirmPassword);
            this.tabLoginInfo.Controls.Add(this.laUserID);
            this.tabLoginInfo.Controls.Add(this.laUserName);
            this.tabLoginInfo.Controls.Add(this.laConfirmPassword);
            this.tabLoginInfo.Controls.Add(this.laPassword);
            this.tabLoginInfo.Location = new System.Drawing.Point(4, 25);
            this.tabLoginInfo.Name = "tabLoginInfo";
            this.tabLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabLoginInfo.Size = new System.Drawing.Size(1223, 665);
            this.tabLoginInfo.TabIndex = 1;
            this.tabLoginInfo.Text = "Login Info";
            this.tabLoginInfo.UseVisualStyleBackColor = true;
            // 
            // laUserIDInfo
            // 
            this.laUserIDInfo.AutoSize = true;
            this.laUserIDInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserIDInfo.Location = new System.Drawing.Point(306, 55);
            this.laUserIDInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserIDInfo.Name = "laUserIDInfo";
            this.laUserIDInfo.Size = new System.Drawing.Size(43, 27);
            this.laUserIDInfo.TabIndex = 143;
            this.laUserIDInfo.Text = "???";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(261, 213);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(26, 33);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 142;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(261, 165);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(26, 27);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 140;
            this.pictureBox1.TabStop = false;
            // 
            // picName
            // 
            this.picName.Image = ((System.Drawing.Image)(resources.GetObject("picName.Image")));
            this.picName.Location = new System.Drawing.Point(255, 114);
            this.picName.Name = "picName";
            this.picName.Size = new System.Drawing.Size(41, 30);
            this.picName.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picName.TabIndex = 139;
            this.picName.TabStop = false;
            // 
            // picNational
            // 
            this.picNational.Image = ((System.Drawing.Image)(resources.GetObject("picNational.Image")));
            this.picNational.Location = new System.Drawing.Point(251, 50);
            this.picNational.Name = "picNational";
            this.picNational.Size = new System.Drawing.Size(48, 32);
            this.picNational.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picNational.TabIndex = 138;
            this.picNational.TabStop = false;
            // 
            // checkIsActive
            // 
            this.checkIsActive.AutoSize = true;
            this.checkIsActive.Enabled = false;
            this.checkIsActive.Font = new System.Drawing.Font("Andalus", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkIsActive.Location = new System.Drawing.Point(251, 264);
            this.checkIsActive.Name = "checkIsActive";
            this.checkIsActive.Size = new System.Drawing.Size(125, 40);
            this.checkIsActive.TabIndex = 137;
            this.checkIsActive.Text = "Is Active";
            this.checkIsActive.UseVisualStyleBackColor = true;
            // 
            // texUserName
            // 
            this.texUserName.Enabled = false;
            this.texUserName.Location = new System.Drawing.Point(305, 114);
            this.texUserName.Name = "texUserName";
            this.texUserName.Size = new System.Drawing.Size(204, 22);
            this.texUserName.TabIndex = 134;
            this.texUserName.Validating += new System.ComponentModel.CancelEventHandler(this.texUserName_Validating);
            // 
            // texPassword
            // 
            this.texPassword.Enabled = false;
            this.texPassword.Location = new System.Drawing.Point(305, 170);
            this.texPassword.Name = "texPassword";
            this.texPassword.PasswordChar = '*';
            this.texPassword.Size = new System.Drawing.Size(204, 22);
            this.texPassword.TabIndex = 135;
            this.texPassword.Validating += new System.ComponentModel.CancelEventHandler(this.texPassword_Validating);
            // 
            // texConfirmPassword
            // 
            this.texConfirmPassword.Enabled = false;
            this.texConfirmPassword.Location = new System.Drawing.Point(305, 219);
            this.texConfirmPassword.Name = "texConfirmPassword";
            this.texConfirmPassword.PasswordChar = '*';
            this.texConfirmPassword.Size = new System.Drawing.Size(204, 22);
            this.texConfirmPassword.TabIndex = 136;
            this.texConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.texConfirmPassword_Validating);
            // 
            // laUserID
            // 
            this.laUserID.AutoSize = true;
            this.laUserID.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserID.Location = new System.Drawing.Point(146, 50);
            this.laUserID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserID.Name = "laUserID";
            this.laUserID.Size = new System.Drawing.Size(98, 27);
            this.laUserID.TabIndex = 132;
            this.laUserID.Text = "UserID :";
            // 
            // laUserName
            // 
            this.laUserName.AutoSize = true;
            this.laUserName.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserName.Location = new System.Drawing.Point(114, 114);
            this.laUserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserName.Name = "laUserName";
            this.laUserName.Size = new System.Drawing.Size(130, 27);
            this.laUserName.TabIndex = 129;
            this.laUserName.Text = "UserName :";
            // 
            // laConfirmPassword
            // 
            this.laConfirmPassword.AutoSize = true;
            this.laConfirmPassword.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laConfirmPassword.Location = new System.Drawing.Point(35, 219);
            this.laConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laConfirmPassword.Name = "laConfirmPassword";
            this.laConfirmPassword.Size = new System.Drawing.Size(209, 27);
            this.laConfirmPassword.TabIndex = 131;
            this.laConfirmPassword.Text = "Confirm Password :";
            // 
            // laPassword
            // 
            this.laPassword.AutoSize = true;
            this.laPassword.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPassword.Location = new System.Drawing.Point(124, 170);
            this.laPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laPassword.Name = "laPassword";
            this.laPassword.Size = new System.Drawing.Size(120, 27);
            this.laPassword.TabIndex = 130;
            this.laPassword.Text = "Password :";
            // 
            // btnAddPersonClose
            // 
            this.btnAddPersonClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddPersonClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPersonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPersonClose.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPersonClose.Image")));
            this.btnAddPersonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddPersonClose.Location = new System.Drawing.Point(994, 712);
            this.btnAddPersonClose.Name = "btnAddPersonClose";
            this.btnAddPersonClose.Size = new System.Drawing.Size(118, 58);
            this.btnAddPersonClose.TabIndex = 42;
            this.btnAddPersonClose.Text = "Close";
            this.btnAddPersonClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddPersonClose.UseVisualStyleBackColor = true;
            this.btnAddPersonClose.Click += new System.EventHandler(this.btnAddPersonClose_Click);
            // 
            // btnAddPersonSave
            // 
            this.btnAddPersonSave.Enabled = false;
            this.btnAddPersonSave.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddPersonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPersonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPersonSave.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPersonSave.Image")));
            this.btnAddPersonSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddPersonSave.Location = new System.Drawing.Point(1118, 712);
            this.btnAddPersonSave.Name = "btnAddPersonSave";
            this.btnAddPersonSave.Size = new System.Drawing.Size(118, 58);
            this.btnAddPersonSave.TabIndex = 41;
            this.btnAddPersonSave.Text = "Save";
            this.btnAddPersonSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddPersonSave.UseVisualStyleBackColor = true;
            this.btnAddPersonSave.Click += new System.EventHandler(this.btnAddPersonSave_Click);
            // 
            // AddUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 782);
            this.Controls.Add(this.btnAddPersonClose);
            this.Controls.Add(this.btnAddPersonSave);
            this.Controls.Add(this.tabCtrlAddUserInfo);
            this.Name = "AddUserForm";
            this.Text = "AddUserForm";
            this.tabCtrlAddUserInfo.ResumeLayout(false);
            this.tabPersonalInfo.ResumeLayout(false);
            this.tabLoginInfo.ResumeLayout(false);
            this.tabLoginInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNational)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabCtrlAddUserInfo;
        private System.Windows.Forms.TabPage tabPersonalInfo;
        private ctrlPersonDetailsWithFilterBy ctrlPersonDetailsWithFilterBy1;
        private System.Windows.Forms.TabPage tabLoginInfo;
        protected System.Windows.Forms.Button btnAddPersonClose;
        protected System.Windows.Forms.Button btnAddPersonSave;
        protected System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label laUserID;
        private System.Windows.Forms.Label laUserName;
        private System.Windows.Forms.Label laConfirmPassword;
        private System.Windows.Forms.Label laPassword;
        private System.Windows.Forms.CheckBox checkIsActive;
        private System.Windows.Forms.TextBox texUserName;
        private System.Windows.Forms.TextBox texPassword;
        private System.Windows.Forms.TextBox texConfirmPassword;
        protected System.Windows.Forms.PictureBox picNational;
        protected System.Windows.Forms.PictureBox picName;
        protected System.Windows.Forms.PictureBox pictureBox3;
        protected System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label laUserIDInfo;
    }
}