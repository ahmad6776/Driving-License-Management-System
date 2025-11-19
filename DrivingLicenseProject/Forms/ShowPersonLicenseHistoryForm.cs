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
    public partial class ShowPersonLicenseHistoryForm : Form
    {
        private int _PersonID = 0;
        private int _DriverID = 0;

        public ShowPersonLicenseHistoryForm(int personID, int driverID)
        {
            InitializeComponent();
            _PersonID = personID;
            _DriverID = driverID;
        }

        private void ShowPersonLicenseHistoryForm_Load(object sender, EventArgs e)
        {
            ctrlPersonDetailsWithFilterBy1.SetPersonData(_PersonID);
            ctrlPersonDetailsWithFilterBy1.DisableFilterBy();

            ctrlDriverLiceneses1.PouplateListView(_DriverID);

        }
    }
}
