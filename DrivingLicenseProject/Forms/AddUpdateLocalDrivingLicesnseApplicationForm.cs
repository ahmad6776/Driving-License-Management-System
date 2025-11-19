using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class AddUpdateLocalDrivingLicesnseApplicationForm : Form
    {
        clsLicenseClassesBusines licenseClass;
        clsLocalDrivingLicenseApplication_ViewBusiness LocalDrivingLicense;
        private int _SelectedPersonID = -1;


        public AddUpdateLocalDrivingLicesnseApplicationForm()
        {
            InitializeComponent();
        }

        private void _FillLicenseClassesInComoboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClassesBusines.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                comboLicenseClasses.Items.Add(row["ClassName"]);
            }
        }


        private void btnAddPersonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddUpdateLocalDrivingLicesnseApplicationForm_Load(object sender, EventArgs e)
        {
            _FillLicenseClassesInComoboBox();
        }

        private void SetLoginDeteails()
        {
           // laCreatedByInfo.Text = clsGlobalInstances.CurrentUser.UserName;
            laApplicationDateInfo.Text = DateTime.Today.ToShortDateString();
            comboLicenseClasses.Enabled = true;            
            btnSave.Enabled = true;
        }

        private bool CheckUserExist()
        {

            switch (ctrlPersonDetailsWithFilterBy1.GetComboManagePersons.SelectedIndex)
            {
                case 1:
                    if (clsUsersBusines.isUserExistForPersonID(int.Parse(ctrlPersonDetailsWithFilterBy1.EditTextFilterByText)))
                        return true;
                    break;

                case 2:
                    if (clsUsersBusines.IsUserExistForNationalNo(ctrlPersonDetailsWithFilterBy1.EditTextFilterByText))
                        return true;
                    break;
            }


            return false;
        }


        private bool CheckPersonAndApplicationTypeIsExist()
        {

            switch (ctrlPersonDetailsWithFilterBy1.GetComboManagePersons.SelectedIndex)
            {
                // person id
                case 1:
                    if (clsApplicationsBusines.isApplicationExistBythePersonIDAndApplicationTypeID(int.Parse(ctrlPersonDetailsWithFilterBy1.EditTextFilterByText)
                        ,comboLicenseClasses.SelectedIndex))
                        return true;
                    break;

                // national no
                case 2:
                    if (clsApplicationsBusines.isApplicationExistBythePersonIDAndApplicationTypeID(int.Parse(ctrlPersonDetailsWithFilterBy1.GetPersonID())
                         , comboLicenseClasses.SelectedIndex))
                        return true;
                    break;
            }


            return false;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            try
            {
                if (ctrlPersonDetailsWithFilterBy1.EditTextFilterByText != "")
                {

                    SetLoginDeteails();
                    tabCtrlAddLocalApplicationInfo.SelectedIndex = 1;
              
                }

                else
                    MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error check your information about the person", "Choose a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);

                EventLog.WriteEntry(clsGlobalInstances.sourceName, "Error check your information about the person", EventLogEntryType.Error);
            }

        }



/*        private void btnNext_Click(object sender, EventArgs e)
        {

            try
            {
                if (ctrlPersonDetailsWithFilterBy1.EditTextFilterByText != "")
                {


                    if (CheckUserExist())
                    {
                        SetLoginDeteails();
                        tabCtrlAddLocalApplicationInfo.SelectedIndex = 1;
                    }

                    else                  
                        MessageBox.Show("User Dosen't exist, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    

                }

                else
                    MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error check your information about the person", "Choose a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
*/


        private void btnSave_Click(object sender, EventArgs e)
        {

            if (CheckPersonAndApplicationTypeIsExist())
            {

                MessageBox.Show("this Person has already application of this type", "Application Type", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            int LicenseClassID = clsLicenseClassesBusines.Find(comboLicenseClasses.Text).LicenseClassID;
            int ActiveApplicationID = clsApplicationsBusines.GetActiveApplicationIDForLicenseClass(int.Parse(ctrlPersonDetailsWithFilterBy1.GetPersonID()), clsApplicationsBusines.enApplicationType.NewDrivingLicense, LicenseClassID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboLicenseClasses.Focus();
                return;
            }


            LocalDrivingLicense = new clsLocalDrivingLicenseApplication_ViewBusiness();

            LocalDrivingLicense.ApplicantPersonID = int.Parse(ctrlPersonDetailsWithFilterBy1.GetPersonID());
            LocalDrivingLicense.ApplicationDate = DateTime.Now;
            LocalDrivingLicense.ApplicationTypeID = 1;
            LocalDrivingLicense.ApplicationStatus = clsApplicationsBusines.enApplicationStatus.New;
            LocalDrivingLicense.LastStatusDate = DateTime.Now;
            LocalDrivingLicense.PaidFees = Convert.ToSingle(laApplicationFeesInfo.Text);
            LocalDrivingLicense.CreatedByUserID = 1;  //clsGlobalInstances.CurrentUser.UserID;
            LocalDrivingLicense.LicenseClassID = LicenseClassID;

            if(LocalDrivingLicense.Save())
            {
                laDIApplicationIDInfo.Text = LocalDrivingLicense.LocalDrivingLicenseApplicationID.ToString();
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
