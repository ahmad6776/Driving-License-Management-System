using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DrivingLicenseProject
{
    public partial class AddUserForm : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();
        UpdatePersonForm updatePersonForm = new UpdatePersonForm();

        clsUsersBusines newUser = new clsUsersBusines();
        public AddUserForm()
        {
            InitializeComponent();          
           
        }
        
        private void btnAddPersonClose_Click(object sender, EventArgs e)
        {
            this.Close();
            // to return the tabs to defualt tab
            tabCtrlAddUserInfo.SelectedIndex = 0;
        }
     
        public void SendPersonData(int personID)
        {
            ctrlPersonDetailsWithFilterBy1.SetPersonData(personID);
        }

        public void DisableFilterBy()
        {
           ctrlPersonDetailsWithFilterBy1.DisableFilterBy();
        }

        private void SetLoginEnable()
        {
            texUserName.Enabled = true;
            texPassword.Enabled = true;
            texConfirmPassword.Enabled = true;
            checkIsActive.Enabled = true;
            btnAddPersonSave.Enabled = true;
        }

        private void SetLoginValues(clsUsersBusines user)
        {
            texUserName.Text = user.UserName;
            texPassword.Text = user.Password;
            texConfirmPassword.Text = user.Password;
            laUserIDInfo.Text = user.UserID.ToString();

            if(user.IsActive == false)
                checkIsActive.Checked = false;
            else 
                checkIsActive.Checked = true;
        }

        // Check if the person is exist as user in the system from his person ID or the national no
        private bool CheckUserExist()
        {

            switch (ctrlPersonDetailsWithFilterBy1.GetComboManagePersons.SelectedIndex)
            {
                case 1:
                    if (clsUsersBusines.isUserExistForPersonID(int.Parse(ctrlPersonDetailsWithFilterBy1.EditTextFilterByText)))
                        return true;
                    break;

                case 2:
                    if (clsUsersBusines.IsUserExistForNationalNo(ctrlPersonDetailsWithFilterBy1.EditTextFilterByText))
                        return true;
                    break;
            }


            return false;
        }

        private void SetDataToEditMenuStrip()
        {

            clsUsersBusines user = clsUsersBusines.Find(int.Parse(clsGlobalInstances.UserID));
            clsPersonBusnies person = clsPersonBusnies.Find(int.Parse(clsGlobalInstances.PersonID));

            if (clsUsersBusines.isUserExistForPersonID(person.PersonID))
            {
                SetLoginEnable();
                SetLoginValues(user);
                tabCtrlAddUserInfo.SelectedIndex = 1;
                clsGlobalInstances.FlageUpdatePersonShowForm = false;
            }
           
        }

        // Next Click to login
        private void button1_Click(object sender, EventArgs e)
        {
            
             
            if(clsGlobalInstances.FlageUpdatePersonShowForm == true)
            {
                SetDataToEditMenuStrip();
            }
            
            else
            {

                try
                {
                    if (ctrlPersonDetailsWithFilterBy1.EditTextFilterByText != "")
                    {


                        if(CheckUserExist())
                            MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        else
                        {
                            SetLoginEnable();                           
                            tabCtrlAddUserInfo.SelectedIndex = 1;                            
                        }

                    }

                    else
                        MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error check your information about the person", "Choose a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    EventLog.WriteEntry(clsGlobalInstances.sourceName, "Error check your information about the person", EventLogEntryType.Error);
                }


            }

        }

        private void texConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (texConfirmPassword.Text.Trim() != texPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider.SetError(texConfirmPassword, "Password Confirmation does not match Password!");
            }
            else
            {
                errorProvider.SetError(texConfirmPassword, null);
            };
        }

        private void texUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(texUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider.SetError(texUserName, "Username cannot be blank");
                return;
            }
            else
            {
                errorProvider.SetError(texUserName, null);
            };
        }

        private void texPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(texPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider.SetError(texPassword, "Password cannot be blank");
            }
            else
            {
                errorProvider.SetError(texPassword, null);
            };
        }

       
        public void btnAddPersonSave_Click(object sender, EventArgs e)
        {
            string HasshedPassword = "";

            HasshedPassword = clsUsersBusines.ComputeHash(texPassword.Text);

            // Add new user           
            newUser.PersonID = int.Parse(ctrlPersonDetailsWithFilterBy1.GetPersonID());

            newUser.UserName = texUserName.Text;
            newUser.Password = HasshedPassword;

            if (checkIsActive.Checked)
                newUser.IsActive = true;
            else
                newUser.IsActive = false;
            

            if (newUser.Save())
            {
                MessageBox.Show("User Saved Sucessfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                laUserIDInfo.Text = newUser.GetUserID().ToString();
            }
            else
                MessageBox.Show("Please enter personID or NationalNo.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        
    }
}
