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
    public partial class ChangePasswordForm : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();
        clsUsersBusines UpdateUser = new clsUsersBusines();
        public ChangePasswordForm()
        {
            InitializeComponent();         
        }

        public void SendPersonData(int personID)
        {
            ctrlUserCard1.SetPersonData(personID);
        }

        public void SendUserData(clsGlobalInstances.UserInfo user)
        {
            ctrlUserCard1.SetUserData(user);
        }
      
        private void btnAddPersonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void texConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (texConfirmPassword.Text != texNewPassword.Text)
            {
               
                errorProvider.SetError(texConfirmPassword, "Password are not Compatible!.");
                e.Cancel = true;
            }

            else
            {
                errorProvider.SetError(texConfirmPassword, null);
                e.Cancel = false;
            }
        }

        private void texCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

            try
            {
                if (texCurrentPassword.Text != clsGlobalInstances.CurrentUser.Password.ToString())
                {

                    errorProvider.SetError(texCurrentPassword, "Incorrect Password!.");
                    e.Cancel = true;
                }

                else
                {
                    errorProvider.SetError(texCurrentPassword, null);
                    e.Cancel = false;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            
            }

        }

        private bool UpdateUserMode()
        {
            string HasshedPassword = "";

            HasshedPassword = clsUsersBusines.ComputeHash(texNewPassword.Text);

            // update mode   
            bool UserActivate = ctrlUserCard1.GetUserActivate == "Active" ? true : false;           
                   
            UpdateUser = new clsUsersBusines(int.Parse(ctrlUserCard1.GetUserID),
                int.Parse(ctrlUserCard1.GetPersonID)
                , ctrlUserCard1.GetUserName, HasshedPassword, UserActivate);

            if(UpdateUser != null) 
            return true;

            return false;

        }

        private void btnAddPersonSave_Click(object sender, EventArgs e)
        {

            if(UpdateUserMode())
            {
                UpdateUser.Save();
                MessageBox.Show("User Updated Sucessfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("User didn't Updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
