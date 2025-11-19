namespace DrivingLicenseProject
{
    partial class ManageDetainedLicensesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageDetainedLicensesForm));
            this.cbIsReleased = new System.Windows.Forms.ComboBox();
            this.laListDetainedLicenses = new System.Windows.Forms.Label();
            this.GridDetainedLicenses = new System.Windows.Forms.DataGridView();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.PicLocalDrivingLicenseApplications = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDetainLicense = new System.Windows.Forms.Button();
            this.btnReleaseDetainedLicense = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showPersonDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.GridDetainedLicenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbIsReleased
            // 
            this.cbIsReleased.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsReleased.FormattingEnabled = true;
            this.cbIsReleased.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cbIsReleased.Location = new System.Drawing.Point(364, 428);
            this.cbIsReleased.Name = "cbIsReleased";
            this.cbIsReleased.Size = new System.Drawing.Size(124, 28);
            this.cbIsReleased.TabIndex = 41;
            this.cbIsReleased.Text = "All";
            this.cbIsReleased.Visible = false;
            this.cbIsReleased.SelectedIndexChanged += new System.EventHandler(this.cbIsReleased_SelectedIndexChanged);
            // 
            // laListDetainedLicenses
            // 
            this.laListDetainedLicenses.AutoSize = true;
            this.laListDetainedLicenses.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laListDetainedLicenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laListDetainedLicenses.Location = new System.Drawing.Point(858, 290);
            this.laListDetainedLicenses.Name = "laListDetainedLicenses";
            this.laListDetainedLicenses.Size = new System.Drawing.Size(327, 83);
            this.laListDetainedLicenses.TabIndex = 40;
            this.laListDetainedLicenses.Text = "List Detained Licenses";
            // 
            // GridDetainedLicenses
            // 
            this.GridDetainedLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridDetainedLicenses.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridDetainedLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridDetainedLicenses.ContextMenuStrip = this.contextMenuStrip1;
            this.GridDetainedLicenses.Location = new System.Drawing.Point(30, 459);
            this.GridDetainedLicenses.Name = "GridDetainedLicenses";
            this.GridDetainedLicenses.RowHeadersWidth = 51;
            this.GridDetainedLicenses.RowTemplate.Height = 24;
            this.GridDetainedLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridDetainedLicenses.Size = new System.Drawing.Size(1865, 431);
            this.GridDetainedLicenses.TabIndex = 38;
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "Detain ID",
            "Is Released",
            "National No.",
            "Full Name",
            "Release Application ID"});
            this.cbFilterBy.Location = new System.Drawing.Point(119, 430);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(239, 28);
            this.cbFilterBy.TabIndex = 37;
            this.cbFilterBy.Text = "None";
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(364, 434);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 22);
            this.texFilterBy.TabIndex = 36;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown);
            // 
            // PicLocalDrivingLicenseApplications
            // 
            this.PicLocalDrivingLicenseApplications.Image = ((System.Drawing.Image)(resources.GetObject("PicLocalDrivingLicenseApplications.Image")));
            this.PicLocalDrivingLicenseApplications.Location = new System.Drawing.Point(864, 21);
            this.PicLocalDrivingLicenseApplications.Name = "PicLocalDrivingLicenseApplications";
            this.PicLocalDrivingLicenseApplications.Size = new System.Drawing.Size(306, 266);
            this.PicLocalDrivingLicenseApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLocalDrivingLicenseApplications.TabIndex = 39;
            this.PicLocalDrivingLicenseApplications.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 428);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 29);
            this.label1.TabIndex = 42;
            this.label1.Text = "Filter By";
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(144, 909);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 45;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(30, 907);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 44;
            this.laRecords.Text = "# Records :";
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1777, 896);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 43;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDetainLicense
            // 
            this.btnDetainLicense.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnDetainLicense.FlatAppearance.BorderSize = 3;
            this.btnDetainLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetainLicense.Image = ((System.Drawing.Image)(resources.GetObject("btnDetainLicense.Image")));
            this.btnDetainLicense.Location = new System.Drawing.Point(1832, 394);
            this.btnDetainLicense.Name = "btnDetainLicense";
            this.btnDetainLicense.Size = new System.Drawing.Size(63, 59);
            this.btnDetainLicense.TabIndex = 46;
            this.btnDetainLicense.UseVisualStyleBackColor = true;
            this.btnDetainLicense.Click += new System.EventHandler(this.btnDetainLicense_Click);
            // 
            // btnReleaseDetainedLicense
            // 
            this.btnReleaseDetainedLicense.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnReleaseDetainedLicense.FlatAppearance.BorderSize = 3;
            this.btnReleaseDetainedLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReleaseDetainedLicense.Image = ((System.Drawing.Image)(resources.GetObject("btnReleaseDetainedLicense.Image")));
            this.btnReleaseDetainedLicense.Location = new System.Drawing.Point(1763, 394);
            this.btnReleaseDetainedLicense.Name = "btnReleaseDetainedLicense";
            this.btnReleaseDetainedLicense.Size = new System.Drawing.Size(63, 59);
            this.btnReleaseDetainedLicense.TabIndex = 47;
            this.btnReleaseDetainedLicense.UseVisualStyleBackColor = true;
            this.btnReleaseDetainedLicense.Click += new System.EventHandler(this.btnReleaseDetainedLicense_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonDetailsToolStripMenuItem,
            this.showLicenseDetailsToolStripMenuItem,
            this.showPersonLicenseHistoryToolStripMenuItem,
            this.releaseDetainedLicenseToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(269, 136);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // showPersonDetailsToolStripMenuItem
            // 
            this.showPersonDetailsToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_papers_48_1_;
            this.showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
            this.showPersonDetailsToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.showPersonDetailsToolStripMenuItem.Text = "Show Person Details";
            this.showPersonDetailsToolStripMenuItem.Click += new System.EventHandler(this.showPersonDetailsToolStripMenuItem_Click);
            // 
            // showLicenseDetailsToolStripMenuItem
            // 
            this.showLicenseDetailsToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_magnetic_card_48;
            this.showLicenseDetailsToolStripMenuItem.Name = "showLicenseDetailsToolStripMenuItem";
            this.showLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.showLicenseDetailsToolStripMenuItem.Text = "&Show License Details";
            this.showLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.showLicenseDetailsToolStripMenuItem_Click);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            this.showPersonLicenseHistoryToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_id_card_481;
            this.showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            this.showPersonLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            this.showPersonLicenseHistoryToolStripMenuItem.Click += new System.EventHandler(this.showPersonLicenseHistoryToolStripMenuItem_Click);
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            this.releaseDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releaseDetainedLicenseToolStripMenuItem.Image")));
            this.releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            this.releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(268, 26);
            this.releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            this.releaseDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedLicenseToolStripMenuItem_Click);
            // 
            // ManageDetainedLicensesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 970);
            this.Controls.Add(this.btnReleaseDetainedLicense);
            this.Controls.Add(this.btnDetainLicense);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbIsReleased);
            this.Controls.Add(this.laListDetainedLicenses);
            this.Controls.Add(this.PicLocalDrivingLicenseApplications);
            this.Controls.Add(this.GridDetainedLicenses);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.texFilterBy);
            this.Name = "ManageDetainedLicensesForm";
            this.Text = "ManageDetainedLicensesForm";
            ((System.ComponentModel.ISupportInitialize)(this.GridDetainedLicenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbIsReleased;
        private System.Windows.Forms.Label laListDetainedLicenses;
        private System.Windows.Forms.PictureBox PicLocalDrivingLicenseApplications;
        private System.Windows.Forms.DataGridView GridDetainedLicenses;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDetainLicense;
        private System.Windows.Forms.Button btnReleaseDetainedLicense;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showPersonDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
    }
}