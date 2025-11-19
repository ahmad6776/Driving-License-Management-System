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
    public partial class InternationalLiceneseInfoForm : Form
    {
        private int _InterNationalLiceneseID = 0;
        public InternationalLiceneseInfoForm(int InterNationalLiceneseID)
        {
            InitializeComponent();
            _InterNationalLiceneseID = InterNationalLiceneseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InternationalLiceneseInfoForm_Load(object sender, EventArgs e)
        {

            ctrlDriverInternationalLicenese1.LoadInfo(_InterNationalLiceneseID);

        }
    }
}
