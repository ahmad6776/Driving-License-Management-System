using DrivingLicenseBusinessLayer;
using DrivingLicenseProject.Controls;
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
    public partial class PersonDetailsForm : Form
    {
        clsPeopleBusines PeopleBusines = new clsPeopleBusines();
        clsCountriesBusines CountriesBusines = new clsCountriesBusines();

        public PersonDetailsForm(int PersonID)
        {
            InitializeComponent();
            LoadPersonInfo(PersonID);

        }

        private void LoadPersonInfo(int PersonID)
        {
            PeopleBusines = clsPeopleBusines.Find(PersonID);
            if (PeopleBusines != null)
                ResultDetails();

            else
                MessageBox.Show("There is no person to show");
        }

        private void ResultDetails()
        {
            CountriesBusines = clsCountriesBusines.Find(PeopleBusines.NationalCountryID);
            Image image;

            personDetailsControl1.EditPersonID = PeopleBusines.PersonID.ToString();
            personDetailsControl1.EditEmail = PeopleBusines.Email;
            personDetailsControl1.EditFullName = PeopleBusines.FirstName + " " + PeopleBusines.SecondName + " " +
                PeopleBusines.ThirdName + " " + PeopleBusines.LastName;

            personDetailsControl1.EditGendor = PeopleBusines.Gendor == 0 ? "Male" : "Female";
            personDetailsControl1.EditNationalNo = PeopleBusines.NationalNo;
            personDetailsControl1.EditPhone = PeopleBusines.Phone.ToString();
            personDetailsControl1.EditDateOfBirth = PeopleBusines.DateOfBirth.ToString();
            personDetailsControl1.EditAddress = PeopleBusines.Address;
                     
            personDetailsControl1.EditNationalCountryID = CountriesBusines.CountryID.ToString();
            personDetailsControl1.EditNationalCountryName = CountriesBusines.CountryName;            
            personDetailsControl1.SetEnableLinkEditPersonInfo();

            if (!string.IsNullOrEmpty(PeopleBusines.ImagePath))
            {
               
                try
                {
                    image = Image.FromFile(PeopleBusines.ImagePath);
                    personDetailsControl1.EditImage = image;
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }

            
        }

    }
}
