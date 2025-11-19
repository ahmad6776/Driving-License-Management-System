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
    public partial class DriversForm : Form
    {

        int RecordsLable = 0;
        DataTable _DriversTable;

        public DriversForm()
        {
            InitializeComponent();
        }

        private void DriversForm_Load(object sender, EventArgs e)
        {
            PopulateListView();
        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }


        private void PopulateListView(string filterValue = null)
        {

            _DriversTable = clsDriversBusines.GetAllDrivers_View();

            RecordsLable = clsDriversBusines.CountDriversRecords();

            if (_DriversTable == null || _DriversTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridDrivers.DataSource = null;

            // Set the DataSource to the DataTable
            GridDrivers.DataSource = _DriversTable;

            // Optional: Adjust column widths to fit the content
            GridDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ShowingRecordsNumber(RecordsLable);

        }

        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = comboBoxDrivers.SelectedItem.ToString();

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
                GridDrivers.DataSource = _DriversTable;

            }
        }

        private void ApplyFilter(string filterField, string filterValue)
        {
            // Create a DataView for the DataTable
            DataView dataView = new DataView(_DriversTable);

            // Create a filter expression based on the selected field
            string filterExpression = "";

            switch (filterField)
            {            
                case "Driver ID":
                    filterExpression = $"DriverID = {filterValue}";
                    break;
                case "Person ID":
                    filterExpression = $"PersonID = {filterValue}";
                    break;
                case "Full Name":
                    filterExpression = $"FullName LIKE '%{filterValue}%'";
                    break;
                case "National No":
                    filterExpression = $"NationalNo LIKE '%{filterValue}%'";
                    break;
            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridDrivers.DataSource = dataView;
        }


        private void TextFilterVisibleMode()
        {
            if (comboBoxDrivers.SelectedIndex == 0)
                texFilterBy.Visible = false;
            else
                texFilterBy.Visible = true;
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

        private void comboBoxDrivers_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextFilterVisibleMode();
        }
    }
}
