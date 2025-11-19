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
    public partial class UserInfoForm : Form
    {
        private int _personID;

        public UserInfoForm(int personID)
        {
            InitializeComponent();
            _personID = personID;
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.SetPersonData(_personID);
            ctrlUserCard1.SetUserData(clsGlobalInstances.user);


        }
    }
}
