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
    public partial class ctrlPersonDetailsWithFilterBy : UserControl
    {
        public ctrlPersonDetailsWithFilterBy()
        {
            InitializeComponent();

            personDetailsControl1.DeleteCloseButton();
        }
    
        private void TextFilterVisibleMode()
        {
            if (comboManagePersons.SelectedIndex == 0)
                texFilterBy.Visible = false;
            else
                texFilterBy.Visible = true;
        }

        private void comboManagePersons_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextFilterVisibleMode();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddNewPersonForm personForm = new AddNewPersonForm();
            personForm.SendDataBackAddressFunction(DataBackEvent);
            personForm.ShowDialog();

        }

        private void DataBackEvent(object sender, int PersonID)
        {
            // Handle the data received

            comboManagePersons.SelectedIndex = 1;
            texFilterBy.Text = PersonID.ToString();
            personDetailsControl1.LoadPersonInfo(PersonID);
        }

        public string EditTextFilterByText
        {
            get { return texFilterBy.Text; }

            set { texFilterBy.Text = value; }
        }

        public string GetPersonID()
        {
           return personDetailsControl1.EditPersonID;
        }

        public void DisableFilterBy()
        {           
            gbFilters.Enabled = false;
        }

        public ComboBox GetComboManagePersons
        {
            get { return comboManagePersons; }
        }



        private void FindNow()
        {

            try
            {
                switch (comboManagePersons.Text)
                {
                    case "Person ID":
                        personDetailsControl1.LoadPersonInfo(int.Parse(texFilterBy.Text));                        
                        break;

                    case "National No":
                        personDetailsControl1.LoadPersonInfo(texFilterBy.Text);                        
                        break;

                    default:                      
                        break;
                }
            }

            catch (Exception ex)
            {
                // Handle exceptions, such as file access issues
                MessageBox.Show("Please enter personID or NationalNo.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

           
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FindNow();
        }

        public void SetPersonData(int personID)
        {
            personDetailsControl1.LoadPersonInfo(personID);
        }
    }
}
