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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DrivingLicenseProject
{
    public partial class LicenseReplacementForm : Form
    {
        private int _OldLocalLicenseID = 0;
        private clsLicensesBusines _localLicense;

        public LicenseReplacementForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool FillFormAfterRenewLicense()
        {
            if (_localLicense != null)
            {

                clsApplicationsBusines Application = clsApplicationsBusines.Find(_localLicense.ApplicationID);

                float ApplicationPaidFees = Application.PaidFees;
                float TotalFees = ApplicationPaidFees + _localLicense.PaidFees;

                lblApplicationID.Text = Application.ApplicationID.ToString();
                lblApplicationDate.Text = clsFormat.DateToShort(Application.ApplicationDate);
                lblApplicationFees.Text = Application.PaidFees.ToString();

                lblReplacedLicenseID.Text = _localLicense.LicenseID.ToString();
                lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserID.ToString();
                lblOldLicenseID.Text = _OldLocalLicenseID.ToString();

                llShowLicenseHistory.Enabled = true;
                llShowLicenseInfo.Enabled = true;
                btnIssueReplace.Enabled = false;

                MessageBox.Show("Licensed Renewed Successfully with ID=" + _localLicense.LicenseID.ToString()
                    , "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;

            }

            return false;

        }

        private void btnIssueReplace_Click(object sender, EventArgs e)
        {
            ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();

            _OldLocalLicenseID = ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();

            _localLicense = clsLicensesBusines.Find(_OldLocalLicenseID);

            if(_localLicense.IsActive != 1)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                   , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplace.Enabled = false;
                return;
            }

            if (rbDamagedLicense.Checked)
            {
                _localLicense = _localLicense.Replace(clsLicensesBusines.enIssueReason.DamagedReplacement, clsGlobalInstances.CurrentUser.UserID);
            }

            else 
            {
                _localLicense = _localLicense.Replace(clsLicensesBusines.enIssueReason.LostReplacement, clsGlobalInstances.CurrentUser.UserID);
            }


            if (FillFormAfterRenewLicense())
                return;


            MessageBox.Show("Faild to Replacement the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            ShowPersonLicenseHistoryForm showPersonLicenseHistory = new ShowPersonLicenseHistoryForm(Driver.PersonID, Driver.DriverID);
            showPersonLicenseHistory.ShowDialog();
        }

        private void LicenseReplacementForm_Load(object sender, EventArgs e)
        {
            lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserID.ToString();
        }

        private void RadioButton_CheckedChanged()
        {
            if (rbDamagedLicense.Checked)
            {
                lblApplicationFees.Text = "5";
                return;
            }

            if (rbLostLicense.Checked)
            {
                lblApplicationFees.Text = "10";
                return;
            }

        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton_CheckedChanged();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton_CheckedChanged();
        }
    }
}
