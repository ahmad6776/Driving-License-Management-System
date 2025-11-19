namespace DrivingLicenseProject
{
    partial class UpdatePersonForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdatePersonForm));
            this.addNewPerson1 = new DrivingLicenseProject.ctrlPersonControl();
            this.SuspendLayout();
            // 
            // addNewPerson1
            // 
            this.addNewPerson1.EditAddNewPersonLabelText = "Update Person";
            this.addNewPerson1.EditAddressText = "";
            this.addNewPerson1.EditComboCountry = "System.Data.DataRowView";
            this.addNewPerson1.EditDateOfBirth = new System.DateTime(2006, 9, 25, 19, 18, 29, 584);
            this.addNewPerson1.EditEmailText = "";
            this.addNewPerson1.EditFirstNameText = "";
            this.addNewPerson1.EditGendor = "Female";
            this.addNewPerson1.EditImage = ((System.Drawing.Image)(resources.GetObject("addNewPerson1.EditImage")));
            this.addNewPerson1.EditLaNaText = "N/A";
            this.addNewPerson1.EditLastName = "";
            this.addNewPerson1.EditNationalNoText = "";
            this.addNewPerson1.EditPhoneText = "";
            this.addNewPerson1.EditSecondNameText = "";
            this.addNewPerson1.EditThirdNameText = "";
            this.addNewPerson1.Location = new System.Drawing.Point(12, 12);
            this.addNewPerson1.Name = "addNewPerson1";
            this.addNewPerson1.Size = new System.Drawing.Size(1075, 597);
            this.addNewPerson1.TabIndex = 0;
            // 
            // UpdatePersonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 631);
            this.Controls.Add(this.addNewPerson1);
            this.Name = "UpdatePersonForm";
            this.Text = "UpdatePersonForm";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlPersonControl addNewPerson1;
    }
}