using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DrivingLicenseProject
{
    public partial class Main : Form
    {      
        LogInScreenForm _logInScreenForm;
        ChangePasswordForm passwordForm = new ChangePasswordForm();

        public Main(LogInScreenForm frm)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            _logInScreenForm = frm; 
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form PeopleForm = new PeopleForm();
            PeopleForm.ShowDialog();
        }

        private void ShowLoginScreen()
        {
           _logInScreenForm.Show();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Flushing out of the user
            clsGlobalInstances.CurrentUser = null;           
            ShowLoginScreen();
            this.Close();         
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageUsersForm manageUsers = new ManageUsersForm();
            manageUsers.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
            _logInScreenForm.Dispose();
        }

        private void SetUserInfo()
        {
            clsGlobalInstances.user.UserID = clsGlobalInstances.CurrentUser.GetUserID().ToString();
            clsGlobalInstances.user.UserName = clsGlobalInstances.CurrentUser.UserName;
            clsGlobalInstances.user.IsActive = clsGlobalInstances.CurrentUser.IsActive;
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetUserInfo();
            UserInfoForm userInfoForm = new UserInfoForm(clsGlobalInstances.CurrentUser.PersonID);            
            userInfoForm.ShowDialog();
        }

        private void SetUserDataForChangePasswordForm()
        {
            passwordForm.SendPersonData(clsGlobalInstances.CurrentUser.PersonID);
            SetUserInfo();
            passwordForm.SendUserData(clsGlobalInstances.user);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobalInstances.ChangePasswordFormShowFlag = true;
            SetUserDataForChangePasswordForm();         
            passwordForm.ShowDialog();
        }
      
        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageApplicationTypesForm manageApplicationTypesForm = new ManageApplicationTypesForm();
            manageApplicationTypesForm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageTestTypesForm manageTestTypesForm = new ManageTestTypesForm();
            manageTestTypesForm.ShowDialog();
        }

        private void locaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplicationsForm LocalLicense = new LocalDrivingLicenseApplicationsForm();
            LocalLicense.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DriversForm driversForm = new DriversForm();
            driversForm.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageInternationalLicenseForm manageInternationalLicenseForm = new ManageInternationalLicenseForm();
            manageInternationalLicenseForm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InternationalLiceneseIssueForm internationalLiceneseIssueForm = new InternationalLiceneseIssueForm();
            internationalLiceneseIssueForm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RenewLicenseApplicationForm renewLicenseApplicationForm = new RenewLicenseApplicationForm();
            renewLicenseApplicationForm.ShowDialog();
        }

        private void replacementForDamgedOrLostLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LicenseReplacementForm replacementForm = new LicenseReplacementForm();
            replacementForm.ShowDialog();
        }

       
        private void detainLicenseToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DetainLicenseForm detainLicenseForm = new DetainLicenseForm();
            detainLicenseForm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm releaseDetainedLicenseForm = new ReleaseDetainedLicenseForm();
            releaseDetainedLicenseForm.ShowDialog();
        }

        private void manageDetainedLicensesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ManageDetainedLicensesForm  manageDetainedLicensesForm = new ManageDetainedLicensesForm();
            manageDetainedLicensesForm.ShowDialog();
        }

        private void releaseDetainedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm releaseDetainedLicenseForm= new ReleaseDetainedLicenseForm();
            releaseDetainedLicenseForm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplicationsForm localDrivingLicenseApplicationInfoFrm = new LocalDrivingLicenseApplicationsForm();
            localDrivingLicenseApplicationInfoFrm.ShowDialog();
        }
    }
}
