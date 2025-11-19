namespace DrivingLicenseProject
{
    partial class ManageUsersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageUsersForm));
            this.PicManageUsers = new System.Windows.Forms.PictureBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.laFilterBy = new System.Windows.Forms.Label();
            this.comboManageUsers = new System.Windows.Forms.ComboBox();
            this.GridViewManageUsers = new System.Windows.Forms.DataGridView();
            this.contextMenuStripManageUsers = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showDeteailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phoneCallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.laRecordsResult = new System.Windows.Forms.Label();
            this.laRecords = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.comboActive = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.PicManageUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageUsers)).BeginInit();
            this.contextMenuStripManageUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // PicManageUsers
            // 
            this.PicManageUsers.Image = ((System.Drawing.Image)(resources.GetObject("PicManageUsers.Image")));
            this.PicManageUsers.Location = new System.Drawing.Point(413, 12);
            this.PicManageUsers.Name = "PicManageUsers";
            this.PicManageUsers.Size = new System.Drawing.Size(306, 266);
            this.PicManageUsers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicManageUsers.TabIndex = 3;
            this.PicManageUsers.TabStop = false;
            // 
            // btnAddUser
            // 
            this.btnAddUser.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnAddUser.FlatAppearance.BorderSize = 3;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Image = ((System.Drawing.Image)(resources.GetObject("btnAddUser.Image")));
            this.btnAddUser.Location = new System.Drawing.Point(1033, 293);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(73, 74);
            this.btnAddUser.TabIndex = 5;
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(340, 344);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 22);
            this.texFilterBy.TabIndex = 16;
            this.texFilterBy.Visible = false;
            this.texFilterBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.texFilterBy_KeyDown);
            // 
            // laFilterBy
            // 
            this.laFilterBy.AutoSize = true;
            this.laFilterBy.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFilterBy.Location = new System.Drawing.Point(4, 336);
            this.laFilterBy.Name = "laFilterBy";
            this.laFilterBy.Size = new System.Drawing.Size(82, 29);
            this.laFilterBy.TabIndex = 15;
            this.laFilterBy.Text = "Filter By";
            // 
            // comboManageUsers
            // 
            this.comboManageUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboManageUsers.FormattingEnabled = true;
            this.comboManageUsers.Items.AddRange(new object[] {
            "None",
            "Person ID",
            "User ID",
            "UserName",
            "Full Name",
            "is Active"});
            this.comboManageUsers.Location = new System.Drawing.Point(94, 339);
            this.comboManageUsers.Name = "comboManageUsers";
            this.comboManageUsers.Size = new System.Drawing.Size(239, 28);
            this.comboManageUsers.TabIndex = 14;
            this.comboManageUsers.Text = "None";
            this.comboManageUsers.SelectedIndexChanged += new System.EventHandler(this.comboManageUsers_SelectedIndexChanged);
            this.comboManageUsers.SelectionChangeCommitted += new System.EventHandler(this.comboManageUsers_SelectionChangeCommitted);
            // 
            // GridViewManageUsers
            // 
            this.GridViewManageUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewManageUsers.BackgroundColor = System.Drawing.SystemColors.Control;
            this.GridViewManageUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewManageUsers.ContextMenuStrip = this.contextMenuStripManageUsers;
            this.GridViewManageUsers.Location = new System.Drawing.Point(15, 388);
            this.GridViewManageUsers.Name = "GridViewManageUsers";
            this.GridViewManageUsers.RowHeadersWidth = 51;
            this.GridViewManageUsers.RowTemplate.Height = 24;
            this.GridViewManageUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GridViewManageUsers.Size = new System.Drawing.Size(1091, 390);
            this.GridViewManageUsers.TabIndex = 17;
            // 
            // contextMenuStripManageUsers
            // 
            this.contextMenuStripManageUsers.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripManageUsers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showDeteailsToolStripMenuItem,
            this.addNewPersonToolStripMenuItem,
            this.editToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.phoneCallToolStripMenuItem,
            this.sendEmailToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.refreshToolStripMenuItem});
            this.contextMenuStripManageUsers.Name = "contextMenuStrip1";
            this.contextMenuStripManageUsers.Size = new System.Drawing.Size(198, 212);
            // 
            // showDeteailsToolStripMenuItem
            // 
            this.showDeteailsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showDeteailsToolStripMenuItem.Image")));
            this.showDeteailsToolStripMenuItem.Name = "showDeteailsToolStripMenuItem";
            this.showDeteailsToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.showDeteailsToolStripMenuItem.Text = "Show Details";
            this.showDeteailsToolStripMenuItem.Click += new System.EventHandler(this.showDeteailsToolStripMenuItem_Click);
            // 
            // addNewPersonToolStripMenuItem
            // 
            this.addNewPersonToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("addNewPersonToolStripMenuItem.Image")));
            this.addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
            this.addNewPersonToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.addNewPersonToolStripMenuItem.Text = "Add New Person";
            this.addNewPersonToolStripMenuItem.Click += new System.EventHandler(this.addNewPersonToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editToolStripMenuItem.Image")));
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("changePasswordToolStripMenuItem.Image")));
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // phoneCallToolStripMenuItem
            // 
            this.phoneCallToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("phoneCallToolStripMenuItem.Image")));
            this.phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
            this.phoneCallToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.phoneCallToolStripMenuItem.Text = "Phone Call";
            // 
            // sendEmailToolStripMenuItem
            // 
            this.sendEmailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("sendEmailToolStripMenuItem.Image")));
            this.sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            this.sendEmailToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.sendEmailToolStripMenuItem.Text = "Send Email";
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("refreshToolStripMenuItem.Image")));
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.refreshToolStripMenuItem.Text = "Refresh";
            this.refreshToolStripMenuItem.Click += new System.EventHandler(this.refreshToolStripMenuItem_Click);
            // 
            // laRecordsResult
            // 
            this.laRecordsResult.AutoSize = true;
            this.laRecordsResult.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecordsResult.Location = new System.Drawing.Point(126, 783);
            this.laRecordsResult.Name = "laRecordsResult";
            this.laRecordsResult.Size = new System.Drawing.Size(126, 21);
            this.laRecordsResult.TabIndex = 19;
            this.laRecordsResult.Text = "NumRecords";
            this.laRecordsResult.Visible = false;
            // 
            // laRecords
            // 
            this.laRecords.AutoSize = true;
            this.laRecords.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laRecords.Location = new System.Drawing.Point(12, 781);
            this.laRecords.Name = "laRecords";
            this.laRecords.Size = new System.Drawing.Size(111, 21);
            this.laRecords.TabIndex = 18;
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
            this.btnClose.Location = new System.Drawing.Point(988, 781);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 58);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // comboActive
            // 
            this.comboActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboActive.FormattingEnabled = true;
            this.comboActive.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.comboActive.Location = new System.Drawing.Point(339, 339);
            this.comboActive.Name = "comboActive";
            this.comboActive.Size = new System.Drawing.Size(124, 28);
            this.comboActive.TabIndex = 21;
            this.comboActive.Text = "All";
            this.comboActive.Visible = false;
            this.comboActive.SelectedIndexChanged += new System.EventHandler(this.comboActive_SelectedIndexChanged);
            // 
            // ManageUsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 850);
            this.Controls.Add(this.comboActive);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.laRecordsResult);
            this.Controls.Add(this.laRecords);
            this.Controls.Add(this.GridViewManageUsers);
            this.Controls.Add(this.texFilterBy);
            this.Controls.Add(this.laFilterBy);
            this.Controls.Add(this.comboManageUsers);
            this.Controls.Add(this.btnAddUser);
            this.Controls.Add(this.PicManageUsers);
            this.Name = "ManageUsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageUsersForm";
            ((System.ComponentModel.ISupportInitialize)(this.PicManageUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewManageUsers)).EndInit();
            this.contextMenuStripManageUsers.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicManageUsers;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.Label laFilterBy;
        private System.Windows.Forms.ComboBox comboManageUsers;
        private System.Windows.Forms.DataGridView GridViewManageUsers;
        private System.Windows.Forms.Label laRecordsResult;
        private System.Windows.Forms.Label laRecords;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox comboActive;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripManageUsers;
        private System.Windows.Forms.ToolStripMenuItem showDeteailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewPersonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phoneCallToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
    }
}