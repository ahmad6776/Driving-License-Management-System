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
using static System.Net.Mime.MediaTypeNames;

namespace DrivingLicenseProject
{
    public partial class IssueDrivingLicenseForm : Form
    {

        int _ApplicationID = 0;
        clsGlobalInstances.enTestType _enTestType;
        clsApplicationsBusines _Application;
        private clsLocalDrivingLicenseApplication_ViewBusiness _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID;

        public IssueDrivingLicenseForm(int ApplicationID, clsGlobalInstances.enTestType enTestType, int localDrivingLicenseApplicationID)
        {
            _ApplicationID = ApplicationID;
            InitializeComponent();
            _enTestType = enTestType;
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void IssueDrivingLicenseForm_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID);         
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);



            // chcek if the driver is exist
            if (clsDriversBusines.isDriverExistByPersonID(_LocalDrivingLicenseApplication.ApplicantPersonID))
            {
                MessageBox.Show("Licenese Driver is already exist", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsDriversBusines driver = new clsDriversBusines();


            driver.PersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
            driver.CreatedByUserID = clsGlobalInstances.CurrentUser.UserID;
            driver.CreatedDate = DateTime.Now;


            if (driver.Save())
            {
                MessageBox.Show("License Issued Successfully",
                 "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                MessageBox.Show("License Was not Issued ! ",
               "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
