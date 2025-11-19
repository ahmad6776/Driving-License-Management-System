namespace DrivingLicenseProject
{
    partial class ManageTestTypesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageTestTypesForm));
            this.PicManageTestTypes = new System.Windows.Forms.PictureBox();
            this.laManageTestTypes = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.GridViewManageTestTypes = new System.Windows.Forms.DataGridView();
            this.contextMenuManagTestTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editApplicationTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.PicManageTestTypes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageTestTypes)).BeginInit();
            this.contextMenuManagTestTypes.SuspendLayout();
            this.SuspendLayout();
            // 
            // PicManageTestTypes
            // 
            this.PicManageTestTypes.Image = ((System.Drawing.Image)(resources.GetObject("PicManageTestTypes.Image")));
            this.PicManageTestTypes.Location = new System.Drawing.Point(352, 12);
            this.PicManageTestTypes.Name = "PicManageTestTypes";
            this.PicManageTestTypes.Size = new System.Drawing.Size(168, 135);
            this.PicManageTestTypes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicManageTestTypes.TabIndex = 23;
            this.PicManageTestTypes.TabStop = false;
            // 
            // laManageTestTypes
            // 
            this.laManageTestTypes.AutoSize = true;
            this.laManageTestTypes.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laManageTestTypes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laManageTestTypes.Location = new System.Drawing.Point(296, 140);
            this.laManageTestTypes.Name = "laManageTestTypes";
            this.laManageTestTypes.Size = new System.Drawing.Size(283, 83);
            this.laManageTestTypes.TabIndex = 22;
            this.laManageTestTypes.Text = "Manage Test Types";
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(724, 692);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(124, 692);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 20;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(10, 690);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 19;
            this.laRecords.Text = "# Records :";
            // 
            // GridViewManageTestTypes
            // 
            this.GridViewManageTestTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewManageTestTypes.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewManageTestTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewManageTestTypes.ContextMenuStrip = this.contextMenuManagTestTypes;
            this.GridViewManageTestTypes.Location = new System.Drawing.Point(12, 226);
            this.GridViewManageTestTypes.Name = "GridViewManageTestTypes";
            this.GridViewManageTestTypes.RowHeadersWidth = 51;
            this.GridViewManageTestTypes.RowTemplate.Height = 24;
            this.GridViewManageTestTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewManageTestTypes.Size = new System.Drawing.Size(830, 460);
            this.GridViewManageTestTypes.TabIndex = 18;
            // 
            // contextMenuManagTestTypes
            // 
            this.contextMenuManagTestTypes.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuManagTestTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editApplicationTypeToolStripMenuItem});
            this.contextMenuManagTestTypes.Name = "contextMenuManagApplicationTypes";
            this.contextMenuManagTestTypes.Size = new System.Drawing.Size(215, 58);
            // 
            // editApplicationTypeToolStripMenuItem
            // 
            this.editApplicationTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editApplicationTypeToolStripMenuItem.Image")));
            this.editApplicationTypeToolStripMenuItem.Name = "editApplicationTypeToolStripMenuItem";
            this.editApplicationTypeToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.editApplicationTypeToolStripMenuItem.Text = "Edit Test Type";
            this.editApplicationTypeToolStripMenuItem.Click += new System.EventHandler(this.editApplicationTypeToolStripMenuItem_Click);
            // 
            // ManageTestTypesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 762);
            this.Controls.Add(this.PicManageTestTypes);
            this.Controls.Add(this.laManageTestTypes);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.GridViewManageTestTypes);
            this.Name = "ManageTestTypesForm";
            this.Text = "ManageTestTypesForm";
            ((System.ComponentModel.ISupportInitialize)(this.PicManageTestTypes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageTestTypes)).EndInit();
            this.contextMenuManagTestTypes.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicManageTestTypes;
        private System.Windows.Forms.Label laManageTestTypes;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.DataGridView GridViewManageTestTypes;
        private System.Windows.Forms.ContextMenuStrip contextMenuManagTestTypes;
        private System.Windows.Forms.ToolStripMenuItem editApplicationTypeToolStripMenuItem;
    }
}