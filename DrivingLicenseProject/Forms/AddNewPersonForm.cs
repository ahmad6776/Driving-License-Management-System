using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DrivingLicenseProject.ctrlPersonControl;

namespace DrivingLicenseProject
{
    public partial class AddNewPersonForm : Form
    {
        public AddNewPersonForm()
        {
            InitializeComponent();
        }

        public void SendDataBackAddressFunction(DataBackHandler DataBack)
        {
            addNewPerson1.DataBack = DataBack;
        }

    }
}
