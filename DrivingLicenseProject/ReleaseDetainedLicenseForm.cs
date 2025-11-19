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
    public partial class ReleaseDetainedLicenseForm : Form
    {

        private int _OldLocalLicenseID = 0;
        private clsLicensesBusines _License;
        public ReleaseDetainedLicenseForm()
        {
            InitializeComponent();
        }

        public ReleaseDetainedLicenseForm(int LicenseID)
        {
            InitializeComponent();
            _OldLocalLicenseID= LicenseID;  
            ctrlDriverLiceneseWithFilterBy1.LoadLicenseIDInfo(LicenseID);

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            int ApplicationID = -1;

            _OldLocalLicenseID = ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();
            _License = clsLicensesBusines.Find(_OldLocalLicenseID);


            if( _License != null )
            {

                if (!_License.IsDetained)
                {
                    MessageBox.Show("Selected License is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                if (MessageBox.Show("Are you sure you want to release this detained  license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }


                bool IsReleased = _License.ReleaseDetainedLicense(clsGlobalInstances.CurrentUser.UserID, ref ApplicationID);

                if (!IsReleased)
                {
                    MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnRelease.Enabled = false;
                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = true;

                lblApplicationID.Text = ApplicationID.ToString();
                lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserName;
                lblLicenseID.Text = _OldLocalLicenseID.ToString();
                lblApplicationFees.Text = clsApplicationTypesBusines.Find((int)clsApplicationsBusines.enApplicationType
                    .ReleaseDetainedDrivingLicsense).ApplicationFees.ToString();

                lblDetainID.Text = _License.DetainedInfo.DetainID.ToString();
                lblFineFees.Text = _License.DetainedInfo.FineFees.ToString();
                lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();

                return;
            }
            MessageBox.Show("Search License first.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);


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
