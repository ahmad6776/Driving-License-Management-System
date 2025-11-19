using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Resources;
using System.Threading.Tasks;
using System.Windows.Forms;
using DrivingLicenseProject.Properties;
using static DrivingLicenseProject.clsGlobalInstances;

namespace DrivingLicenseProject
{
    public partial class ctrlScheduleTest : UserControl
    {
        private clsLocalDrivingLicenseApplication_ViewBusiness _LocalDrivingLicenseApplication;
        private clsApplicationsBusines _Application;
        clsGlobalInstances.enTestType _enTestType;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;

        clsTestAppointmentsBusines _TestAppointment;
        private int _TestAppointmentID;

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            lblLocalDrivingLicenseAppID.Text = "[??]";
            lblDrivingClass.Text = "[???]";
            lblFees.Text = "[???]";
            lblFullName.Text = "[???]";
            lblTrial.Text = "[???]";
        }

        private void SwitchTypeChoosen(clsGlobalInstances.enTestType enTestType)
        {

            switch (enTestType)
            {

                case clsGlobalInstances.enTestType.VisionTest:
                    {
                        PicTestType.Image = Resources.icons8_vision_48;
                        lblTitle.Text = "Vision Test";
                        lblFees.Text = clsTestTypesBusines.Find((int)enTestType).TestTypeFees.ToString();
                        break;

                    }
                   

                case clsGlobalInstances.enTestType.WrittenTest:
                    {
                        PicTestType.Image = Resources.Hopstarter_Sleek_Xp_Basic_Document_Write_256;
                        lblTitle.Text = "Written Test";
                        lblFees.Text = clsTestTypesBusines.Find((int)enTestType).TestTypeFees.ToString();
                        break;

                    }

                case clsGlobalInstances.enTestType.StreetTest:
                    {
                        PicTestType.Image = Resources.Aha_Soft_Standard_City_Crossroad_plain_256;
                        lblTitle.Text = "Street Test";
                        lblFees.Text = clsTestTypesBusines.Find((int)enTestType).TestTypeFees.ToString();
                        break;

                    }
            }

        }

        public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID,clsGlobalInstances.enTestType enTestType,int TestAppointmentID)
        {
            _TestAppointment = new clsTestAppointmentsBusines();

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);
            _enTestType = enTestType;
            _TestAppointmentID = TestAppointmentID;
            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest((int)_enTestType).ToString();
            _Mode = enMode.Update;


            SwitchTypeChoosen(enTestType);

            // To fill the retake test box 
            if (gbRetakeTestInfo.Enabled == true)
                FillRetakeTestBox();


            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();

                MessageBox.Show("No Application with ApplicationID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();

            // To check if the TakeTestForm is called or not to update the appointment with the locked
            if (clsGlobalInstances.FlageTestLocked == true)
            {
                _HandleRetakeApplication();
                UpdateTestAppointment(1);          
                clsGlobalInstances.FlageTestLocked = false;
            }            

        }

        private void UpdateTestAppointment(short IsLocked = 0)
        {
            _TestAppointment = new clsTestAppointmentsBusines(_TestAppointmentID, (int)_enTestType
                , _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID, DateTime.Parse(dtpTestDate.DateTimeText)
                , float.Parse(lblFees.Text), clsGlobalInstances.CurrentUser.UserID, IsLocked, _Application.ApplicationID);

            _TestAppointment.Save();
        }

        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            lblFullName.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            lblLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = clsLicenseClassesBusines.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName;         
        }

        private bool _HandleRetakeApplication()
        {
            _Application = new clsApplicationsBusines();

            if (_Mode == enMode.AddNew)
            {
             
                _Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                _Application.ApplicationDate = DateTime.Now;
                _Application.ApplicationTypeID = (int)clsApplicationsBusines.enApplicationType.RetakeTest;
                _Application.ApplicationStatus = clsApplicationsBusines.enApplicationStatus.Completed;
                _Application.LastStatusDate = DateTime.Now;
                _Application.PaidFees = clsApplicationTypesBusines.Find((int)clsApplicationsBusines.enApplicationType.RetakeTest).ApplicationFees;
                _Application.CreatedByUserID = clsGlobalInstances.CurrentUser.UserID;

                if (!_Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to Create application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

               
            }
            _TestAppointment.RetakeTestApplicationID = _Application.ApplicationID;

            return true;
        }

        private void SaveNewTestAppointment()
        {
            _TestAppointment = new clsTestAppointmentsBusines();

            _TestAppointment.TestTypeID = (int)_enTestType;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = DateTime.Parse(dtpTestDate.DateTimeText);
            _TestAppointment.PaidFees = float.Parse(lblFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobalInstances.CurrentUser.UserID;
            _TestAppointment.Save();
        }

        private void FlagsTestsCheck()
        {

        }
 
        private void btnAddPersonSave_Click(object sender, EventArgs e)
        {

            if(!_HandleRetakeApplication())
                return;
                              
            if((clsGlobalInstances.FlageUpdateTestAppointment != true) || clsGlobalInstances.FlagVisonTestPassOrNot == false)
            {
                SaveNewTestAppointment();
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                clsGlobalInstances.FlageTestAppointment = true;
                clsGlobalInstances.FlagVisonTestPassOrNot = true;
            }

            else if (clsGlobalInstances.FlageUpdateTestAppointment == true)
            {
                UpdateTestAppointment(1);
                clsGlobalInstances.FlageTestAppointment = true;
                clsGlobalInstances.FlageUpdateTestAppointment = false;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void FillRetakeTestBox()
        {
        
            lblRetakeAppFees.Text = "5";
            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRetakeAppFees.Text)).ToString(); ;
        }

        public void EnableRetakeTestBox()
        {
            gbRetakeTestInfo.Enabled = true;

            // To retake the test 
            clsGlobalInstances.FlageUpdateTestAppointment = true;
        }

        public void DisableRetakeTestBox()
        {
            gbRetakeTestInfo.Enabled = false;
        }

        public void DisableBtnSaveAndDateTimePicker()
        {
            dtpTestDate.Enabled = false;
            btnSave.Enabled = false;
        }

        public void DeleteRetakeTestBoxAndBtnSave()
        {
            gbRetakeTestInfo.Dispose();
            btnSave.Dispose();
        }

        
    }
}
