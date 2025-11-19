namespace DrivingLicenseProject
{
    partial class PersonDetailsForm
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
            this.personDetailsControl1 = new DrivingLicenseProject.Controls.ctrlPersonDetailsControl();
            this.SuspendLayout();
            // 
            // personDetailsControl1
            // 
            this.personDetailsControl1.EditAddress = "Address Info";
            this.personDetailsControl1.EditDateOfBirth = "Date Of Birth Info";
            this.personDetailsControl1.EditEmail = "Email Info";
            this.personDetailsControl1.EditFullName = "Full Name";
            this.personDetailsControl1.EditGendor = "Gendor Info";
           // this.personDetailsControl1.EditNationalCountryID = "Country Info";
            this.personDetailsControl1.EditNationalNo = "National Info";
            this.personDetailsControl1.EditPersonID = "Person ID :";
            this.personDetailsControl1.EditPhone = "Phone Info";
            this.personDetailsControl1.Location = new System.Drawing.Point(12, 12);
            this.personDetailsControl1.Name = "personDetailsControl1";
            this.personDetailsControl1.Size = new System.Drawing.Size(1219, 477);
            this.personDetailsControl1.TabIndex = 0;
            // 
            // PersonDetailsForm
            // 
            this.ClientSize = new System.Drawing.Size(1243, 498);
            this.Controls.Add(this.personDetailsControl1);
            this.Name = "PersonDetailsForm";
            this.ResumeLayout(false);

        }


        #endregion

        private Controls.ctrlPersonDetailsControl personDetailsControl1;
    }
}