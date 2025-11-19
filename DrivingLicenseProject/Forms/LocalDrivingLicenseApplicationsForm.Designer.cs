namespace DrivingLicenseProject
{
    partial class LocalDrivingLicenseApplicationsForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LocalDrivingLicenseApplicationsForm));
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.GridViewLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.laFilterBy = new System.Windows.Forms.Label();
            this.comboManagePeople = new System.Windows.Forms.ComboBox();
            this.laLocalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxLocalDrivingLicenseApplications = new System.Windows.Forms.ComboBox();
            this.contextMenuStripManageApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showDeteailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SechduleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.visionTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.IssueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowPersonLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddLocalLicense = new System.Windows.Forms.Button();
            this.PicLocalDrivingLicenseApplications = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewLocalDrivingLicenseApplications)).BeginInit();
            this.contextMenuStripManageApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(359, 445);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 22);
            this.texFilterBy.TabIndex = 20;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown_1);
            // 
            // GridViewLocalDrivingLicenseApplications
            // 
            this.GridViewLocalDrivingLicenseApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewLocalDrivingLicenseApplications.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewLocalDrivingLicenseApplications.Location = new System.Drawing.Point(28, 474);
            this.GridViewLocalDrivingLicenseApplications.Name = "GridViewLocalDrivingLicenseApplications";
            this.GridViewLocalDrivingLicenseApplications.RowHeadersWidth = 51;
            this.GridViewLocalDrivingLicenseApplications.RowTemplate.Height = 24;
            this.GridViewLocalDrivingLicenseApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewLocalDrivingLicenseApplications.Size = new System.Drawing.Size(1865, 431);
            this.GridViewLocalDrivingLicenseApplications.TabIndex = 19;
            // 
            // laFilterBy
            // 
            this.laFilterBy.AutoSize = true;
            this.laFilterBy.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFilterBy.Location = new System.Drawing.Point(-535, 224);
            this.laFilterBy.Name = "laFilterBy";
            this.laFilterBy.Size = new System.Drawing.Size(82, 29);
            this.laFilterBy.TabIndex = 18;
            this.laFilterBy.Text = "Filter By";
            // 
            // comboManagePeople
            // 
            this.comboManagePeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboManagePeople.FormattingEnabled = true;
            this.comboManagePeople.Items.AddRange(new object[] {
            "None",
            "Person ID",
            "National No",
            "First Name",
            "Second Name",
            "Third Name",
            "Last Name",
            "Nationality",
            "Gendor",
            "Phone",
            "Email"});
            this.comboManagePeople.Location = new System.Drawing.Point(-445, 227);
            this.comboManagePeople.Name = "comboManagePeople";
            this.comboManagePeople.Size = new System.Drawing.Size(239, 28);
            this.comboManagePeople.TabIndex = 17;
            this.comboManagePeople.Text = "None";
            // 
            // laLocalDrivingLicenseApplications
            // 
            this.laLocalDrivingLicenseApplications.AutoSize = true;
            this.laLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laLocalDrivingLicenseApplications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laLocalDrivingLicenseApplications.Location = new System.Drawing.Point(724, 321);
            this.laLocalDrivingLicenseApplications.Name = "laLocalDrivingLicenseApplications";
            this.laLocalDrivingLicenseApplications.Size = new System.Drawing.Size(487, 83);
            this.laLocalDrivingLicenseApplications.TabIndex = 15;
            this.laLocalDrivingLicenseApplications.Text = "Local Driving License Applications";
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(136, 911);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 23;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(22, 909);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 22;
            this.laRecords.Text = "# Records :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 439);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 29);
            this.label1.TabIndex = 25;
            this.label1.Text = "Filter By";
            // 
            // comboBoxLocalDrivingLicenseApplications
            // 
            this.comboBoxLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxLocalDrivingLicenseApplications.FormattingEnabled = true;
            this.comboBoxLocalDrivingLicenseApplications.Items.AddRange(new object[] {
            "None",
            "L.D.L. AppID",
            "National No",
            "Full Name",
            "Status"});
            this.comboBoxLocalDrivingLicenseApplications.Location = new System.Drawing.Point(114, 442);
            this.comboBoxLocalDrivingLicenseApplications.Name = "comboBoxLocalDrivingLicenseApplications";
            this.comboBoxLocalDrivingLicenseApplications.Size = new System.Drawing.Size(239, 28);
            this.comboBoxLocalDrivingLicenseApplications.TabIndex = 24;
            this.comboBoxLocalDrivingLicenseApplications.Text = "None";
            this.comboBoxLocalDrivingLicenseApplications.SelectedIndexChanged += new System.EventHandler(this.comboBoxLocalDrivingLicenseApplications_SelectedIndexChanged);
            // 
            // contextMenuStripManageApplications
            // 
            this.contextMenuStripManageApplications.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripManageApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showDeteailsToolStripMenuItem,
            this.editToolStripMenuItem,
            this.SechduleToolStripMenuItem,
            this.CancelToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.IssueToolStripMenuItem,
            this.showLicenseToolStripMenuItem,
            this.ShowPersonLicenseToolStripMenuItem});
            this.contextMenuStripManageApplications.Name = "contextMenuStrip1";
            this.contextMenuStripManageApplications.Size = new System.Drawing.Size(269, 240);
            this.contextMenuStripManageApplications.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStripManageApplications_Opening);
            // 
            // showDeteailsToolStripMenuItem
            // 
            this.showDeteailsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showDeteailsToolStripMenuItem.Image")));
            this.showDeteailsToolStripMenuItem.Name = "showDeteailsToolStripMenuItem";
            this.showDeteailsToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.showDeteailsToolStripMenuItem.Text = "Show Application Details";
            this.showDeteailsToolStripMenuItem.Click += new System.EventHandler(this.showDeteailsToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editToolStripMenuItem.Image")));
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.editToolStripMenuItem.Text = "Edit Application";
            // 
            // SechduleToolStripMenuItem
            // 
            this.SechduleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.visionTestToolStripMenuItem,
            this.scheduleWrittenTestToolStripMenuItem,
            this.scheduleStreetTestToolStripMenuItem});
            this.SechduleToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("SechduleToolStripMenuItem.Image")));
            this.SechduleToolStripMenuItem.Name = "SechduleToolStripMenuItem";
            this.SechduleToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.SechduleToolStripMenuItem.Text = "Sechdule Tests";
            // 
            // visionTestToolStripMenuItem
            // 
            this.visionTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("visionTestToolStripMenuItem.Image")));
            this.visionTestToolStripMenuItem.Name = "visionTestToolStripMenuItem";
            this.visionTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.visionTestToolStripMenuItem.Text = "Schedule Vision Test";
            this.visionTestToolStripMenuItem.Click += new System.EventHandler(this.visionTestToolStripMenuItem_Click);
            // 
            // scheduleWrittenTestToolStripMenuItem
            // 
            this.scheduleWrittenTestToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_papers_48;
            this.scheduleWrittenTestToolStripMenuItem.Name = "scheduleWrittenTestToolStripMenuItem";
            this.scheduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            this.scheduleWrittenTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleWrittenTestToolStripMenuItem_Click);
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            this.scheduleStreetTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("scheduleStreetTestToolStripMenuItem.Image")));
            this.scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            this.scheduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            this.scheduleStreetTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleStreetTestToolStripMenuItem_Click);
            // 
            // CancelToolStripMenuItem
            // 
            this.CancelToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("CancelToolStripMenuItem.Image")));
            this.CancelToolStripMenuItem.Name = "CancelToolStripMenuItem";
            this.CancelToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.CancelToolStripMenuItem.Text = "Cancel Application";
            this.CancelToolStripMenuItem.Click += new System.EventHandler(this.CancelToolStripMenuItem_Click);
            // 
            // IssueToolStripMenuItem
            // 
            this.IssueToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("IssueToolStripMenuItem.Image")));
            this.IssueToolStripMenuItem.Name = "IssueToolStripMenuItem";
            this.IssueToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.IssueToolStripMenuItem.Text = "Issue Driving License";
            this.IssueToolStripMenuItem.Click += new System.EventHandler(this.IssueToolStripMenuItem_Click);
            // 
            // showLicenseToolStripMenuItem
            // 
            this.showLicenseToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_new_contact_48;
            this.showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            this.showLicenseToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.showLicenseToolStripMenuItem.Text = "Show License";
            this.showLicenseToolStripMenuItem.Click += new System.EventHandler(this.showLicenseToolStripMenuItem_Click);
            // 
            // ShowPersonLicenseToolStripMenuItem
            // 
            this.ShowPersonLicenseToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_username_48;
            this.ShowPersonLicenseToolStripMenuItem.Name = "ShowPersonLicenseToolStripMenuItem";
            this.ShowPersonLicenseToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.ShowPersonLicenseToolStripMenuItem.Text = "Show Person License History";
            this.ShowPersonLicenseToolStripMenuItem.Click += new System.EventHandler(this.ShowPersonLicenseToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.deleteToolStripMenuItem.Text = "Delete Application";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1775, 911);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddLocalLicense
            // 
            this.btnAddLocalLicense.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddLocalLicense.FlatAppearance.BorderSize = 3;
            this.btnAddLocalLicense.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddLocalLicense.Image = ((System.Drawing.Image)(resources.GetObject("btnAddLocalLicense.Image")));
            this.btnAddLocalLicense.Location = new System.Drawing.Point(1811, 383);
            this.btnAddLocalLicense.Name = "btnAddLocalLicense";
            this.btnAddLocalLicense.Size = new System.Drawing.Size(82, 82);
            this.btnAddLocalLicense.TabIndex = 16;
            this.btnAddLocalLicense.UseVisualStyleBackColor = true;
            this.btnAddLocalLicense.Click += new System.EventHandler(this.btnAddLocalLicense_Click);
            // 
            // PicLocalDrivingLicenseApplications
            // 
            this.PicLocalDrivingLicenseApplications.Image = ((System.Drawing.Image)(resources.GetObject("PicLocalDrivingLicenseApplications.Image")));
            this.PicLocalDrivingLicenseApplications.Location = new System.Drawing.Point(809, 52);
            this.PicLocalDrivingLicenseApplications.Name = "PicLocalDrivingLicenseApplications";
            this.PicLocalDrivingLicenseApplications.Size = new System.Drawing.Size(306, 266);
            this.PicLocalDrivingLicenseApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLocalDrivingLicenseApplications.TabIndex = 14;
            this.PicLocalDrivingLicenseApplications.TabStop = false;
            // 
            // LocalDrivingLicenseApplicationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 981);
            this.ContextMenuStrip = this.contextMenuStripManageApplications;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxLocalDrivingLicenseApplications);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.texFilterBy);
            this.Controls.Add(this.GridViewLocalDrivingLicenseApplications);
            this.Controls.Add(this.laFilterBy);
            this.Controls.Add(this.comboManagePeople);
            this.Controls.Add(this.btnAddLocalLicense);
            this.Controls.Add(this.laLocalDrivingLicenseApplications);
            this.Controls.Add(this.PicLocalDrivingLicenseApplications);
            this.Name = "LocalDrivingLicenseApplicationsForm";
            this.Text = "LocalDrivingLicenseApplicationsForm";
            ((System.ComponentModel.ISupportInitialize)(this.GridViewLocalDrivingLicenseApplications)).EndInit();
            this.contextMenuStripManageApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.DataGridView GridViewLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label laFilterBy;
        private System.Windows.Forms.ComboBox comboManagePeople;
        private System.Windows.Forms.Button btnAddLocalLicense;
        private System.Windows.Forms.Label laLocalDrivingLicenseApplications;
        private System.Windows.Forms.PictureBox PicLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxLocalDrivingLicenseApplications;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripManageApplications;
        private System.Windows.Forms.ToolStripMenuItem showDeteailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ShowPersonLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SechduleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CancelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem IssueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem visionTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleWrittenTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
    }
}