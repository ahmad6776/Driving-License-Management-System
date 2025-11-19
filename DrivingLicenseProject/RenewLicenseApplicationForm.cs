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
    public partial class RenewLicenseApplicationForm : Form
    {
        private int _OldLocalLicenseID = 0;
        private clsLicensesBusines _localLicense;
        public RenewLicenseApplicationForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckForLicenseBeforeRenew()
        {
            if (_localLicense.ExpirationDate > DateTime.Now)
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + _localLicense.ExpirationDate.ToString("dd/MMM/yyyy"), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return true;
            }

            if (_localLicense.IsActive == 0)
            {
                MessageBox.Show("Selected License is not active. ", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return true;
            }

            return false;
        }

        private bool FillFormAfterRenewLicense()
        {
            if (_localLicense != null)
            {

                clsApplicationsBusines Application = clsApplicationsBusines.Find(_localLicense.ApplicationID);

                float ApplicationPaidFees = Application.PaidFees;
                float TotalFees = ApplicationPaidFees + _localLicense.PaidFees;

                lblApplicationID.Text = _localLicense.ApplicationID.ToString();
                lblApplicationFees.Text = _localLicense.PaidFees.ToString();
                lblIssueDate.Text = clsFormat.DateToShort(_localLicense.IssueDate);
                lblExpirationDate.Text = clsFormat.DateToShort(_localLicense.ExpirationDate);
                lblApplicationDate.Text = clsFormat.DateToShort(Application.ApplicationDate);
                lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserName;
                txtNotes.Text = _localLicense.Notes.ToString();
                lblOldLicenseID.Text = _OldLocalLicenseID.ToString();
                lblRenewLicenseID.Text = _localLicense.LicenseID.ToString();
                lblLicenseFees.Text = _localLicense.PaidFees.ToString();
                lblApplicationFees.Text = ApplicationPaidFees.ToString();
                lblTotalFees.Text = TotalFees.ToString();

                llShowLicenseHistory.Enabled = true;
                llShowLicenseInfo.Enabled = true;
                btnRenew.Enabled = false;

                MessageBox.Show("Licensed Renewed Successfully with ID=" + _localLicense.LicenseID.ToString()
                    , "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            return false;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            _OldLocalLicenseID = ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();

             _localLicense = clsLicensesBusines.Find(_OldLocalLicenseID);

            if(CheckForLicenseBeforeRenew())
                return;


           _localLicense = _localLicense.RenewLicense(txtNotes.Text,clsGlobalInstances.CurrentUser.UserID);

            if (FillFormAfterRenewLicense())
                return;


            MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
                

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DriverLicenseForm driverLicenseForm = new DriverLicenseForm(_localLicense.LicenseID);
            driverLicenseForm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsDriversBusines Driver = clsDriversBusines.Find(_localLicense.DriverID);

            ShowPersonLicenseHistoryForm showPersonLicenseHistory = new ShowPersonLicenseHistoryForm(Driver.PersonID,Driver.DriverID);
            showPersonLicenseHistory.ShowDialog();
        }
    }
}
