using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class ctrlDriverLiceneseWithFilterBy : UserControl
    {
        public event EventHandler LicenseSearched;
        public ctrlDriverLiceneseWithFilterBy()
        {
            InitializeComponent();
        }

        private void FindNow()
        {
            ctrlDriverLicenseInfo1.LoadInfo(int.Parse(txtLicenseID.Text));

            LicenseSearched?.Invoke(this, EventArgs.Empty);

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
          

            FindNow();
        }

        public void LoadLicenseIDInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            gbFilters.Enabled = false;
            FindNow();
        }

        public int GetLocalLicense()
        {           
            return ctrlDriverLicenseInfo1.GetLocalLicense();
        }

        public int GetDriverID()
        {
            return ctrlDriverLicenseInfo1.GetDriverID();
        }

        public string GetIsActive()
        {
            return ctrlDriverLicenseInfo1.GetIsActive();
        }

        public int GetPersonIDByDriverInfo()
        {
            return ctrlDriverLicenseInfo1.GetPersonIDByDriverInfo();
        }

       
        private void ctrlDriverLiceneseWithFilterBy_Load(object sender, EventArgs e)
        {
            txtLicenseID.Select();
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicenseID.Text))
            {
                errorProvider1.SetError(txtLicenseID, "This field is required.");
                e.Cancel = true; // Prevent the user from leaving the control
            }
            else if (!int.TryParse(txtLicenseID.Text, out _))
            {
                errorProvider1.SetError(txtLicenseID, "Please enter a valid number.");
                e.Cancel = true; // Prevent the user from leaving the control
            }
            else
            {
                errorProvider1.SetError(txtLicenseID, ""); // Clear the error if valid
            }
        }
    }
}
