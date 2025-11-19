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
    public partial class ctrlUserCard : UserControl
    {
        public ctrlUserCard()
        {
            InitializeComponent();
            ctrlPersonDetailsControl1.DeleteCloseButton();
            ctrlPersonDetailsControl1.SetEnableLinkEditPersonInfo();
        }

        public void SetPersonData(int personID)
        {
            ctrlPersonDetailsControl1.LoadPersonInfo(personID);
        }

        public void SetUserData(clsGlobalInstances.UserInfo user)
        {
            laUserIDInfo.Text = user.UserID;
            laUserNameInfo.Text = user.UserName;

            if (user.IsActive == true)
                laIsActiveInfo.Text = "Active";
            else
                laIsActiveInfo.Text = "Not Active";

            
        }

        public string GetUserName
        {
            get { return laUserNameInfo.Text; }
        }

        public string GetUserID
        {
            get { return laUserIDInfo.Text; }
        }

        public string GetUserActivate
        {
            get { return laIsActiveInfo.Text; }
        }

        public string GetPersonID
        {           
            get { return ctrlPersonDetailsControl1.EditPersonID; }
        }

    }
}
