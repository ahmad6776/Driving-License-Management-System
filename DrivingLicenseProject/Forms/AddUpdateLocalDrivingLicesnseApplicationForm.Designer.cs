namespace DrivingLicenseProject
{
    partial class AddUpdateLocalDrivingLicesnseApplicationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUpdateLocalDrivingLicesnseApplicationForm));
            this.tabCtrlAddLocalApplicationInfo = new System.Windows.Forms.TabControl();
            this.tabPersonalInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.tabApplicationInfo = new System.Windows.Forms.TabPage();
            this.comboLicenseClasses = new System.Windows.Forms.ComboBox();
            this.laCreatedByInfo = new System.Windows.Forms.Label();
            this.laApplicationFeesInfo = new System.Windows.Forms.Label();
            this.laApplicationDateInfo = new System.Windows.Forms.Label();
            this.picDate = new System.Windows.Forms.PictureBox();
            this.picCreatedBy = new System.Windows.Forms.PictureBox();
            this.laCreatedBy = new System.Windows.Forms.Label();
            this.laDIApplicationIDInfo = new System.Windows.Forms.Label();
            this.laDIApplicationID = new System.Windows.Forms.Label();
            this.laApplicationDate = new System.Windows.Forms.Label();
            this.laApplicationFees = new System.Windows.Forms.Label();
            this.laLicenseClass = new System.Windows.Forms.Label();
            this.picApplicationFees = new System.Windows.Forms.PictureBox();
            this.picLicenseclass = new System.Windows.Forms.PictureBox();
            this.picNational = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.ctrlPersonDetailsWithFilterBy1 = new DrivingLicenseProject.ctrlPersonDetailsWithFilterBy();
            this.tabCtrlAddLocalApplicationInfo.SuspendLayout();
            this.tabPersonalInfo.SuspendLayout();
            this.tabApplicationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCreatedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApplicationFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLicenseclass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNational)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCtrlAddLocalApplicationInfo
            // 
            this.tabCtrlAddLocalApplicationInfo.Controls.Add(this.tabPersonalInfo);
            this.tabCtrlAddLocalApplicationInfo.Controls.Add(this.tabApplicationInfo);
            this.tabCtrlAddLocalApplicationInfo.Location = new System.Drawing.Point(5, 12);
            this.tabCtrlAddLocalApplicationInfo.Name = "tabCtrlAddLocalApplicationInfo";
            this.tabCtrlAddLocalApplicationInfo.SelectedIndex = 0;
            this.tabCtrlAddLocalApplicationInfo.Size = new System.Drawing.Size(1231, 694);
            this.tabCtrlAddLocalApplicationInfo.TabIndex = 1;
            // 
            // tabPersonalInfo
            // 
            this.tabPersonalInfo.Controls.Add(this.btnNext);
            this.tabPersonalInfo.Controls.Add(this.ctrlPersonDetailsWithFilterBy1);
            this.tabPersonalInfo.Location = new System.Drawing.Point(4, 25);
            this.tabPersonalInfo.Name = "tabPersonalInfo";
            this.tabPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPersonalInfo.Size = new System.Drawing.Size(1223, 665);
            this.tabPersonalInfo.TabIndex = 0;
            this.tabPersonalInfo.Text = "Personal Info";
            this.tabPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Image = ((System.Drawing.Image)(resources.GetObject("btnNext.Image")));
            this.btnNext.Location = new System.Drawing.Point(1070, 602);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(102, 58);
            this.btnNext.TabIndex = 43;
            this.btnNext.Text = "Next";
            this.btnNext.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tabApplicationInfo
            // 
            this.tabApplicationInfo.Controls.Add(this.comboLicenseClasses);
            this.tabApplicationInfo.Controls.Add(this.laCreatedByInfo);
            this.tabApplicationInfo.Controls.Add(this.laApplicationFeesInfo);
            this.tabApplicationInfo.Controls.Add(this.laApplicationDateInfo);
            this.tabApplicationInfo.Controls.Add(this.picDate);
            this.tabApplicationInfo.Controls.Add(this.picCreatedBy);
            this.tabApplicationInfo.Controls.Add(this.laCreatedBy);
            this.tabApplicationInfo.Controls.Add(this.laDIApplicationIDInfo);
            this.tabApplicationInfo.Controls.Add(this.laDIApplicationID);
            this.tabApplicationInfo.Controls.Add(this.laApplicationDate);
            this.tabApplicationInfo.Controls.Add(this.laApplicationFees);
            this.tabApplicationInfo.Controls.Add(this.laLicenseClass);
            this.tabApplicationInfo.Controls.Add(this.picApplicationFees);
            this.tabApplicationInfo.Controls.Add(this.picLicenseclass);
            this.tabApplicationInfo.Controls.Add(this.picNational);
            this.tabApplicationInfo.Location = new System.Drawing.Point(4, 25);
            this.tabApplicationInfo.Name = "tabApplicationInfo";
            this.tabApplicationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabApplicationInfo.Size = new System.Drawing.Size(1223, 665);
            this.tabApplicationInfo.TabIndex = 1;
            this.tabApplicationInfo.Text = "Application Info";
            this.tabApplicationInfo.UseVisualStyleBackColor = true;
            // 
            // comboLicenseClasses
            // 
            this.comboLicenseClasses.Enabled = false;
            this.comboLicenseClasses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboLicenseClasses.FormattingEnabled = true;
            this.comboLicenseClasses.Items.AddRange(new object[] {
            "None"});
            this.comboLicenseClasses.Location = new System.Drawing.Point(332, 170);
            this.comboLicenseClasses.Name = "comboLicenseClasses";
            this.comboLicenseClasses.Size = new System.Drawing.Size(297, 28);
            this.comboLicenseClasses.TabIndex = 151;
            this.comboLicenseClasses.Text = "None";
            // 
            // laCreatedByInfo
            // 
            this.laCreatedByInfo.AutoSize = true;
            this.laCreatedByInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laCreatedByInfo.Location = new System.Drawing.Point(327, 282);
            this.laCreatedByInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laCreatedByInfo.Name = "laCreatedByInfo";
            this.laCreatedByInfo.Size = new System.Drawing.Size(43, 27);
            this.laCreatedByInfo.TabIndex = 150;
            this.laCreatedByInfo.Text = "???";
            // 
            // laApplicationFeesInfo
            // 
            this.laApplicationFeesInfo.AutoSize = true;
            this.laApplicationFeesInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laApplicationFeesInfo.Location = new System.Drawing.Point(327, 222);
            this.laApplicationFeesInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laApplicationFeesInfo.Name = "laApplicationFeesInfo";
            this.laApplicationFeesInfo.Size = new System.Drawing.Size(36, 27);
            this.laApplicationFeesInfo.TabIndex = 149;
            this.laApplicationFeesInfo.Text = "15";
            // 
            // laApplicationDateInfo
            // 
            this.laApplicationDateInfo.AutoSize = true;
            this.laApplicationDateInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laApplicationDateInfo.Location = new System.Drawing.Point(327, 114);
            this.laApplicationDateInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laApplicationDateInfo.Name = "laApplicationDateInfo";
            this.laApplicationDateInfo.Size = new System.Drawing.Size(43, 27);
            this.laApplicationDateInfo.TabIndex = 147;
            this.laApplicationDateInfo.Text = "???";
            // 
            // picDate
            // 
            this.picDate.Image = ((System.Drawing.Image)(resources.GetObject("picDate.Image")));
            this.picDate.Location = new System.Drawing.Point(255, 111);
            this.picDate.Name = "picDate";
            this.picDate.Size = new System.Drawing.Size(37, 30);
            this.picDate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDate.TabIndex = 146;
            this.picDate.TabStop = false;
            // 
            // picCreatedBy
            // 
            this.picCreatedBy.Image = ((System.Drawing.Image)(resources.GetObject("picCreatedBy.Image")));
            this.picCreatedBy.Location = new System.Drawing.Point(253, 273);
            this.picCreatedBy.Name = "picCreatedBy";
            this.picCreatedBy.Size = new System.Drawing.Size(39, 36);
            this.picCreatedBy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCreatedBy.TabIndex = 145;
            this.picCreatedBy.TabStop = false;
            // 
            // laCreatedBy
            // 
            this.laCreatedBy.AutoSize = true;
            this.laCreatedBy.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laCreatedBy.Location = new System.Drawing.Point(32, 273);
            this.laCreatedBy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laCreatedBy.Name = "laCreatedBy";
            this.laCreatedBy.Size = new System.Drawing.Size(137, 27);
            this.laCreatedBy.TabIndex = 144;
            this.laCreatedBy.Text = "Created By :";
            // 
            // laDIApplicationIDInfo
            // 
            this.laDIApplicationIDInfo.AutoSize = true;
            this.laDIApplicationIDInfo.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDIApplicationIDInfo.Location = new System.Drawing.Point(327, 55);
            this.laDIApplicationIDInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laDIApplicationIDInfo.Name = "laDIApplicationIDInfo";
            this.laDIApplicationIDInfo.Size = new System.Drawing.Size(43, 27);
            this.laDIApplicationIDInfo.TabIndex = 143;
            this.laDIApplicationIDInfo.Text = "???";
            // 
            // laDIApplicationID
            // 
            this.laDIApplicationID.AutoSize = true;
            this.laDIApplicationID.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDIApplicationID.Location = new System.Drawing.Point(35, 55);
            this.laDIApplicationID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laDIApplicationID.Name = "laDIApplicationID";
            this.laDIApplicationID.Size = new System.Drawing.Size(212, 27);
            this.laDIApplicationID.TabIndex = 132;
            this.laDIApplicationID.Text = "D.I. ApplicationID :";
            // 
            // laApplicationDate
            // 
            this.laApplicationDate.AutoSize = true;
            this.laApplicationDate.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laApplicationDate.Location = new System.Drawing.Point(35, 114);
            this.laApplicationDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laApplicationDate.Name = "laApplicationDate";
            this.laApplicationDate.Size = new System.Drawing.Size(197, 27);
            this.laApplicationDate.TabIndex = 129;
            this.laApplicationDate.Text = "Application Date :";
            // 
            // laApplicationFees
            // 
            this.laApplicationFees.AutoSize = true;
            this.laApplicationFees.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laApplicationFees.Location = new System.Drawing.Point(32, 219);
            this.laApplicationFees.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laApplicationFees.Name = "laApplicationFees";
            this.laApplicationFees.Size = new System.Drawing.Size(194, 27);
            this.laApplicationFees.TabIndex = 131;
            this.laApplicationFees.Text = "Application Fees :";
            // 
            // laLicenseClass
            // 
            this.laLicenseClass.AutoSize = true;
            this.laLicenseClass.Font = new System.Drawing.Font("Linux Libertine Display G", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laLicenseClass.Location = new System.Drawing.Point(35, 170);
            this.laLicenseClass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.laLicenseClass.Name = "laLicenseClass";
            this.laLicenseClass.Size = new System.Drawing.Size(163, 27);
            this.laLicenseClass.TabIndex = 130;
            this.laLicenseClass.Text = "License Class :";
            // 
            // picApplicationFees
            // 
            this.picApplicationFees.Image = ((System.Drawing.Image)(resources.GetObject("picApplicationFees.Image")));
            this.picApplicationFees.Location = new System.Drawing.Point(254, 213);
            this.picApplicationFees.Name = "picApplicationFees";
            this.picApplicationFees.Size = new System.Drawing.Size(37, 36);
            this.picApplicationFees.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picApplicationFees.TabIndex = 142;
            this.picApplicationFees.TabStop = false;
            // 
            // picLicenseclass
            // 
            this.picLicenseclass.Image = ((System.Drawing.Image)(resources.GetObject("picLicenseclass.Image")));
            this.picLicenseclass.Location = new System.Drawing.Point(254, 165);
            this.picLicenseclass.Name = "picLicenseclass";
            this.picLicenseclass.Size = new System.Drawing.Size(38, 32);
            this.picLicenseclass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLicenseclass.TabIndex = 140;
            this.picLicenseclass.TabStop = false;
            // 
            // picNational
            // 
            this.picNational.Image = ((System.Drawing.Image)(resources.GetObject("picNational.Image")));
            this.picNational.Location = new System.Drawing.Point(254, 47);
            this.picNational.Name = "picNational";
            this.picNational.Size = new System.Drawing.Size(38, 35);
            this.picNational.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picNational.TabIndex = 138;
            this.picNational.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(990, 712);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 44;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnAddPersonClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(1114, 712);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 58);
            this.btnSave.TabIndex = 43;
            this.btnSave.Text = "Save";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ctrlPersonDetailsWithFilterBy1
            // 
            this.ctrlPersonDetailsWithFilterBy1.EditTextFilterByText = "";
            this.ctrlPersonDetailsWithFilterBy1.Location = new System.Drawing.Point(6, 6);
            this.ctrlPersonDetailsWithFilterBy1.Name = "ctrlPersonDetailsWithFilterBy1";
            this.ctrlPersonDetailsWithFilterBy1.Size = new System.Drawing.Size(1211, 590);
            this.ctrlPersonDetailsWithFilterBy1.TabIndex = 0;
            // 
            // AddUpdateLocalDrivingLicesnseApplicationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 782);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabCtrlAddLocalApplicationInfo);
            this.Name = "AddUpdateLocalDrivingLicesnseApplicationForm";
            this.Text = "AddUpdateLocalDrivingLicesnseApplicationForm";
            this.Load += new System.EventHandler(this.AddUpdateLocalDrivingLicesnseApplicationForm_Load);
            this.tabCtrlAddLocalApplicationInfo.ResumeLayout(false);
            this.tabPersonalInfo.ResumeLayout(false);
            this.tabApplicationInfo.ResumeLayout(false);
            this.tabApplicationInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCreatedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApplicationFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLicenseclass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNational)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabCtrlAddLocalApplicationInfo;
        private System.Windows.Forms.TabPage tabPersonalInfo;
        protected System.Windows.Forms.Button btnNext;
        private ctrlPersonDetailsWithFilterBy ctrlPersonDetailsWithFilterBy1;
        private System.Windows.Forms.TabPage tabApplicationInfo;
        private System.Windows.Forms.Label laDIApplicationIDInfo;
        private System.Windows.Forms.Label laDIApplicationID;
        private System.Windows.Forms.Label laApplicationDate;
        private System.Windows.Forms.Label laApplicationFees;
        private System.Windows.Forms.Label laLicenseClass;
        protected System.Windows.Forms.PictureBox picApplicationFees;
        protected System.Windows.Forms.PictureBox picLicenseclass;
        protected System.Windows.Forms.PictureBox picNational;
        protected System.Windows.Forms.Button btnClose;
        protected System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label laCreatedBy;
        protected System.Windows.Forms.PictureBox picCreatedBy;
        protected System.Windows.Forms.PictureBox picDate;
        private System.Windows.Forms.Label laCreatedByInfo;
        private System.Windows.Forms.Label laApplicationFeesInfo;
        private System.Windows.Forms.Label laApplicationDateInfo;
        protected System.Windows.Forms.ComboBox comboLicenseClasses;
    }
}