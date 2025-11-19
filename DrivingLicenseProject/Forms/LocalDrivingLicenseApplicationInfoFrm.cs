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
    public partial class LocalDrivingLicenseApplicationInfoFrm : Form
    {
        int _ApplicationID = 0;
        public LocalDrivingLicenseApplicationInfoFrm(int ApplicationID)
        {
            _ApplicationID = ApplicationID;
            InitializeComponent();
        }


        private void LocalDrivingLicenseApplicationInfoFrm_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID);
        }

        
    }
}
