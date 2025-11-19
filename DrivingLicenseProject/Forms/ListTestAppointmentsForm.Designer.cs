namespace DrivingLicenseProject
{
    partial class ListTestAppointmentsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListTestAppointmentsForm));
            this.contextMenuAppointment = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ctrlDrivingLicenseApplicationInfo1 = new DrivingLicenseProject.ctrlDrivingLicenseApplicationInfo();
            this.btnAddNewAppointment = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.GridViewLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.TexSechduleType = new System.Windows.Forms.Label();
            this.PicLocalDrivingLicenseApplications = new System.Windows.Forms.PictureBox();
            this.contextMenuAppointment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewLocalDrivingLicenseApplications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuAppointment
            // 
            this.contextMenuAppointment.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuAppointment.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.retakeTestToolStripMenuItem});
            this.contextMenuAppointment.Name = "contextMenuStrip1";
            this.contextMenuAppointment.Size = new System.Drawing.Size(142, 56);
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(142, 994);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 25;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(28, 992);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 24;
            this.laRecords.Text = "# Records :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 775);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 21);
            this.label1.TabIndex = 26;
            this.label1.Text = "Appintments :";
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            this.ctrlDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(12, 196);
            this.ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            this.ctrlDrivingLicenseApplicationInfo1.Size = new System.Drawing.Size(1076, 576);
            this.ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // btnAddNewAppointment
            // 
            this.btnAddNewAppointment.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddNewAppointment.FlatAppearance.BorderSize = 3;
            this.btnAddNewAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddNewAppointment.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewAppointment.Image")));
            this.btnAddNewAppointment.Location = new System.Drawing.Point(969, 800);
            this.btnAddNewAppointment.Name = "btnAddNewAppointment";
            this.btnAddNewAppointment.Size = new System.Drawing.Size(52, 52);
            this.btnAddNewAppointment.TabIndex = 27;
            this.btnAddNewAppointment.UseVisualStyleBackColor = true;
            this.btnAddNewAppointment.Click += new System.EventHandler(this.btnAddNewAppointment_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(845, 986);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editToolStripMenuItem.Image")));
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(141, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // retakeTestToolStripMenuItem
            // 
            this.retakeTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("retakeTestToolStripMenuItem.Image")));
            this.retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
            this.retakeTestToolStripMenuItem.Size = new System.Drawing.Size(141, 26);
            this.retakeTestToolStripMenuItem.Text = "Take Test";
            this.retakeTestToolStripMenuItem.Click += new System.EventHandler(this.TakeTestToolStripMenuItem_Click);
            // 
            // GridViewLocalDrivingLicenseApplications
            // 
            this.GridViewLocalDrivingLicenseApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewLocalDrivingLicenseApplications.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewLocalDrivingLicenseApplications.ContextMenuStrip = this.contextMenuAppointment;
            this.GridViewLocalDrivingLicenseApplications.Location = new System.Drawing.Point(27, 800);
            this.GridViewLocalDrivingLicenseApplications.Name = "GridViewLocalDrivingLicenseApplications";
            this.GridViewLocalDrivingLicenseApplications.RowHeadersWidth = 51;
            this.GridViewLocalDrivingLicenseApplications.RowTemplate.Height = 24;
            this.GridViewLocalDrivingLicenseApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewLocalDrivingLicenseApplications.Size = new System.Drawing.Size(936, 180);
            this.GridViewLocalDrivingLicenseApplications.TabIndex = 20;
            // 
            // TexSechduleType
            // 
            this.TexSechduleType.AutoSize = true;
            this.TexSechduleType.Font = new System.Drawing.Font("Amiri Quran", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TexSechduleType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.TexSechduleType.Location = new System.Drawing.Point(468, 143);
            this.TexSechduleType.Name = "TexSechduleType";
            this.TexSechduleType.Size = new System.Drawing.Size(174, 64);
            this.TexSechduleType.TabIndex = 29;
            this.TexSechduleType.Text = "Sechdule Type";
            // 
            // PicLocalDrivingLicenseApplications
            // 
            this.PicLocalDrivingLicenseApplications.Image = ((System.Drawing.Image)(resources.GetObject("PicLocalDrivingLicenseApplications.Image")));
            this.PicLocalDrivingLicenseApplications.Location = new System.Drawing.Point(472, 12);
            this.PicLocalDrivingLicenseApplications.Name = "PicLocalDrivingLicenseApplications";
            this.PicLocalDrivingLicenseApplications.Size = new System.Drawing.Size(156, 128);
            this.PicLocalDrivingLicenseApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLocalDrivingLicenseApplications.TabIndex = 28;
            this.PicLocalDrivingLicenseApplications.TabStop = false;
            // 
            // ListTestAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 1051);
            this.Controls.Add(this.TexSechduleType);
            this.Controls.Add(this.PicLocalDrivingLicenseApplications);
            this.Controls.Add(this.btnAddNewAppointment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.GridViewLocalDrivingLicenseApplications);
            this.Controls.Add(this.ctrlDrivingLicenseApplicationInfo1);
            this.Name = "ListTestAppointmentsForm";
            this.Text = "VisionTestForm";
            this.Load += new System.EventHandler(this.ListTestAppointmentsForm_Load);
            this.contextMenuAppointment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GridViewLocalDrivingLicenseApplications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddNewAppointment;
        private System.Windows.Forms.ContextMenuStrip contextMenuAppointment;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;
        private System.Windows.Forms.DataGridView GridViewLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label TexSechduleType;
        private System.Windows.Forms.PictureBox PicLocalDrivingLicenseApplications;
    }
}