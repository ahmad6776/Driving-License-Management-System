namespace DrivingLicenseProject
{
    partial class ShowPersonLicenseHistoryForm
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
            this.ctrlDriverLiceneses1 = new DrivingLicenseProject.ctrlDriverLiceneses();
            this.ctrlPersonDetailsWithFilterBy1 = new DrivingLicenseProject.ctrlPersonDetailsWithFilterBy();
            this.SuspendLayout();
            // 
            // ctrlDriverLiceneses1
            // 
            this.ctrlDriverLiceneses1.Location = new System.Drawing.Point(12, 613);
            this.ctrlDriverLiceneses1.Name = "ctrlDriverLiceneses1";
            this.ctrlDriverLiceneses1.Size = new System.Drawing.Size(1269, 361);
            this.ctrlDriverLiceneses1.TabIndex = 3;
            // 
            // ctrlPersonDetailsWithFilterBy1
            // 
            this.ctrlPersonDetailsWithFilterBy1.EditTextFilterByText = "";
            this.ctrlPersonDetailsWithFilterBy1.Location = new System.Drawing.Point(12, 10);
            this.ctrlPersonDetailsWithFilterBy1.Name = "ctrlPersonDetailsWithFilterBy1";
            this.ctrlPersonDetailsWithFilterBy1.Size = new System.Drawing.Size(1255, 609);
            this.ctrlPersonDetailsWithFilterBy1.TabIndex = 1;
            // 
            // ShowPersonLicenseHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1285, 968);
            this.Controls.Add(this.ctrlDriverLiceneses1);
            this.Controls.Add(this.ctrlPersonDetailsWithFilterBy1);
            this.Name = "ShowPersonLicenseHistoryForm";
            this.Text = "ShowPersonLicenseHistoryForm";
            this.Load += new System.EventHandler(this.ShowPersonLicenseHistoryForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private ctrlPersonDetailsWithFilterBy ctrlPersonDetailsWithFilterBy1;
        private ctrlDriverLiceneses ctrlDriverLiceneses1;
    }
}