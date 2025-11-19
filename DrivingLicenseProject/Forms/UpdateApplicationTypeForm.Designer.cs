namespace DrivingLicenseProject
{
    partial class UpdateApplicationTypeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateApplicationTypeForm));
            this.laUpdateApplicationType = new System.Windows.Forms.Label();
            this.laID = new System.Windows.Forms.Label();
            this.laTitle = new System.Windows.Forms.Label();
            this.laFees = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.textFees = new Syncfusion.Windows.Forms.Tools.TextBoxExt();
            this.textTitle = new Syncfusion.Windows.Forms.Tools.TextBoxExt();
            this.laIDInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.textFees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textTitle)).BeginInit();
            this.SuspendLayout();
            // 
            // laUpdateApplicationType
            // 
            this.laUpdateApplicationType.AutoSize = true;
            this.laUpdateApplicationType.Font = new System.Drawing.Font("Amiri Quran", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laUpdateApplicationType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(70)))), ((int)(((byte)(87)))));
            this.laUpdateApplicationType.Location = new System.Drawing.Point(69, 9);
            this.laUpdateApplicationType.Name = "laUpdateApplicationType";
            this.laUpdateApplicationType.Size = new System.Drawing.Size(356, 83);
            this.laUpdateApplicationType.TabIndex = 17;
            this.laUpdateApplicationType.Text = "Update Application Type";
            // 
            // laID
            // 
            this.laID.AutoSize = true;
            this.laID.Font = new System.Drawing.Font("Liberation Sans", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laID.Location = new System.Drawing.Point(12, 118);
            this.laID.Name = "laID";
            this.laID.Size = new System.Drawing.Size(36, 19);
            this.laID.TabIndex = 18;
            this.laID.Text = "ID :";
            // 
            // laTitle
            // 
            this.laTitle.AutoSize = true;
            this.laTitle.Font = new System.Drawing.Font("Liberation Sans", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTitle.Location = new System.Drawing.Point(12, 169);
            this.laTitle.Name = "laTitle";
            this.laTitle.Size = new System.Drawing.Size(53, 19);
            this.laTitle.TabIndex = 19;
            this.laTitle.Text = "Title :";
            // 
            // laFees
            // 
            this.laFees.AutoSize = true;
            this.laFees.Font = new System.Drawing.Font("Liberation Sans", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFees.Location = new System.Drawing.Point(14, 223);
            this.laFees.Name = "laFees";
            this.laFees.Size = new System.Drawing.Size(62, 19);
            this.laFees.TabIndex = 20;
            this.laFees.Text = "Fees : ";
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(82, 263);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(116, 57);
            this.btnClose.TabIndex = 42;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnAddPersonClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.SystemColors.InfoText;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(204, 263);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 57);
            this.btnSave.TabIndex = 41;
            this.btnSave.Text = "Save";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // textFees
            // 
            this.textFees.BeforeTouchSize = new System.Drawing.Size(237, 22);
            this.textFees.Location = new System.Drawing.Point(82, 223);
            this.textFees.Name = "textFees";
            this.textFees.Size = new System.Drawing.Size(238, 22);
            this.textFees.TabIndex = 44;
            // 
            // textTitle
            // 
            this.textTitle.BeforeTouchSize = new System.Drawing.Size(237, 22);
            this.textTitle.Location = new System.Drawing.Point(83, 169);
            this.textTitle.Name = "textTitle";
            this.textTitle.Size = new System.Drawing.Size(237, 22);
            this.textTitle.TabIndex = 43;
            // 
            // laIDInfo
            // 
            this.laIDInfo.AutoSize = true;
            this.laIDInfo.Font = new System.Drawing.Font("Liberation Sans", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laIDInfo.Location = new System.Drawing.Point(79, 118);
            this.laIDInfo.Name = "laIDInfo";
            this.laIDInfo.Size = new System.Drawing.Size(39, 19);
            this.laIDInfo.TabIndex = 45;
            this.laIDInfo.Text = "???";
            // 
            // UpdateApplicationTypeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 341);
            this.Controls.Add(this.laIDInfo);
            this.Controls.Add(this.textFees);
            this.Controls.Add(this.textTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.laFees);
            this.Controls.Add(this.laTitle);
            this.Controls.Add(this.laID);
            this.Controls.Add(this.laUpdateApplicationType);
            this.Name = "UpdateApplicationTypeForm";
            this.Text = "UpdateApplicationTypeForm";
            ((System.ComponentModel.ISupportInitialize)(this.textFees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textTitle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label laUpdateApplicationType;
        protected System.Windows.Forms.Label laID;
        protected System.Windows.Forms.Label laTitle;
        protected System.Windows.Forms.Label laFees;
        protected System.Windows.Forms.Button btnClose;
        protected System.Windows.Forms.Button btnSave;
        protected Syncfusion.Windows.Forms.Tools.TextBoxExt textFees;
        protected Syncfusion.Windows.Forms.Tools.TextBoxExt textTitle;
        protected System.Windows.Forms.Label laIDInfo;
    }
}