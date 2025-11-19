namespace DrivingLicenseProject
{
    partial class ManageApplicationTypesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageApplicationTypesForm));
            this.GridViewManageApplicationTypes = new System.Windows.Forms.DataGridView();
            this.contextMenuManagApplicationTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.laManageApplicationTypes = new System.Windows.Forms.Label();
            this.PicManageApplicationTypes = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.editApplicationTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageApplicationTypes)).BeginInit();
            this.contextMenuManagApplicationTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicManageApplicationTypes)).BeginInit();
            this.SuspendLayout();
            // 
            // GridViewManageApplicationTypes
            // 
            this.GridViewManageApplicationTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewManageApplicationTypes.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewManageApplicationTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewManageApplicationTypes.ContextMenuStrip = this.contextMenuManagApplicationTypes;
            this.GridViewManageApplicationTypes.Location = new System.Drawing.Point(12, 223);
            this.GridViewManageApplicationTypes.Name = "GridViewManageApplicationTypes";
            this.GridViewManageApplicationTypes.RowHeadersWidth = 51;
            this.GridViewManageApplicationTypes.RowTemplate.Height = 24;
            this.GridViewManageApplicationTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewManageApplicationTypes.Size = new System.Drawing.Size(830, 460);
            this.GridViewManageApplicationTypes.TabIndex = 12;
            // 
            // contextMenuManagApplicationTypes
            // 
            this.contextMenuManagApplicationTypes.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuManagApplicationTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editApplicationTypeToolStripMenuItem});
            this.contextMenuManagApplicationTypes.Name = "contextMenuManagApplicationTypes";
            this.contextMenuManagApplicationTypes.Size = new System.Drawing.Size(225, 30);
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(131, 694);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 14;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(17, 692);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 13;
            this.laRecords.Text = "# Records :";
            // 
            // laManageApplicationTypes
            // 
            this.laManageApplicationTypes.AutoSize = true;
            this.laManageApplicationTypes.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laManageApplicationTypes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laManageApplicationTypes.Location = new System.Drawing.Point(250, 137);
            this.laManageApplicationTypes.Name = "laManageApplicationTypes";
            this.laManageApplicationTypes.Size = new System.Drawing.Size(378, 83);
            this.laManageApplicationTypes.TabIndex = 16;
            this.laManageApplicationTypes.Text = "Manage Application Types";
            // 
            // PicManageApplicationTypes
            // 
            this.PicManageApplicationTypes.Image = ((System.Drawing.Image)(resources.GetObject("PicManageApplicationTypes.Image")));
            this.PicManageApplicationTypes.Location = new System.Drawing.Point(347, 12);
            this.PicManageApplicationTypes.Name = "PicManageApplicationTypes";
            this.PicManageApplicationTypes.Size = new System.Drawing.Size(168, 135);
            this.PicManageApplicationTypes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicManageApplicationTypes.TabIndex = 17;
            this.PicManageApplicationTypes.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(724, 689);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // editApplicationTypeToolStripMenuItem
            // 
            this.editApplicationTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editApplicationTypeToolStripMenuItem.Image")));
            this.editApplicationTypeToolStripMenuItem.Name = "editApplicationTypeToolStripMenuItem";
            this.editApplicationTypeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.editApplicationTypeToolStripMenuItem.Text = "Edit Application Type";
            this.editApplicationTypeToolStripMenuItem.Click += new System.EventHandler(this.editApplicationTypeToolStripMenuItem_Click);
            // 
            // ManageApplicationTypesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 762);
            this.Controls.Add(this.PicManageApplicationTypes);
            this.Controls.Add(this.laManageApplicationTypes);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.GridViewManageApplicationTypes);
            this.Name = "ManageApplicationTypesForm";
            this.Text = "ManageApplicationTypes";
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageApplicationTypes)).EndInit();
            this.contextMenuManagApplicationTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicManageApplicationTypes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GridViewManageApplicationTypes;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label laManageApplicationTypes;
        private System.Windows.Forms.PictureBox PicManageApplicationTypes;
        private System.Windows.Forms.ContextMenuStrip contextMenuManagApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem editApplicationTypeToolStripMenuItem;
    }
}