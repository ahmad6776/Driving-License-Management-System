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

    public partial class UpdatePersonForm : Form
    {

        private GeneralStructer person;

         
        public UpdatePersonForm()
        {
            InitializeComponent();
        }


        public void InitializeControlls()
        {
            addNewPerson1.EditLaNaText = person.PersonID;
            addNewPerson1.EditNationalNoText = person.NationalNo;
            addNewPerson1.EditFirstNameText = person.FirstName;
            addNewPerson1.EditSecondNameText = person.SecondName;
            addNewPerson1.EditThirdNameText = person.ThirdName;
            addNewPerson1.EditLastName = person.LastName;
            addNewPerson1.EditDateOfBirth = person.DateOfBirth;
            addNewPerson1.EditGendor = person.Gendor;
            addNewPerson1.EditAddressText = person.Address;
            addNewPerson1.EditPhoneText = person.Phone;
            addNewPerson1.EditEmailText = person.Email;
            addNewPerson1.EditComboCountry = person.NationalityCountryID;
            addNewPerson1.EditImage = person.Image;



        }

        public void SetPersonData(GeneralStructer p)
        {
            person = p; // Set the person data
            InitializeControlls(); // Populate the form controls with the data
        }

    }
}
