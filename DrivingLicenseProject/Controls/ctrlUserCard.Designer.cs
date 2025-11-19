namespace DrivingLicenseProject
{
    partial class ctrlUserCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlUserCard));
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.laIsActiveInfo = new System.Windows.Forms.Label();
            this.laIsActive = new System.Windows.Forms.Label();
            this.laUserNameInfo = new System.Windows.Forms.Label();
            this.laUserName = new System.Windows.Forms.Label();
            this.laUserIDInfo = new System.Windows.Forms.Label();
            this.laUserID = new System.Windows.Forms.Label();
            this.ctrlPersonDetailsControl1 = new DrivingLicenseProject.Controls.ctrlPersonDetailsControl();
            this.gbFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.laIsActive);
            this.gbFilters.Controls.Add(this.laUserNameInfo);
            this.gbFilters.Controls.Add(this.laUserName);
            this.gbFilters.Controls.Add(this.laUserIDInfo);
            this.gbFilters.Controls.Add(this.laUserID);
            this.gbFilters.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFilters.Location = new System.Drawing.Point(12, 480);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new System.Drawing.Size(1220, 127);
            this.gbFilters.TabIndex = 2;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Login Information";
            // 
            // laIsActiveInfo
            // 
            this.laIsActiveInfo.AutoSize = true;
            this.laIsActiveInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laIsActiveInfo.Location = new System.Drawing.Point(1009, 531);
            this.laIsActiveInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laIsActiveInfo.Name = "laIsActiveInfo";
            this.laIsActiveInfo.Size = new System.Drawing.Size(43, 27);
            this.laIsActiveInfo.TabIndex = 149;
            this.laIsActiveInfo.Text = "???";
            // 
            // laIsActive
            // 
            this.laIsActive.AutoSize = true;
            this.laIsActive.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laIsActive.Location = new System.Drawing.Point(872, 50);
            this.laIsActive.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laIsActive.Name = "laIsActive";
            this.laIsActive.Size = new System.Drawing.Size(117, 27);
            this.laIsActive.TabIndex = 148;
            this.laIsActive.Text = "Is Active :";
            // 
            // laUserNameInfo
            // 
            this.laUserNameInfo.AutoSize = true;
            this.laUserNameInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserNameInfo.Location = new System.Drawing.Point(637, 51);
            this.laUserNameInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserNameInfo.Name = "laUserNameInfo";
            this.laUserNameInfo.Size = new System.Drawing.Size(43, 27);
            this.laUserNameInfo.TabIndex = 147;
            this.laUserNameInfo.Text = "???";
            // 
            // laUserName
            // 
            this.laUserName.AutoSize = true;
            this.laUserName.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserName.Location = new System.Drawing.Point(499, 51);
            this.laUserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserName.Name = "laUserName";
            this.laUserName.Size = new System.Drawing.Size(130, 27);
            this.laUserName.TabIndex = 146;
            this.laUserName.Text = "UserName :";
            // 
            // laUserIDInfo
            // 
            this.laUserIDInfo.AutoSize = true;
            this.laUserIDInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserIDInfo.Location = new System.Drawing.Point(272, 51);
            this.laUserIDInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserIDInfo.Name = "laUserIDInfo";
            this.laUserIDInfo.Size = new System.Drawing.Size(43, 27);
            this.laUserIDInfo.TabIndex = 145;
            this.laUserIDInfo.Text = "???";
            // 
            // laUserID
            // 
            this.laUserID.AutoSize = true;
            this.laUserID.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUserID.Location = new System.Drawing.Point(166, 50);
            this.laUserID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laUserID.Name = "laUserID";
            this.laUserID.Size = new System.Drawing.Size(98, 27);
            this.laUserID.TabIndex = 144;
            this.laUserID.Text = "UserID :";
            // 
            // ctrlPersonDetailsControl1
            // 
            this.ctrlPersonDetailsControl1.EditAddress = "[????]";
            this.ctrlPersonDetailsControl1.EditDateOfBirth = "[????]";
            this.ctrlPersonDetailsControl1.EditEmail = "[????]";
            this.ctrlPersonDetailsControl1.EditFullName = "[????]";
            this.ctrlPersonDetailsControl1.EditGendor = "[????]";
            this.ctrlPersonDetailsControl1.EditImage = ((System.Drawing.Image)(resources.GetObject("ctrlPersonDetailsControl1.EditImage")));
            this.ctrlPersonDetailsControl1.EditNationalCountryName = "[????]";
            this.ctrlPersonDetailsControl1.EditNationalNo = "[????]";
            this.ctrlPersonDetailsControl1.EditPersonID = "-1";
            this.ctrlPersonDetailsControl1.EditPhone = "[????]";
            this.ctrlPersonDetailsControl1.Location = new System.Drawing.Point(12, 13);
            this.ctrlPersonDetailsControl1.Name = "ctrlPersonDetailsControl1";
            this.ctrlPersonDetailsControl1.Size = new System.Drawing.Size(1215, 477);
            this.ctrlPersonDetailsControl1.TabIndex = 0;
            // 
            // ctrlUserCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.laIsActiveInfo);
            this.Controls.Add(this.gbFilters);
            this.Controls.Add(this.ctrlPersonDetailsControl1);
            this.Name = "ctrlUserCard";
            this.Size = new System.Drawing.Size(1278, 636);
            this.gbFilters.ResumeLayout(false);
            this.gbFilters.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlPersonDetailsControl ctrlPersonDetailsControl1;
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.Label laUserIDInfo;
        private System.Windows.Forms.Label laUserID;
        private System.Windows.Forms.Label laUserName;
        private System.Windows.Forms.Label laIsActiveInfo;
        private System.Windows.Forms.Label laIsActive;
        private System.Windows.Forms.Label laUserNameInfo;
    }
}
