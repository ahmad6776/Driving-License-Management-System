using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private clsLicensesBusines _License;

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {          

            try
            {
                // Ensure the path is not null or empty before loading the image
                if (!string.IsNullOrEmpty(_License.DriverInfo.PersonInfo.ImagePath) && File.Exists(_License.DriverInfo.PersonInfo.ImagePath))
                {
                    // Load the image from the file path
                    pbPersonImage.Image = Image.FromFile(_License.DriverInfo.PersonInfo.ImagePath);
                }
                else
                {
                    if (clsGlobalInstances.ExceptionShowMessageFlag == false)
                        // Handle the case when the image path is invalid
                        MessageBox.Show("This person dosen't have image.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (Exception ex)
            {
                // Handle exceptions, such as file access issues
                MessageBox.Show($"An error occurred while loading the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        public void LoadInfo(int LicenseID)
        {

            _License = clsLicensesBusines.Find(LicenseID);

            if (_License != null)
            {

                lblClass.Text = _License.LicenseClass.ToString();
                lblLicenseID.Text = _License.LicenseID.ToString();
                lblIsActive.Text = _License.IsActive == 1 ? "Yes" : "No";
                lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;
                lblDriverID.Text = _License.DriverID.ToString();
                lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
                lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
                lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
                lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";
                lblDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
                lblIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
                lblExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
                lblIssueReason.Text = _License.IssueReasonText;

                _LoadPersonImage();
            }

            else 
            {
                MessageBox.Show("Selected License is not exist, choose an exist license."
                       , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

        }

        public int GetLocalLicense()
        {
            return int.Parse(lblLicenseID.Text);
        }

        public int GetDriverID()
        {
            return int.Parse(lblDriverID.Text);
        }

        public string GetIsActive()
        {
            return lblIsActive.Text;
        }

        public int GetPersonIDByDriverInfo()
        {            
            return _License.DriverInfo.PersonID;
        }

    }
}
