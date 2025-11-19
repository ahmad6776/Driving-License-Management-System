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
    public partial class ScheduleTestForm : Form
    {
        private int _ApplicationID = 0;
        private int _TestAppointmentID = 0;
        clsGlobalInstances.enTestType _enTestType;

        public ScheduleTestForm(int applicationID, clsGlobalInstances.enTestType enTestType,int TestAppointmentID = 0)
        {
            InitializeComponent();
            _ApplicationID = applicationID;
            _TestAppointmentID = TestAppointmentID;
            _enTestType = enTestType;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ScheduleTestForm_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID, _enTestType,_TestAppointmentID);
        }

        public void EnableRetakeTestBox()
        {
            ctrlScheduleTest1.EnableRetakeTestBox();
        }

        public void DisableRetakeTestBox()
        {
            ctrlScheduleTest1.DisableRetakeTestBox();
        }


        public void DisableBtnSaveAndDateTimePicker()
        {
            ctrlScheduleTest1.DisableBtnSaveAndDateTimePicker();
        }


    }
}
