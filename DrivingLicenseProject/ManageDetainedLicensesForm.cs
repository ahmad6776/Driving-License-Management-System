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
    public partial class ManageDetainedLicensesForm : Form
    {

        private DataTable _DetainedLicensesDataTable;

        private int _SelectedRowDriverID = 0;

        public ManageDetainedLicensesForm()
        {
            InitializeComponent();
            PopulateListView();
        }

        private void PopulateListView(string filterValue = null)
        {
            // Retrieve the data
            _DetainedLicensesDataTable = clsDetainedLicensesBusines.GetAllDetainedLicenses();

            if (_DetainedLicensesDataTable == null || _DetainedLicensesDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }

        
            // Clear the GridView
            GridDetainedLicenses.DataSource = null;

            // Set the DataSource to the DataTable
            GridDetainedLicenses.DataSource = _DetainedLicensesDataTable;


            // Adjust specific column properties
            GridDetainedLicenses.Columns["IsReleased"].ReadOnly = true;
            GridDetainedLicenses.Columns["IsReleased"].DisplayIndex = GridDetainedLicenses.Columns.Count - 1;

            // Optional: Adjust column widths to fit the content
            GridDetainedLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Update record count label
            laRecordsResult.Text = GridDetainedLicenses.RowCount.ToString();
        }

        private void TextFilterVisibleMode()
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                texFilterBy.Visible = false;
                cbIsReleased.Visible = false;
            }

            else if (cbFilterBy.SelectedIndex == 2)
            {
                texFilterBy.Visible = false;
                cbIsReleased.Visible = true;
            }

            else
            {
                texFilterBy.Visible = true;
                cbIsReleased.Visible = false;
            }
        }

        private void ApplyFilter(string filterField, string filterValue)
        {
            // Create a DataView for the DataTable
            DataView dataView = new DataView(_DetainedLicensesDataTable);

            // Create a filter expression based on the selected field
            string filterExpression = "";


            switch (filterField)
            {
                case "Detain ID":
                    filterExpression = $" DetainID = {filterValue}";
                    break;
                case "Is Released":
                    filterExpression = $"IsReleased = {filterValue}";
                    break;
                case "National No.":
                    filterExpression = $"NationalNo Like '%{filterValue}%'";
                    break;
                case "Full Name":
                    filterExpression = $"FullName  Like '%{filterValue}%'";
                    break;
                case "Release Application ID":
                    filterExpression = $"ReleaseApplicationID  = {filterValue}";
                    break;

            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridDetainedLicenses.DataSource = dataView;
        }

        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = cbFilterBy.SelectedItem.ToString();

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
                GridDetainedLicenses.DataSource = _DetainedLicensesDataTable;

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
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

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsReleased";
            string FilterValue = cbIsReleased.Text;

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
                _DetainedLicensesDataTable.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _DetainedLicensesDataTable.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);
            // Which translates to: // "[IsActive] = 1 " // or "[IsActive] = 0 "
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            DetainLicenseForm detainLicenseForm = new DetainLicenseForm();
            detainLicenseForm.ShowDialog();

            //refresh
            PopulateListView(null);
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm releaseDetainedLicenseForm = new ReleaseDetainedLicenseForm();
            releaseDetainedLicenseForm.ShowDialog();

            //refresh
            PopulateListView(null);
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLicensesBusines License = clsLicensesBusines.Find((int)GridDetainedLicenses.SelectedRows[0].Cells["LicenseID"].Value);
            clsDriversBusines Driver = clsDriversBusines.Find(License.DriverID);

            PersonDetailsForm personDetailsForm = new PersonDetailsForm(Driver.PersonID);
            personDetailsForm.ShowDialog();

        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DriverLicenseForm driverLicenseForm = new DriverLicenseForm((int)GridDetainedLicenses.SelectedRows[0].Cells["LicenseID"].Value);
            driverLicenseForm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLicensesBusines License = clsLicensesBusines.Find((int)GridDetainedLicenses.SelectedRows[0].Cells["LicenseID"].Value);
            clsDriversBusines Driver = clsDriversBusines.Find(License.DriverID);

            ShowPersonLicenseHistoryForm showPersonLicenseHistoryForm = new ShowPersonLicenseHistoryForm(Driver.PersonID,Driver.DriverID);
            showPersonLicenseHistoryForm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenseForm releaseDetainedLicenseForm = new ReleaseDetainedLicenseForm((int)GridDetainedLicenses.SelectedRows[0].Cells["LicenseID"].Value);
            releaseDetainedLicenseForm.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            clsLicensesBusines License = clsLicensesBusines.Find((int)GridDetainedLicenses.SelectedRows[0].Cells["LicenseID"].Value);

            if (!License.IsDetained)
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = false;
                return;
            }

            releaseDetainedLicenseToolStripMenuItem.Enabled = true;

        }
    }
}
