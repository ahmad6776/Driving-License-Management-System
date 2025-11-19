using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using DrivingLicenseBusinessLayer;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.Remoting;
using DrivingLicenseProject.Controls;


namespace DrivingLicenseProject
{
    public partial class PeopleForm : Form
    {

       
        UpdatePersonForm updatePersonForm = new UpdatePersonForm();
        int RecordsLable = 0;

        private DataTable _peopleDataTable;
        private int _SelectedRowPersonID = 0;

        public DataGridView EditGridViewPeople
        {
            get
            {
                return GridViewManagePeople;
            }
            set
            {
                GridViewManagePeople = value;
            }
        }

        public PeopleForm()
        {
            
            InitializeComponent();    
            PopulateListView();
            this.WindowState = FormWindowState.Maximized;
          
        }

        private void RefreshGridView()
        {
            RecordsLable = clsUsersBusines.CountUsersRecords();
            GridViewManagePeople.DataSource = clsPeopleBusines.GetAllPersons();
            GridViewManagePeople.Refresh();
            ShowingRecordsNumber(RecordsLable);
        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }

        /// Fill gridView with data from the database.
        private void PopulateListView(string filterValue = null)
        {
        

            _peopleDataTable = clsPeopleBusines.GetAllPersons();


            RecordsLable = clsPeopleBusines.CountPeopleRecords();

            if (_peopleDataTable == null || _peopleDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewManagePeople.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewManagePeople.DataSource = _peopleDataTable;

            // Hide the "ImagePath" column if it exists
            if (GridViewManagePeople.Columns.Contains("ImagePath"))
            {
                GridViewManagePeople.Columns["ImagePath"].Visible = false;
            }

            // Optional: Adjust column widths to fit the content
            GridViewManagePeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ShowingRecordsNumber(RecordsLable);

        }

        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = comboManagePeople.SelectedItem.ToString();

            // Get the filter value from a TextBox or other input control
            string filterValue = texFilterBy.Text;

            // Apply the filter only if both the field and value are provided
            if (!string.IsNullOrEmpty(selectedField) && !string.IsNullOrEmpty(filterValue))
            {
                ApplyFilter(selectedField, filterValue);
            }
            else
            {
                // If no filter is provided, reset the GridView to show all data
                GridViewManagePeople.DataSource = _peopleDataTable;

            }
        }

        private void comboManagePeople_SelectionChangeCommitted(object sender, EventArgs e)
        {
            FilterProvider();
        }

        private void ApplyFilter(string filterField, string filterValue)
        {
            // Create a DataView for the DataTable
            DataView dataView = new DataView(_peopleDataTable);

            // Create a filter expression based on the selected field
            string filterExpression = "";

            switch (filterField)
            {
                case "Person ID":
                    filterExpression = $"Convert(PersonID, 'System.String') LIKE '%{filterValue}%'";
                    break;
                case "National No":
                    filterExpression = $"NationalNo LIKE '%{filterValue}%'";
                    break;
                case "First Name":
                    filterExpression = $"FirstName LIKE '%{filterValue}%'";
                    break;
                case "Second Name":
                    filterExpression = $"SecondName LIKE '%{filterValue}%'";
                    break;
                case "Third Name":
                    filterExpression = $"ThirdName LIKE '%{filterValue}%'";
                    break;
                case "Last Name":
                    filterExpression = $"LastName LIKE '%{filterValue}%'";
                    break;
                case "Nationality":
                    filterExpression = $"Convert(NationalityCountryID, 'System.String') LIKE '%{filterValue}%'";
                    break;
                case "Gender":
                    filterExpression = $"Gendor LIKE '%{filterValue}%'";
                    break;
                case "Phone":
                    filterExpression = $"Phone LIKE '%{filterValue}%'";
                    break;
                case "Email":
                    filterExpression = $"Email LIKE '%{filterValue}%'";
                    break;
            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridViewManagePeople.DataSource = dataView;
        }

        private void showDeteailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedRowID();
            PersonDetailsForm personDetailsForm = new PersonDetailsForm(_SelectedRowPersonID);            
            personDetailsForm.ShowDialog();
            RefreshGridView();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewPersonFormShowDialog();
            RefreshGridView();
        }

        private void GetSelectedRowData()
        {
            //string ImagePath = clsGeneralVariablesAndMethodsUsingInProject.ImagePath;

            if (GridViewManagePeople.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManagePeople.SelectedRows[0];

                GeneralStructer p1 = new GeneralStructer();
                {
                    // retrive the personID in external variable to delete it or something else
                    _SelectedRowPersonID = (int)selectedRow.Cells["PersonID"].Value;


                    // Retrieve data from specific columns in the selected row
                    p1.PersonID = selectedRow.Cells["PersonID"].Value.ToString();
                    p1.NationalNo = selectedRow.Cells["NationalNo"].Value.ToString();
                    p1.FirstName = selectedRow.Cells["FirstName"].Value.ToString();
                    p1.SecondName = selectedRow.Cells["SecondName"].Value.ToString();
                    p1.ThirdName = selectedRow.Cells["ThirdName"].Value.ToString();
                    p1.LastName = selectedRow.Cells["LastName"].Value.ToString();
                    p1.DateOfBirth = (DateTime)selectedRow.Cells["DateOfBirth"].Value;
                    p1.Gendor = selectedRow.Cells["Gendor"].Value.ToString();
                    p1.Address = selectedRow.Cells["Address"].Value.ToString();
                    p1.Phone = selectedRow.Cells["Phone"].Value.ToString();
                    p1.Email = selectedRow.Cells["Email"].Value.ToString();
                    p1.NationalityCountryID = selectedRow.Cells["NationalityCountryID"].Value.ToString();

                    clsGlobalInstances.ImagePath = selectedRow.
                        Cells["ImagePath"].Value.ToString(); // Get the image path as a string

                    if (File.Exists(clsGlobalInstances.ImagePath))
                    {
                        // Load the image to send it to UpdatePersonForm
                        p1.Image = Image.FromFile(clsGlobalInstances.ImagePath); 
                    }


                };

                updatePersonForm.SetPersonData(p1);

            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }

        // it's public because it's using in PersonDetailsForm by object of PeopleFrom
        public void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobalInstances.FlageUpdatePersonShowForm = true;
            GetSelectedRowData();
            updatePersonForm.ShowDialog();
            RefreshGridView();
        }

        private void GetSelectedRowID()
        {

            if (GridViewManagePeople.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManagePeople.SelectedRows[0];

               // retrive the personID in external variable to delete it or something else
                _SelectedRowPersonID = (int)selectedRow.Cells["PersonID"].Value;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }

        private void DeleteNotifaction(string Message,bool DeleteFlag)
        {
            if(DeleteFlag) 
                MessageBox.Show(Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            else
                MessageBox.Show(Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private bool ConfirmDelete()
        {
            DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete person " + _SelectedRowPersonID,
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                return true;
            }
            else if (result == DialogResult.No)
            {
                return false;
            }

            return false;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedRowID();

            if(ConfirmDelete())
            {
                if (clsPeopleBusines.DeletePerson(_SelectedRowPersonID))
                    DeleteNotifaction("Person Deleted Successfully", true);
                else
                    DeleteNotifaction("Person was not deleted becuase it has data linked to it", false);

                
            }
            RefreshGridView();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The future is not implemented yet", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The future is not implemented yet", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);        
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Refresh the gridView       
            PopulateListView();
        }

        private void PersonForm()
        {
            Form AddNewPersonForm = new AddNewPersonForm();
            AddNewPersonForm.ShowDialog();
        }

        private void AddNewPersonFormShowDialog()
        {
            PersonForm();
        }

        // btnAddPerson_Click() method has the RefreshGridView()
        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddNewPersonFormShowDialog();

            // To refresh the gridView after finishing Add Person
            RefreshGridView();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TextFilterVisibleMode()
        {
            if (comboManagePeople.SelectedIndex == 0)
                texFilterBy.Visible = false;
            else
                texFilterBy.Visible = true;
        }

        private void comboManagePeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextFilterVisibleMode();
        }

        private void texFilterBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Prevent the beep sound on Enter key press
                e.SuppressKeyPress = true;

                // Call the method to perform the filtering logic
                FilterProvider();
            }

            
        }

       
    }
}
