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
    public partial class DriverLicenseForm : Form
    {
        private int _LiceneseID = 0;

        public DriverLicenseForm(int LiceneseID)
        {
            InitializeComponent();
            _LiceneseID = LiceneseID;
        }

        private void DriverLicenseForm_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfo1.LoadInfo(_LiceneseID);

        }
    }
}
