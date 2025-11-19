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
    public partial class ManageInternationalLicenseForm : Form
    {
        private DataTable _InternaionalDrivingLicenseApplicationsDataTable;

        private int _SelectedRowDriverID = 0;
        private int _SelectedRowInternationalLicenseID = 0;


        public ManageInternationalLicenseForm()
        {
            InitializeComponent();
            PopulateListView();
        }
    
        private void PopulateListView(string filterValue = null)
        {

            _InternaionalDrivingLicenseApplicationsDataTable = clsInternationalLicensesBusines.GetAllInternationalLicenses();

            if (_InternaionalDrivingLicenseApplicationsDataTable == null || _InternaionalDrivingLicenseApplicationsDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewInternationalDrivingLicenseApplications.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewInternationalDrivingLicenseApplications.DataSource = _InternaionalDrivingLicenseApplicationsDataTable;
            GridViewInternationalDrivingLicenseApplications.Columns["IsActive"].ReadOnly = true;
            GridViewInternationalDrivingLicenseApplications.Columns["IsActive"].DisplayIndex = GridViewInternationalDrivingLicenseApplications.Columns.Count - 1;

            // Optional: Adjust column widths to fit the content
            GridViewInternationalDrivingLicenseApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            laRecordsResult.Text = GridViewInternationalDrivingLicenseApplications.RowCount.ToString();

        }

        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = comboBoxInternationalDrivingLicenseApplications.SelectedItem.ToString();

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
                GridViewInternationalDrivingLicenseApplications.DataSource = _InternaionalDrivingLicenseApplicationsDataTable;

            }
        }

        private void ApplyFilter(string filterField, string filterValue)
        {
            // Create a DataView for the DataTable
            DataView dataView = new DataView(_InternaionalDrivingLicenseApplicationsDataTable);

            // Create a filter expression based on the selected field
            string filterExpression = "";

            
            switch (filterField)
            {
                case "International License ID":
                    filterExpression = $" InternationalLicenseID = {filterValue}";
                    break;
                case "Application ID":
                    filterExpression = $"ApplicationID = {filterValue}";
                    break;
                case "Driver ID":
                    filterExpression = $"DriverID = {filterValue}";
                    break;
                case "Local License ID":
                    filterExpression = $"IssuedUsingLocalLicenseID  = {filterValue}";
                    break;
                case " Is Active":
                    filterExpression = $"IsActive  = {filterValue}";
                    break;

            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridViewInternationalDrivingLicenseApplications.DataSource = dataView;
        }

        private void TextFilterVisibleMode()
        {
            if (comboBoxInternationalDrivingLicenseApplications.SelectedIndex == 0)
            {
                texFilterBy.Visible = false;
                comboActive.Visible = false;
            }

            else if (comboBoxInternationalDrivingLicenseApplications.SelectedIndex == 5)
            {
                texFilterBy.Visible = false;
                comboActive.Visible = true;
            }

            else
            {
                texFilterBy.Visible = true;
                comboActive.Visible = false;
            }
        }

        private void comboBoxLocalDrivingLicenseApplications_SelectedIndexChanged(object sender, EventArgs e)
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

        private void comboActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = comboActive.Text;

            switch (FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All")
                _InternaionalDrivingLicenseApplicationsDataTable.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _InternaionalDrivingLicenseApplicationsDataTable.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);
            // Which translates to: // "[IsActive] = 1 " // or "[IsActive] = 0 "
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedDriverID();
            clsDriversBusines Driver = clsDriversBusines.Find(_SelectedRowDriverID);

            PersonDetailsForm personDetailsForm = new PersonDetailsForm(Driver.PersonID);
            personDetailsForm.ShowDialog();
        }

        private void GetSelectedDriverID()
        {

            if (GridViewInternationalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewInternationalDrivingLicenseApplications.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowDriverID = (int)selectedRow.Cells["DriverID"].Value;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }
        }

        private void GetSelectedInternationalLicenseID()
        {

            if (GridViewInternationalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewInternationalDrivingLicenseApplications.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowInternationalLicenseID = (int)selectedRow.Cells["InternationalLicenseID"].Value;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }
        }

        private void showPersonHistoryLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
           GetSelectedDriverID();
           clsDriversBusines Driver = clsDriversBusines.Find(_SelectedRowDriverID);        

           ShowPersonLicenseHistoryForm showPersonLicense = new ShowPersonLicenseHistoryForm(Driver.PersonID, _SelectedRowDriverID);
           showPersonLicense.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedInternationalLicenseID();           
            InternationalLiceneseInfoForm internationalLiceneseInfoForm = new InternationalLiceneseInfoForm(_SelectedRowInternationalLicenseID);
            internationalLiceneseInfoForm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
