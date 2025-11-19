using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject.Controls
{
    public partial class ctrlPersonDetailsControl : UserControl
    {
       
        private Image _defaultSetImage;
        private clsPersonBusnies _personCard = new clsPersonBusnies();

        private GeneralStructer person;

        public ctrlPersonDetailsControl()
        {
            InitializeComponent();

            _defaultSetImage = picSetImage.Image;
            linkLaSetImage.Enabled = false;
        }

        public string EditPersonID
        {
            get { return laPersonIDInfo.Text; }
            set
            {
                laPersonIDInfo.Text = value;
                person.PersonID = value;
            }
        }

        public string EditEmail
        {
            get { return laEmailInfo.Text; }
            set
            {
                laEmailInfo.Text = value;
                person.Email = value;
            }
        }

        public string EditFullName
        {
            get { return laFullNameInfo.Text; }

            set
            {
                laFullNameInfo.Text = value;
                // Assuming the full name is separated into individual fields
                // You may need to split this depending on your requirements
                var names = value.Split(' ');
                person.FirstName = names.Length > 0 ? names[0] : "";
                person.SecondName = names.Length > 1 ? names[1] : "";
                person.ThirdName = names.Length > 2 ? names[2] : "";
                person.LastName = names.Length > 3 ? names[3] : "";
            }
        }

        public string EditGendor
        {
            get { return laGendorInfo.Text; }
            set
            {
                laGendorInfo.Text = value;
                person.Gendor = value;
            }
        }

        public string EditNationalNo
        {
            get { return laNationalInfo.Text; }
            set
            {
                laNationalInfo.Text = value;
                person.NationalNo = value;
            }
        }

        public string EditPhone
        {
            get { return laPhoneInfo.Text; }
            set
            {
                laPhoneInfo.Text = value;
                person.Phone = value;
            }
        }

        public string EditDateOfBirth
        {
            get { return laDateOfBirthInfo.Text; }

            set
            {
                laDateOfBirthInfo.Text = value;
                DateTime parsedDate;

                if (DateTime.TryParse(value, out parsedDate))
                {
                    person.DateOfBirth = parsedDate;
                }
                else
                {
                    // Handle invalid date format (e.g., log error, set default date)
                    person.DateOfBirth = DateTime.MinValue;  // or any fallback you prefer
                }

            }
        }

        public string EditAddress
        {
            get { return laAddressInfo.Text; }
            set
            {
                laAddressInfo.Text = value;
                person.Address = value;
            }
        }

        public string EditNationalCountryName
        {
            get { return laCountryInfo.Text; }

            set
            {
                laCountryInfo.Text = value;            
            }
        }

        public string EditNationalCountryID
        {          
            set
            {              
                person.NationalityCountryID = value;
            }
        }

        public Image EditImage
        {
            get
            {
                return picSetImage.Image;
            }

            set
            {
                if (value != null)
                {
                    picSetImage.Image = value;
                    person.Image = value;
                }

                else
                    picSetImage.Image = _defaultSetImage;
            }

        }

        public void DeleteCloseButton()
        {
            if (btnAddPersonClose != null)
            {
                // Remove the button from the form's controls
                this.Controls.Remove(btnAddPersonClose);

                // Dispose of the button to free up resources
                btnAddPersonClose.Dispose();

                // Set the button reference to null to prevent future access
                btnAddPersonClose = null;
            }
        }
  
        public void SetEnableLinkEditPersonInfo()
        {
            linkLaSetImage.Enabled = true;
        }

        private void CloseParentForm()
        {
            Form parentForm = this.FindForm();

            if (parentForm != null)
            {
                parentForm.Close();
            }
        }

        private void btnAddPersonClose_Click(object sender, EventArgs e)
        {
            CloseParentForm();
        }

        private void linkLaSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // this method is retrive row details of the person from PeopleForm

            UpdatePersonForm updatePersonForm = new UpdatePersonForm();
            clsGlobalInstances.FlageUpdatePersonShowForm = true;

            updatePersonForm.SetPersonData(person);

            updatePersonForm.ShowDialog();
            LoadPersonInfo(int.Parse(person.PersonID));

        }

        private void FillPersonInfo()
        {
            laPersonIDInfo.Text = Convert.ToString(_personCard.PersonID);
            laFullNameInfo.Text = _personCard.FullName;
            laNationalInfo.Text = _personCard.NationalNo;
            laGendorInfo.Text = _personCard.Gendor == 0 ? "Male" : "Female";
            laEmailInfo.Text = _personCard.Email;
            laAddressInfo.Text = _personCard.Address;
            laPhoneInfo.Text = _personCard.Phone;
            laCountryInfo.Text = _personCard.CountryInfo.CountryName;
            laDateOfBirthInfo.Text = Convert.ToString(_personCard.DateOfBirth);

            try
            {
                // Ensure the path is not null or empty before loading the image
                if (!string.IsNullOrEmpty(_personCard.ImagePath) && File.Exists(_personCard.ImagePath))
                {
                    // Load the image from the file path
                    picSetImage.Image = Image.FromFile(_personCard.ImagePath);
                }
                else
                {
                    if (clsGlobalInstances.ExceptionShowMessageFlag == false)
                    // Handle the case when the image path is invalid
                    MessageBox.Show("This person dosen't have image.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (Exception ex)
            {
                // Handle exceptions, such as file access issues
                MessageBox.Show($"An error occurred while loading the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // set this to avoid showing the meesage box above twice when using this
            // method from showDeteailsToolStripMenuItem_Click() in ManageUserForm
            clsGlobalInstances.ExceptionShowMessageFlag = false;


        }

        private void ResetPersonInfo()
        {
            laPersonIDInfo.Text = "-1";          
            laFullNameInfo.Text = "[????]";
            laNationalInfo.Text = "[????]";
            laGendor.Text = "[????]";
            laEmailInfo.Text = "[????]";
            laAddressInfo.Text = "[????]";
            laPhoneInfo.Text = "[????]";
            laGendorInfo.Text = "[????]";
            laDateOfBirthInfo.Text = "[????]";
            laCountryInfo.Text = "[????]";
            laAddressInfo.Text = "[????]";
            linkLaSetImage.Enabled = false;

        }

        private void SendPersonCardToUpdatePersonForm(clsPersonBusnies personCard)
        {
            EditPersonID = personCard.PersonID.ToString();
            EditAddress = personCard.Address;
            EditDateOfBirth = personCard.DateOfBirth.ToString(); 
            EditFullName = personCard.FullName;
            EditGendor = personCard.Gendor.ToString();
            EditNationalCountryID = personCard.NationalityCountryID.ToString();
            EditNationalCountryName = personCard.CountryInfo.CountryName;
            EditPhone = personCard.Phone;

            try 
            {
                EditImage = Image.FromFile(personCard.ImagePath);
            }

            catch (Exception e)
            {
                /////////////////           
            }
        
            EditNationalNo = personCard.NationalNo;            
            EditEmail = personCard.Email;
        }

        public void LoadPersonInfo(int PersonID)
        {
           
            _personCard = clsPersonBusnies.Find(PersonID);

            if (_personCard != null) 
                SendPersonCardToUpdatePersonForm(_personCard);

            linkLaSetImage.Enabled = true;

            if (_personCard == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID . = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillPersonInfo();

        }

        public void LoadPersonInfo(string NationalNo)
         {
            _personCard = clsPersonBusnies.Find(NationalNo);

            if (_personCard != null)
                SendPersonCardToUpdatePersonForm(_personCard);

            linkLaSetImage.Enabled = true;

            if (_personCard == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No. = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
             FillPersonInfo();
         }


    }
}
