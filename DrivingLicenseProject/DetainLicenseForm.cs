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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DrivingLicenseProject
{
    public partial class DetainLicenseForm : Form
    {
        private int _OldLocalLicenseID = 0;
        private clsLicensesBusines _License;
        private int _DetainID = 0;
        public DetainLicenseForm()
        {
            InitializeComponent();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {

            // Clear any previous errors
            errorProvider1.Clear();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(texFineFees.Text))
            {
                errorProvider1.SetError(texFineFees, "This field is required.");
                isValid = false;
            }

            // The _ character in C# is a discard. It means "I don't need this value, just ignore it."
            else if (!int.TryParse(texFineFees.Text, out _ )) 
            {
                errorProvider1.SetError(texFineFees, "Please enter a valid number.");
                isValid = false;
            }


            // Exit the method if validation fails
            if (!isValid)
            {
                return; // Exit the method if validation fails
            }

            if (MessageBox.Show("Are you sure you want to Detain the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }



            _OldLocalLicenseID = ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();
            _License = clsLicensesBusines.Find(_OldLocalLicenseID);


            if (_License.IsDetained)
            {
                MessageBox.Show("License is already detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            
            _DetainID = _License.Detain(Convert.ToSingle(texFineFees.Text),clsGlobalInstances.CurrentUser.UserID);

            MessageBox.Show("License Detained Successfully with ID=" + _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            texFineFees.Enabled = false;
            llShowLicenseHistory.Enabled = true;
            llShowLicenseInfo.Enabled = true;  


            lblDetainID.Text = _DetainID.ToString();
            lblLicenseID.Text = _OldLocalLicenseID.ToString();
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserName;



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsDriversBusines Driver = clsDriversBusines.Find(_License.DriverID);

            ShowPersonLicenseHistoryForm showPersonLicenseHistory = new ShowPersonLicenseHistoryForm(Driver.PersonID, Driver.DriverID);
            showPersonLicenseHistory.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DriverLicenseForm driverLicenseForm = new DriverLicenseForm(_License.LicenseID);
            driverLicenseForm.ShowDialog();
        }
    }
}
