namespace DrivingLicenseProject
{
    partial class ManageInternationalLicenseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageInternationalLicenseForm));
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxInternationalDrivingLicenseApplications = new System.Windows.Forms.ComboBox();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.GridViewInternationalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.laLocalDrivingLicenseApplications = new System.Windows.Forms.Label();
            this.PicLocalDrivingLicenseApplications = new System.Windows.Forms.PictureBox();
            this.comboActive = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonHistoryLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewInternationalDrivingLicenseApplications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 436);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 29);
            this.label1.TabIndex = 28;
            this.label1.Text = "Filter By";
            // 
            // comboBoxInternationalDrivingLicenseApplications
            // 
            this.comboBoxInternationalDrivingLicenseApplications.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxInternationalDrivingLicenseApplications.FormattingEnabled = true;
            this.comboBoxInternationalDrivingLicenseApplications.Items.AddRange(new object[] {
            "None",
            "International License ID",
            "Application ID",
            "Driver ID",
            "Local License ID",
            "Is Active"});
            this.comboBoxInternationalDrivingLicenseApplications.Location = new System.Drawing.Point(101, 439);
            this.comboBoxInternationalDrivingLicenseApplications.Name = "comboBoxInternationalDrivingLicenseApplications";
            this.comboBoxInternationalDrivingLicenseApplications.Size = new System.Drawing.Size(239, 28);
            this.comboBoxInternationalDrivingLicenseApplications.TabIndex = 27;
            this.comboBoxInternationalDrivingLicenseApplications.Text = "None";
            this.comboBoxInternationalDrivingLicenseApplications.SelectedIndexChanged += new System.EventHandler(this.comboBoxLocalDrivingLicenseApplications_SelectedIndexChanged);
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(346, 443);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 22);
            this.texFilterBy.TabIndex = 26;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown);
            // 
            // GridViewInternationalDrivingLicenseApplications
            // 
            this.GridViewInternationalDrivingLicenseApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewInternationalDrivingLicenseApplications.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewInternationalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewInternationalDrivingLicenseApplications.ContextMenuStrip = this.contextMenuStrip1;
            this.GridViewInternationalDrivingLicenseApplications.Location = new System.Drawing.Point(12, 468);
            this.GridViewInternationalDrivingLicenseApplications.Name = "GridViewInternationalDrivingLicenseApplications";
            this.GridViewInternationalDrivingLicenseApplications.RowHeadersWidth = 51;
            this.GridViewInternationalDrivingLicenseApplications.RowTemplate.Height = 24;
            this.GridViewInternationalDrivingLicenseApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewInternationalDrivingLicenseApplications.Size = new System.Drawing.Size(1865, 431);
            this.GridViewInternationalDrivingLicenseApplications.TabIndex = 29;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1759, 911);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 30;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(126, 922);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 32;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(12, 920);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 31;
            this.laRecords.Text = "# Records :";
            // 
            // laLocalDrivingLicenseApplications
            // 
            this.laLocalDrivingLicenseApplications.AutoSize = true;
            this.laLocalDrivingLicenseApplications.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laLocalDrivingLicenseApplications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laLocalDrivingLicenseApplications.Location = new System.Drawing.Point(706, 291);
            this.laLocalDrivingLicenseApplications.Name = "laLocalDrivingLicenseApplications";
            this.laLocalDrivingLicenseApplications.Size = new System.Drawing.Size(587, 83);
            this.laLocalDrivingLicenseApplications.TabIndex = 34;
            this.laLocalDrivingLicenseApplications.Text = "International Driving License Applications";
            // 
            // PicLocalDrivingLicenseApplications
            // 
            this.PicLocalDrivingLicenseApplications.Image = ((System.Drawing.Image)(resources.GetObject("PicLocalDrivingLicenseApplications.Image")));
            this.PicLocalDrivingLicenseApplications.Location = new System.Drawing.Point(847, 22);
            this.PicLocalDrivingLicenseApplications.Name = "PicLocalDrivingLicenseApplications";
            this.PicLocalDrivingLicenseApplications.Size = new System.Drawing.Size(306, 266);
            this.PicLocalDrivingLicenseApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLocalDrivingLicenseApplications.TabIndex = 33;
            this.PicLocalDrivingLicenseApplications.TabStop = false;
            // 
            // comboActive
            // 
            this.comboActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboActive.FormattingEnabled = true;
            this.comboActive.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.comboActive.Location = new System.Drawing.Point(346, 437);
            this.comboActive.Name = "comboActive";
            this.comboActive.Size = new System.Drawing.Size(124, 28);
            this.comboActive.TabIndex = 35;
            this.comboActive.Text = "All";
            this.comboActive.Visible = false;
            this.comboActive.SelectedIndexChanged += new System.EventHandler(this.comboActive_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showToolStripMenuItem,
            this.showLicenseDetailsToolStripMenuItem,
            this.showPersonHistoryLicenseToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(265, 110);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_more_info_skin_type_7_48;
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(264, 26);
            this.showToolStripMenuItem.Text = "Show  Person Details";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // showLicenseDetailsToolStripMenuItem
            // 
            this.showLicenseDetailsToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_new_contact_48;
            this.showLicenseDetailsToolStripMenuItem.Name = "showLicenseDetailsToolStripMenuItem";
            this.showLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(264, 26);
            this.showLicenseDetailsToolStripMenuItem.Text = "Show License Details";
            this.showLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.showLicenseDetailsToolStripMenuItem_Click);
            // 
            // showPersonHistoryLicenseToolStripMenuItem
            // 
            this.showPersonHistoryLicenseToolStripMenuItem.Image = global::DrivingLicenseProject.Properties.Resources.icons8_papers_48_1_;
            this.showPersonHistoryLicenseToolStripMenuItem.Name = "showPersonHistoryLicenseToolStripMenuItem";
            this.showPersonHistoryLicenseToolStripMenuItem.Size = new System.Drawing.Size(264, 26);
            this.showPersonHistoryLicenseToolStripMenuItem.Text = "Show person license history";
            this.showPersonHistoryLicenseToolStripMenuItem.Click += new System.EventHandler(this.showPersonHistoryLicenseToolStripMenuItem_Click);
            // 
            // ManageInternationalLicenseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 981);
            this.Controls.Add(this.comboActive);
            this.Controls.Add(this.laLocalDrivingLicenseApplications);
            this.Controls.Add(this.PicLocalDrivingLicenseApplications);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.GridViewInternationalDrivingLicenseApplications);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxInternationalDrivingLicenseApplications);
            this.Controls.Add(this.texFilterBy);
            this.Name = "ManageInternationalLicenseForm";
            this.Text = "ManageInternationalLicenseForm";
            ((System.ComponentModel.ISupportInitialize)(this.GridViewInternationalDrivingLicenseApplications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxInternationalDrivingLicenseApplications;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.DataGridView GridViewInternationalDrivingLicenseApplications;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Label laLocalDrivingLicenseApplications;
        private System.Windows.Forms.PictureBox PicLocalDrivingLicenseApplications;
        private System.Windows.Forms.ComboBox comboActive;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonHistoryLicenseToolStripMenuItem;
    }
}