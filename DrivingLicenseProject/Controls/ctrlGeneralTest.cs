using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DrivingLicenseProject.clsGlobalInstances;

namespace DrivingLicenseProject
{
    public partial class ctrlGeneralTest : UserControl
    {
        public ctrlGeneralTest()
        {
            InitializeComponent();

            DeleteUnnecessaryComponentsFromInheritedControl();
        }

        public void LoadApplicationInfoByLocalDrivingAppID(int applicationID, clsGlobalInstances.enTestType enTestType, int TestAppointmentID = 0)
        {
            ctrlScheduleTest1.LoadApplicationInfoByLocalDrivingAppID(applicationID, enTestType, TestAppointmentID);
        }

        private void DeleteUnnecessaryComponentsFromInheritedControl()
        {
            // this code will delete the retake test box and the btn save from the main control in the designing also
            // to make sure in the both side in the backEnd and in the frontEnd remove them we remove it from the
            // frontEnd to make the design more easy and the acceptability more high.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || LicenseManager.UsageMode == LicenseUsageMode.Runtime)
            {
                ctrlScheduleTest1.DeleteRetakeTestBoxAndBtnSave();
            }
        }

    }
}
