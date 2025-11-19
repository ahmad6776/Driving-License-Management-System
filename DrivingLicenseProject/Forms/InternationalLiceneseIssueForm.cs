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
    public partial class InternationalLiceneseIssueForm : Form
    {
        private int _LocaLiceneseID = 0;
        private clsInternationalLicensesBusines _internationalLicenses;


        public InternationalLiceneseIssueForm()
        {
            InitializeComponent();

            //subscribe to the event
            ctrlDriverLiceneseWithFilterBy1.LicenseSearched += CtrlDriverLiceneseWithFilterBy1_LicenseSearched;
        }


        private void CtrlDriverLiceneseWithFilterBy1_LicenseSearched(object sender, EventArgs e)
        {
            _LocaLiceneseID = ctrlDriverLiceneseWithFilterBy1.GetLocalLicense();
            lblLocalLicenseID.Text = _LocaLiceneseID.ToString();
        }

        private void InternationalLiceneseIssueForm_Load(object sender, EventArgs e)
        {
            clsApplicationTypesBusines applicationType = clsApplicationTypesBusines.Find((int) clsApplicationsBusines.enApplicationType.NewInternationalLicense);

            lblApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblIssueDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(1));
            lblCreatedByUser.Text = clsGlobalInstances.CurrentUser.UserName;
            lblFees.Text = applicationType.ApplicationFees.ToString();          
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {

            if (clsInternationalLicensesBusines.IsInternationalLicenseExistByInternationalLicenseID(_LocaLiceneseID))
            {
                MessageBox.Show("This Driver has already international license", "license Exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (clsInternationalLicensesBusines.IsInternationalLiceneseExistByDriverID(ctrlDriverLiceneseWithFilterBy1.GetDriverID()))
            {
                MessageBox.Show("Faild to Issue International License this driver has already exist one", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _internationalLicenses = new clsInternationalLicensesBusines();

            _internationalLicenses.ApplicantPersonID = ctrlDriverLiceneseWithFilterBy1.GetPersonIDByDriverInfo();
            _internationalLicenses.IssueDate = DateTime.Parse(lblIssueDate.Text);
            _internationalLicenses.ExpirationDate = DateTime.Parse(lblExpirationDate.Text);
            _internationalLicenses.CreatedByUserID = clsGlobalInstances.CurrentUser.UserID;
            _internationalLicenses.DriverID = ctrlDriverLiceneseWithFilterBy1.GetDriverID();
            _internationalLicenses.IssuedUsingLocalLicenseID = _LocaLiceneseID;
            _internationalLicenses.ApplicationDate = DateTime.Now;
            _internationalLicenses.ApplicationStatus = clsApplicationsBusines.enApplicationStatus.Completed;
            _internationalLicenses.PaidFees = clsApplicationTypesBusines.Find((int)clsApplicationsBusines.enApplicationType.NewInternationalLicense).ApplicationFees;

            if (ctrlDriverLiceneseWithFilterBy1.GetIsActive() == "Yes")
                _internationalLicenses.IsActive = 1;
            else
                _internationalLicenses.IsActive = 0;

           if(_internationalLicenses.Save())
            {
                MessageBox.Show("International License Issued Successfully with ID=" + _internationalLicenses.InternationalLicenseID.ToString()
                    ,"License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblInternationalLicenseID.Text = _internationalLicenses.InternationalLicenseID.ToString();
                lblApplicationID.Text = _internationalLicenses.ApplicationID.ToString();

                btnIssue.Enabled = false;
                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = true;
            }
            else
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowPersonLicenseHistoryForm showPersonLicenseHistoryForm = new ShowPersonLicenseHistoryForm(ctrlDriverLiceneseWithFilterBy1.GetPersonIDByDriverInfo()
                ,ctrlDriverLiceneseWithFilterBy1.GetDriverID());
            showPersonLicenseHistoryForm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InternationalLiceneseInfoForm liceneseInfoForm = new InternationalLiceneseInfoForm(_internationalLicenses.InternationalLicenseID);
            liceneseInfoForm.ShowDialog();  
        }

       
    }
}
