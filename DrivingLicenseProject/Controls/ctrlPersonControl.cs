using DrivingLicenseBusinessLayer;
using Syncfusion.Windows.Forms.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DrivingLicenseProject
{
    public partial class ctrlPersonControl : UserControl
    {
        private ErrorProvider errorProvider = new ErrorProvider();
        clsPeopleBusines person = new clsPeopleBusines();
        private Image _defaultSetImage;

        public delegate void DataBackHandler(object sender, int personID);

        public DataBackHandler DataBack;


        public ctrlPersonControl()
        {
            InitializeComponent();

            _defaultSetImage = picSetImage.Image;

        }

        public string EditAddNewPersonLabelText
        {
            get 
            { return laEditText.Text;  }
            set 
            { laEditText.Text = value;  }
        }

        public string EditFirstNameText
        {
            get
            { return textFirst.Text; }
            set
            { textFirst.Text = value; }
        }

        public string EditSecondNameText
        {
            get
            { return textSecond.Text; }
            set
            { textSecond.Text = value; }
        }

        public string EditThirdNameText
        {
            get
            { return textThird.Text; }
            set
            { textThird.Text = value; }
        }

        public string EditLastName
        {
            get
            { return textLast.Text; }
            set
            { textLast.Text = value; }
        }

        public string EditEmailText
        {
            get { return textEmail.Text; }
            set { textEmail.Text = value; }
        }

        public string EditNationalNoText
        {
            get { return textNational.Text; }
            set { textNational.Text = value; }
        }

        public string EditAddressText
        {
            get { return richTextBox1.Text; }
            set { richTextBox1.Text = value; }
        }

        public string EditPhoneText
        {
            get { return textPhone.Text; }
            set { textPhone.Text = value; }
        }

        public string EditLaNaText
        {
            get { return laNA.Text; }
            set { laNA.Text = value; }
        }

        public string EditGendor
        {
            get
            {
                // Return the value based on which radio button is checked
                if (raMale.Checked)
                    return "Male";
                else 
                    return "Female";
                
            }
            set
            {
                // Set the checked state of the radio buttons based on the value
                if (value == "0" || value == "Male")
                    raMale.Checked = true;
                else 
                    raFemale.Checked = true;  
            }

        }

        public DateTime EditDateOfBirth
        {
            get
            {
                return (DateTime)sfDateOfBirth.Value; // Get the value from the DateTimePicker
            }
            set
            {
                sfDateOfBirth.Value = value; // Set the value of the DateTimePicker
            }
        }

        public string EditComboCountry
        {

            get
            {
                return comboCountry.SelectedItem?.ToString() ?? string.Empty; // Get the selected item as a string
            }

            set
            {
                GetAllCountriesForComboBox(); // Populate the comboBox

                int parsedValue;

                if (int.TryParse(value, out parsedValue))
                {
                    // Set the selected item in the ComboBox based on the value of parsedValue,
                    // which should match one of the values in the ValueMember property of the ComboBox.
                    comboCountry.SelectedValue = parsedValue; 

                    // If the value does not exist, SelectedIndex will be -1
                    if (comboCountry.SelectedIndex == -1)
                    {
                        // Handle case where the value is not found
                        MessageBox.Show("The value does not exist in the combo box.");
                    }
                }
                else
                {
                    comboCountry.SelectedIndex = -1; // Handle invalid integer case
                }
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
                if(value != null)
                picSetImage.Image = value;

                else
                    picSetImage.Image = _defaultSetImage;
            }

        }

        private void ChangeImageMale()
        {
            picSetImage.Image = Image.FromFile(@"C:\Users\ahmad\Downloads\icons\Icojam-Blue-Bits-User-male.256.png");
        }

        private void raMale_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImageMale();
        }

        private void ChangeImageFemale()
        {
            picSetImage.Image = Image.FromFile(@"C:\Users\ahmad\Downloads\icons\Icojam-Blue-Bits-User-female.256.png");

        }

        private void raFemale_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImageFemale();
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

        private void ErrorProviderMessageIsNationalNoExist(object sender, CancelEventArgs e)
        {
            if (clsPeopleBusines.IsNationalNoExist(textNational.Text))
            {
                errorProvider.SetError(textNational, "this National No is already exist");
                e.Cancel = true;
            }

            else
            {
                errorProvider.SetError(textNational, null);
                e.Cancel = false;
            }
        }

        private void textNational_Validating(object sender, CancelEventArgs e)
        {
            ErrorProviderMessageIsNationalNoExist(sender,e);
        }

        public bool IsValidEmail(string email)
        {
            // Regex pattern for emails ending with @gmail.com, @hotmail.com, or @gov.com
            string pattern = @"^[a-zA-Z0-9._%+-]+@(gmail\.com|hotmail\.com|gov\.com)$";

            // Match the email string against the pattern
            return Regex.IsMatch(email, pattern);
        }

        private void ErrorEmailProvider(object sender, CancelEventArgs e)
        {
            if (textEmail.Text != null)
            {
                if (IsValidEmail(textEmail.Text))
                {
                    errorProvider.SetError(textEmail, null);
                    e.Cancel = false;
                }

                else
                {
                    errorProvider.SetError(textEmail, "Invalid Email! Please enter a valid email");
                    e.Cancel = true;
                }
            }
        }

        private void textEmail_Validating(object sender, CancelEventArgs e)
        {
            ErrorEmailProvider(sender, e);
        }

        private void RichTexBoxErrorProvider(object sender, CancelEventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                errorProvider.SetError(richTextBox1, "please fill the address");
                e.Cancel = true;
            }

            else
            {
                errorProvider.SetError(richTextBox1, null);
                e.Cancel = false;
            }
        }

        private void richTextBox1_Validating(object sender, CancelEventArgs e)
        {
            RichTexBoxErrorProvider(sender,e);
        }

        private void textPhoneErrorProvider(object sender, CancelEventArgs e)
        {
            if (textPhone.Text == "")
            {
                errorProvider.SetError(textPhone, "please fill the Phone box");
                e.Cancel = true;
            }

            else
            {
                errorProvider.SetError(textPhone, null);
                e.Cancel = false;
            }
        }

        private void textPhone_Validating(object sender, CancelEventArgs e)
        {
            textPhoneErrorProvider(sender, e);
        }

        private void GetAllCountriesForComboBox()
        {

            DataTable countries = clsCountriesBusines.GetAllCountries();

            // Add a row for the placeholder at the top
            DataRow newRow = countries.NewRow();

            // Set the "CountryName" column to be displayed in the ComboBox dropdown
            newRow["CountryID"] = 0;

            // Set the "CountryID" column as the underlying value for each item in the ComboBox
            newRow["CountryName"] = "Syria";

            countries.Rows.InsertAt(newRow, 0);  // Insert at the top of the DataTable

            comboCountry.DataSource = countries;
            comboCountry.DisplayMember = "CountryName";
            comboCountry.ValueMember = "CountryID";

            // Select the placeholder by default
            comboCountry.SelectedIndex = 0;

        }

        private void SetDateTimePicker()
        {
            // the initial Date
            sfDateOfBirth.Value = DateTime.Now.AddYears(-18);

            sfDateOfBirth.MinDateTime = DateTime.Now.AddYears(-18);

            // Set the format to display only the date(yyyy - MM - dd format)
            sfDateOfBirth.Format = "yyyy-MM-dd";

            // Set the maximum date to today
            sfDateOfBirth.MaxDateTime = DateTime.Now;

        }

        private void AddNewPerson_Load(object sender, EventArgs e)
        {
            
            // if false it will show the form as it is in usual but, if it is inverse it will show the selected data
            if (clsGlobalInstances.FlageUpdatePersonShowForm == false)
            {
                GetAllCountriesForComboBox();
                SetDateTimePicker();
            }

           //////////////////////////// clsGeneralVariablesAndMethodsUsingInProject.FlageUpdatePersonShowForm = false;
        }

        private void AddImageByTheSetImageLink()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select an Image";

            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment
                .SpecialFolder.MyPictures);

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                clsGlobalInstances.ImagePath = openFileDialog.FileName;
                picSetImage.Image = Image.FromFile(clsGlobalInstances.ImagePath);

                picSetImage.SizeMode = PictureBoxSizeMode.Zoom;

            }
        }

        private void linkLaSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddImageByTheSetImageLink();
        }

        private void RemoveImage()
        {
            picSetImage.Image = _defaultSetImage;
        }

        private void linklaRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RemoveImage();
        }

        private void SaveImageInGUID()
        {
            string targetDirectory = @"C:\DVLD - People Images";

            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }

            string fileExtension = Path.GetExtension(clsGlobalInstances.ImagePath);
            string uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
            string existingFilePath = Path.Combine(targetDirectory, uniqueFileName);

            // Check if the existing file already exists
            if (File.Exists(existingFilePath))
            {
                // Ask the user to confirm overwriting the file
                DialogResult result = MessageBox.Show("The file already exists. Do you want to overwrite it?",
                                                      "Confirm Overwrite",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    MessageBox.Show("please check the file | The file it dosen't exist.");
                    return; // Exit if the user chooses not to overwrite
                }


                // Save the image to the existing file path
                File.Copy(clsGlobalInstances.ImagePath, existingFilePath, true); // 'true' allows overwriting
            }
            
        
        }

        private void SavedSuccssfullyNotifaction(string Message)
        {
            MessageBox.Show(Message ,"Saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void ErrorNotifaction(string Message)
        {
            MessageBox.Show(Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ChangeLabelsTexts()
        {
            laNA.Text = Convert.ToString(person.PersonID);
            laEditText.Text = "Update Person";
        }

        private void SaveNewPerson()
        {
            
            person.NationalNo = textNational.Text;
            person.FirstName = textFirst.Text;
            person.SecondName = textSecond.Text;
            person.ThirdName = textThird.Text;
            person.LastName = textLast.Text;
            person.Email = textEmail.Text;
            person.DateOfBirth = (DateTime)sfDateOfBirth.Value;
            person.Address = richTextBox1.Text;  
            person.Phone = Convert.ToDouble(textPhone.Text);            
            person.NationalCountryID = Convert.ToInt32(comboCountry.SelectedValue);
            person.ImagePath = clsGlobalInstances.ImagePath;

            if (raMale.Checked)
            {
                person.Gendor = 0; // Represent Male as 0
            }

            else if (raFemale.Checked)
            {
                person.Gendor = 1; // Represent Female as 1
            }

            person.Save();
            ChangeLabelsTexts();
        }

        private void UpdatePerson()
        {
            
            short gendor = 0;

            if (raMale.Checked)
            {
                gendor = person.Gendor = 0; // Represent Male as 0
            }

            else if (raFemale.Checked)
            {
                gendor = person.Gendor = 1; // Represent Female as 1
            }

            person = new clsPeopleBusines(int.Parse(laNA.Text), textNational.Text, textFirst.Text,
               textSecond.Text, textThird.Text, textLast.Text,
                (DateTime)sfDateOfBirth.Value, gendor, richTextBox1.Text,
               Convert.ToDouble(textPhone.Text), textEmail.Text, Convert.ToInt32(comboCountry.SelectedValue),
               clsGlobalInstances.ImagePath);

            person.Save();
           
        }

        private void btnAddPersonSave_Click(object sender, EventArgs e)
        {
            if(clsGlobalInstances.FlageUpdatePersonShowForm != true)
            {
                SaveNewPerson();
                SaveImageInGUID();
                DataBack?.Invoke(this, person.PersonID);
            }

            UpdatePerson();


            SavedSuccssfullyNotifaction("Data Saved Successfully");

            

        }
       
    }
}
