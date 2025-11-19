namespace DrivingLicenseProject
{
    partial class ctrlPersonDetailsWithFilterBy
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlPersonDetailsWithFilterBy));
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.texFilterBy = new System.Windows.Forms.TextBox();
            this.laFilterBy = new System.Windows.Forms.Label();
            this.comboManagePersons = new System.Windows.Forms.ComboBox();
            this.personDetailsControl1 = new DrivingLicenseProject.Controls.ctrlPersonDetailsControl();
            this.gbFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.btnAddUser);
            this.gbFilters.Controls.Add(this.btnFind);
            this.gbFilters.Controls.Add(this.texFilterBy);
            this.gbFilters.Controls.Add(this.laFilterBy);
            this.gbFilters.Controls.Add(this.comboManagePersons);
            this.gbFilters.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFilters.Location = new System.Drawing.Point(14, 25);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new System.Drawing.Size(1220, 127);
            this.gbFilters.TabIndex = 1;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Filter";
            // 
            // btnAddUser
            // 
            this.btnAddUser.Image = ((System.Drawing.Image)(resources.GetObject("btnAddUser.Image")));
            this.btnAddUser.Location = new System.Drawing.Point(736, 51);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(56, 56);
            this.btnAddUser.TabIndex = 18;
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnFind
            // 
            this.btnFind.Image = ((System.Drawing.Image)(resources.GetObject("btnFind.Image")));
            this.btnFind.Location = new System.Drawing.Point(674, 51);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(56, 56);
            this.btnFind.TabIndex = 17;
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // texFilterBy
            // 
            this.texFilterBy.Location = new System.Drawing.Point(334, 58);
            this.texFilterBy.Name = "texFilterBy";
            this.texFilterBy.Size = new System.Drawing.Size(334, 28);
            this.texFilterBy.TabIndex = 16;
            this.texFilterBy.Visible = false;
            // 
            // laFilterBy
            // 
            this.laFilterBy.AutoSize = true;
            this.laFilterBy.Font = new System.Drawing.Font("Andalus", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFilterBy.Location = new System.Drawing.Point(-1, 57);
            this.laFilterBy.Name = "laFilterBy";
            this.laFilterBy.Size = new System.Drawing.Size(82, 29);
            this.laFilterBy.TabIndex = 15;
            this.laFilterBy.Text = "Filter By";
            // 
            // comboManagePersons
            // 
            this.comboManagePersons.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboManagePersons.FormattingEnabled = true;
            this.comboManagePersons.Items.AddRange(new object[] {
            "None",
            "Person ID",
            "National No"});
            this.comboManagePersons.Location = new System.Drawing.Point(89, 60);
            this.comboManagePersons.Name = "comboManagePersons";
            this.comboManagePersons.Size = new System.Drawing.Size(239, 28);
            this.comboManagePersons.TabIndex = 14;
            this.comboManagePersons.Text = "None";
            this.comboManagePersons.SelectedIndexChanged += new System.EventHandler(this.comboManagePersons_SelectedIndexChanged);
            // 
            // personDetailsControl1
            // 
            this.personDetailsControl1.EditAddress = "???";
            this.personDetailsControl1.EditDateOfBirth = "???";
            this.personDetailsControl1.EditEmail = "???";
            this.personDetailsControl1.EditFullName = "???";
            this.personDetailsControl1.EditGendor = "???";
            this.personDetailsControl1.EditImage = ((System.Drawing.Image)(resources.GetObject("personDetailsControl1.EditImage")));
            this.personDetailsControl1.EditNationalCountryName = "???";
            this.personDetailsControl1.EditNationalNo = "???";
            this.personDetailsControl1.EditPersonID = "Person ID Info";
            this.personDetailsControl1.EditPhone = "???";
            this.personDetailsControl1.Location = new System.Drawing.Point(18, 158);
            this.personDetailsControl1.Name = "personDetailsControl1";
            this.personDetailsControl1.Size = new System.Drawing.Size(1216, 422);
            this.personDetailsControl1.TabIndex = 2;
            // 
            // ctrlPersonDetailsWithFilterBy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.personDetailsControl1);
            this.Controls.Add(this.gbFilters);
            this.Name = "ctrlPersonDetailsWithFilterBy";
            this.Size = new System.Drawing.Size(1261, 594);
            this.gbFilters.ResumeLayout(false);
            this.gbFilters.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.TextBox texFilterBy;
        private System.Windows.Forms.Label laFilterBy;
        private System.Windows.Forms.ComboBox comboManagePersons;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnFind;
        private Controls.ctrlPersonDetailsControl personDetailsControl1;
    }
}
