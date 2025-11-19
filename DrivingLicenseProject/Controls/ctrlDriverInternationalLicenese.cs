using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class ctrlDriverInternationalLicenese : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicensesBusines _InternationalLicense;

        public ctrlDriverInternationalLicenese()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {

            try
            {
                // Ensure the path is not null or empty before loading the image
                if (!string.IsNullOrEmpty(_InternationalLicense.DriverInfo.PersonInfo.ImagePath) && File.Exists(_InternationalLicense.DriverInfo.PersonInfo.ImagePath))
                {
                    // Load the image from the file path
                    pbPersonImage.Image = Image.FromFile(_InternationalLicense.DriverInfo.PersonInfo.ImagePath);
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

        public void LoadInfo(int InternationalLicenseID)
        {

            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicensesBusines.Find(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();



            lblIsActive.Text = _InternationalLicense.IsActive == 1 ? "Yes" : "No";
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblFullName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.DriverInfo.PersonInfo.DateOfBirth);

            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_InternationalLicense.ExpirationDate);

            _LoadPersonImage();

        }

    }
}
