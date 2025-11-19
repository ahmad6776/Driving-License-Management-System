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
    public partial class TakeTestForm : Form
    {

        private int _ApplicationID = 0;
        private int _TestAppointmentID = 0;
        clsGlobalInstances.enTestType _enTestType;
        private clsTestsBusines _Test;
        clsTestAppointmentsBusines _TestAppointment;

        public TakeTestForm(int applicationID, clsGlobalInstances.enTestType enTestType, int TestAppointmentID = 0)
        {
            InitializeComponent();
            _ApplicationID = applicationID;
            _TestAppointmentID = TestAppointmentID;
            _enTestType = enTestType;
        }

        private void RetakeTestForm_Load(object sender, EventArgs e)
        {
            // from here also we go to Update the appointment to make it locked if all things are good
            generalTestForm1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID,_enTestType, _TestAppointmentID);
        }

        private void btnAddPersonSave_Click(object sender, EventArgs e)
        {
            _Test = new clsTestsBusines();

            _Test.TestAppointment = _TestAppointmentID;
            _Test.Notes = txtNotes.Text;
            _Test.CreatedByUserID = clsGlobalInstances.CurrentUser.UserID;
       
            if (rbPass.Checked)
                _Test.TestResult = 1;
            else
            {
                _Test.TestResult = 0;
                clsGlobalInstances.FlagVisonTestPassOrNot = false;
                clsGlobalInstances.FlageWriteTestPassOrNot = false;
                clsGlobalInstances.FlageStreetTestPassOrNot = false;

            }

            // To save the result of the test to use it in ListTestAppointmentsForm
            clsGlobalInstances.TestResult = (short)(rbPass.Checked ? 1 : 0);

            if (_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);                              
                btnSave.Enabled = false;

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
