namespace DrivingLicenseProject
{
    partial class DriversForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DriversForm));
            this.laDrivers = new System.Windows.Forms.Label();
            this.PicLocalDrivingLicenseApplications = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxDrivers = new System.Windows.Forms.ComboBox();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.GridDrivers = new System.Windows.Forms.DataGridView();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridDrivers)).BeginInit();
            this.SuspendLayout();
            // 
            // laDrivers
            // 
            this.laDrivers.AutoSize = true;
            this.laDrivers.Font = new System.Drawing.Font("Amiri Quran", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDrivers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laDrivers.Location = new System.Drawing.Point(760, 218);
            this.laDrivers.Name = "laDrivers";
            this.laDrivers.Size = new System.Drawing.Size(161, 103);
            this.laDrivers.TabIndex = 17;
            this.laDrivers.Text = "Drivers";
            // 
            // PicLocalDrivingLicenseApplications
            // 
            this.PicLocalDrivingLicenseApplications.Image = ((System.Drawing.Image)(resources.GetObject("PicLocalDrivingLicenseApplications.Image")));
            this.PicLocalDrivingLicenseApplications.Location = new System.Drawing.Point(713, 12);
            this.PicLocalDrivingLicenseApplications.Name = "PicLocalDrivingLicenseApplications";
            this.PicLocalDrivingLicenseApplications.Size = new System.Drawing.Size(246, 203);
            this.PicLocalDrivingLicenseApplications.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicLocalDrivingLicenseApplications.TabIndex = 16;
            this.PicLocalDrivingLicenseApplications.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-301, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 29);
            this.label1.TabIndex = 29;
            this.label1.Text = "Filter By";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 466);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 29);
            this.label2.TabIndex = 33;
            this.label2.Text = "Filter By";
            // 
            // comboBoxDrivers
            // 
            this.comboBoxDrivers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDrivers.FormattingEnabled = true;
            this.comboBoxDrivers.Items.AddRange(new object[] {
            "None",
            "Driver ID",
            "Person ID",
            "Full Name",
            "National No"});
            this.comboBoxDrivers.Location = new System.Drawing.Point(98, 469);
            this.comboBoxDrivers.Name = "comboBoxDrivers";
            this.comboBoxDrivers.Size = new System.Drawing.Size(274, 28);
            this.comboBoxDrivers.TabIndex = 32;
            this.comboBoxDrivers.Text = "None";
            this.comboBoxDrivers.SelectedIndexChanged += new System.EventHandler(this.comboBoxDrivers_SelectedIndexChanged);
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(379, 473);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(369, 22);
            this.texFilterBy.TabIndex = 31;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown);
            // 
            // GridDrivers
            // 
            this.GridDrivers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridDrivers.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridDrivers.Location = new System.Drawing.Point(12, 501);
            this.GridDrivers.Name = "GridDrivers";
            this.GridDrivers.RowHeadersWidth = 51;
            this.GridDrivers.RowTemplate.Height = 24;
            this.GridDrivers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridDrivers.Size = new System.Drawing.Size(1863, 431);
            this.GridDrivers.TabIndex = 30;
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(126, 937);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 35;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(12, 935);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 34;
            this.laRecords.Text = "# Records :";
            // 
            // DriversForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 981);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxDrivers);
            this.Controls.Add(this.texFilterBy);
            this.Controls.Add(this.GridDrivers);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.laDrivers);
            this.Controls.Add(this.PicLocalDrivingLicenseApplications);
            this.Name = "DriversForm";
            this.Text = "DriversForm";
            this.Load += new System.EventHandler(this.DriversForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PicLocalDrivingLicenseApplications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridDrivers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label laDrivers;
        private System.Windows.Forms.PictureBox PicLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxDrivers;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.DataGridView GridDrivers;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
    }
}