namespace DrivingLicenseProject
{
    partial class PeopleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PeopleForm));
            this.laManagePeople = new System.Windows.Forms.Label();
            this.comboManagePeople = new System.Windows.Forms.ComboBox();
            this.laFilterBy = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.GridViewManagePeople = new System.Windows.Forms.DataGridView();
            this.contextMenuStripManagePeople = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showDeteailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phoneCallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.PicMangePeople = new System.Windows.Forms.PictureBox();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManagePeople)).BeginInit();
            this.contextMenuStripManagePeople.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicMangePeople)).BeginInit();
            this.SuspendLayout();
            // 
            // laManagePeople
            // 
            this.laManagePeople.AutoSize = true;
            this.laManagePeople.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laManagePeople.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laManagePeople.Location = new System.Drawing.Point(864, 344);
            this.laManagePeople.Name = "laManagePeople";
            this.laManagePeople.Size = new System.Drawing.Size(231, 83);
            this.laManagePeople.TabIndex = 3;
            this.laManagePeople.Text = "Manage People";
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
            this.comboManagePeople.Location = new System.Drawing.Point(119, 484);
            this.comboManagePeople.Name = "comboManagePeople";
            this.comboManagePeople.Size = new System.Drawing.Size(239, 28);
            this.comboManagePeople.TabIndex = 7;
            this.comboManagePeople.Text = "None";
            this.comboManagePeople.SelectedIndexChanged += new System.EventHandler(this.comboManagePeople_SelectedIndexChanged);
            this.comboManagePeople.SelectionChangeCommitted += new System.EventHandler(this.comboManagePeople_SelectionChangeCommitted);
            // 
            // laFilterBy
            // 
            this.laFilterBy.AutoSize = true;
            this.laFilterBy.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFilterBy.Location = new System.Drawing.Point(29, 481);
            this.laFilterBy.Name = "laFilterBy";
            this.laFilterBy.Size = new System.Drawing.Size(82, 29);
            this.laFilterBy.TabIndex = 9;
            this.laFilterBy.Text = "Filter By";
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(30, 911);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 10;
            this.laRecords.Text = "# Records :";
            // 
            // GridViewManagePeople
            // 
            this.GridViewManagePeople.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewManagePeople.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewManagePeople.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewManagePeople.ContextMenuStrip = this.contextMenuStripManagePeople;
            this.GridViewManagePeople.Location = new System.Drawing.Point(34, 518);
            this.GridViewManagePeople.Name = "GridViewManagePeople";
            this.GridViewManagePeople.RowHeadersWidth = 51;
            this.GridViewManagePeople.RowTemplate.Height = 24;
            this.GridViewManagePeople.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewManagePeople.Size = new System.Drawing.Size(1865, 390);
            this.GridViewManagePeople.TabIndex = 11;
            // 
            // contextMenuStripManagePeople
            // 
            this.contextMenuStripManagePeople.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripManagePeople.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showDeteailsToolStripMenuItem,
            this.addNewPersonToolStripMenuItem,
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.sendEmailToolStripMenuItem,
            this.phoneCallToolStripMenuItem,
            this.refreshToolStripMenuItem});
            this.contextMenuStripManagePeople.Name = "contextMenuStrip1";
            this.contextMenuStripManagePeople.Size = new System.Drawing.Size(192, 186);
            // 
            // showDeteailsToolStripMenuItem
            // 
            this.showDeteailsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showDeteailsToolStripMenuItem.Image")));
            this.showDeteailsToolStripMenuItem.Name = "showDeteailsToolStripMenuItem";
            this.showDeteailsToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.showDeteailsToolStripMenuItem.Text = "Show Details";
            this.showDeteailsToolStripMenuItem.Click += new System.EventHandler(this.showDeteailsToolStripMenuItem_Click);
            // 
            // addNewPersonToolStripMenuItem
            // 
            this.addNewPersonToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("addNewPersonToolStripMenuItem.Image")));
            this.addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
            this.addNewPersonToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.addNewPersonToolStripMenuItem.Text = "Add New Person";
            this.addNewPersonToolStripMenuItem.Click += new System.EventHandler(this.addNewPersonToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editToolStripMenuItem.Image")));
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // sendEmailToolStripMenuItem
            // 
            this.sendEmailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("sendEmailToolStripMenuItem.Image")));
            this.sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            this.sendEmailToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.sendEmailToolStripMenuItem.Text = "Send Email";
            this.sendEmailToolStripMenuItem.Click += new System.EventHandler(this.sendEmailToolStripMenuItem_Click);
            // 
            // phoneCallToolStripMenuItem
            // 
            this.phoneCallToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("phoneCallToolStripMenuItem.Image")));
            this.phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
            this.phoneCallToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.phoneCallToolStripMenuItem.Text = "Phone Call";
            this.phoneCallToolStripMenuItem.Click += new System.EventHandler(this.phoneCallToolStripMenuItem_Click);
            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("refreshToolStripMenuItem.Image")));
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.refreshToolStripMenuItem.Text = "Refresh";
            this.refreshToolStripMenuItem.Click += new System.EventHandler(this.refreshToolStripMenuItem_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatAppearance.BorderSize = 3;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1781, 911);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddPerson.FlatAppearance.BorderSize = 3;
            this.btnAddPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPerson.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPerson.Image")));
            this.btnAddPerson.Location = new System.Drawing.Point(1817, 427);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(82, 82);
            this.btnAddPerson.TabIndex = 4;
            this.btnAddPerson.UseVisualStyleBackColor = true;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
            // 
            // PicMangePeople
            // 
            this.PicMangePeople.Image = ((System.Drawing.Image)(resources.GetObject("PicMangePeople.Image")));
            this.PicMangePeople.Location = new System.Drawing.Point(826, 56);
            this.PicMangePeople.Name = "PicMangePeople";
            this.PicMangePeople.Size = new System.Drawing.Size(306, 266);
            this.PicMangePeople.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicMangePeople.TabIndex = 2;
            this.PicMangePeople.TabStop = false;
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(144, 913);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 12;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(365, 489);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 22);
            this.texFilterBy.TabIndex = 13;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown);
            // 
            // PeopleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 981);
            this.Controls.Add(this.texFilterBy);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.GridViewManagePeople);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.laFilterBy);
            this.Controls.Add(this.comboManagePeople);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddPerson);
            this.Controls.Add(this.laManagePeople);
            this.Controls.Add(this.PicMangePeople);
            this.Name = "PeopleForm";
            this.Text = "PeopleForm";
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManagePeople)).EndInit();
            this.contextMenuStripManagePeople.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicMangePeople)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicMangePeople;
        private System.Windows.Forms.Label laManagePeople;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox comboManagePeople;
        private System.Windows.Forms.Label laFilterBy;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.DataGridView GridViewManagePeople;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripManagePeople;
        private System.Windows.Forms.ToolStripMenuItem showDeteailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewPersonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phoneCallToolStripMenuItem;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
    }
}