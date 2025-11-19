using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class LocalDrivingLicenseApplicationsForm : Form
    {
        int RecordsLable = 0;
        private DataTable _LocalDrivingLicenseApplicationsDataTable;
        private clsLocalDrivingLicenseApplication_ViewBusiness _LocalDrivingLicenseApplication;
        private int _SelectedRowAppID = 0;
        private string _StatusApplication = "";

        public LocalDrivingLicenseApplicationsForm()
        {
            InitializeComponent();
            PopulateListView();
            this.WindowState = FormWindowState.Maximized;
        }

        private void RefreshGridView()
        {
            RecordsLable = clsLocalDrivingLicenseApplicationsBusines.CountLocalDrivingLicenseApplicationsRecords();
            GridViewLocalDrivingLicenseApplications.DataSource = clsLocalDrivingLicenseApplicationsBusines.GetAllLocalDrivingLicenses();
            GridViewLocalDrivingLicenseApplications.Refresh();
            ShowingRecordsNumber(RecordsLable);
        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }

        private void PopulateListView(string filterValue = null)
        {

            _LocalDrivingLicenseApplicationsDataTable = clsLocalDrivingLicenseApplicationsBusines.GetAllLocalDrivingLicenses();

            RecordsLable = clsLocalDrivingLicenseApplicationsBusines.CountLocalDrivingLicenseApplicationsRecords();

            if (_LocalDrivingLicenseApplicationsDataTable == null || _LocalDrivingLicenseApplicationsDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewLocalDrivingLicenseApplications.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewLocalDrivingLicenseApplications.DataSource = _LocalDrivingLicenseApplicationsDataTable;

            // Optional: Adjust column widths to fit the content
            GridViewLocalDrivingLicenseApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ShowingRecordsNumber(RecordsLable);

        }
  
        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = comboBoxLocalDrivingLicenseApplications.SelectedItem.ToString();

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
                GridViewLocalDrivingLicenseApplications.DataSource = _LocalDrivingLicenseApplicationsDataTable;

            }
        }

        private void ApplyFilter(string filterField, string filterValue)
        {
            // Create a DataView for the DataTable
            DataView dataView = new DataView(_LocalDrivingLicenseApplicationsDataTable);

            // Create a filter expression based on the selected field
            string filterExpression = "";

            switch (filterField)
            {
                case "L.D.L. AppID":
                    filterExpression = $"Convert(LocalDrivingLicenseApplicationID, 'System.String') LIKE '%{filterValue}%'";
                    break;
                case "National No":
                    filterExpression = $"NationalNo LIKE '%{filterValue}%'";
                    break;
                case "Full Name":
                    filterExpression = $"FullName LIKE '%{filterValue}%'";
                    break;
                case "Status":
                    filterExpression = $"Status LIKE '%{filterValue}%'";
                    break;
                
            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridViewLocalDrivingLicenseApplications.DataSource = dataView;
        }

        private void TextFilterVisibleMode()
        {
            if (comboBoxLocalDrivingLicenseApplications.SelectedIndex == 0)
                texFilterBy.Visible = false;
            else
                texFilterBy.Visible = true;
        }

        private int GetSelectedRowID()
        {

            if (GridViewLocalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewLocalDrivingLicenseApplications.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowAppID = (int)selectedRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }
            return _SelectedRowAppID;

        }

        private void GetSelectedRowData()
        {

            string AppID = "";
            string DrivingClass = "";
            string NationalNo = "";
            string FullName = "";
            DateTime ApplicationDate;
            int PassedTests = 0;
            string Status = "";


            if (GridViewLocalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewLocalDrivingLicenseApplications.SelectedRows[0];
           
                // retrive the personID in external variable to delete it or something else
                _SelectedRowAppID = (int)selectedRow.Cells["LocalDrivingLicenseApplicationID"].Value;

                // Retrieve data from specific columns in the selected row
                AppID = selectedRow.Cells["LocalDrivingLicenseApplicationID"].Value.ToString();
                DrivingClass = selectedRow.Cells["ClassName"].Value.ToString();
                NationalNo = selectedRow.Cells["NationalNo"].Value.ToString();
                FullName = selectedRow.Cells["FullName"].Value.ToString();
                ApplicationDate = (DateTime)selectedRow.Cells["ApplicationDate"].Value;
                PassedTests = (int)selectedRow.Cells["PassedTestCount"].Value;
                Status = selectedRow.Cells["Status"].Value.ToString();

                _StatusApplication = Status;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }

        private void comboBoxLocalDrivingLicenseApplications_SelectedIndexChanged(object sender, EventArgs e)
        {   
            TextFilterVisibleMode();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void texFilterBy_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Prevent the beep sound on Enter key press
                e.SuppressKeyPress = true;

                // Call the method to perform the filtering logic
                FilterProvider();
            }
        }

        private void btnAddLocalLicense_Click(object sender, EventArgs e)
        {
            AddUpdateLocalDrivingLicesnseApplicationForm addUpdateLocalDriving = new AddUpdateLocalDrivingLicesnseApplicationForm();
            addUpdateLocalDriving.ShowDialog();
            RefreshGridView();
        }

        private void showDeteailsToolStripMenuItem_Click(object sender, EventArgs e)
        {           
            LocalDrivingLicenseApplicationInfoFrm localDrivingLicense = new LocalDrivingLicenseApplicationInfoFrm((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            localDrivingLicense.ShowDialog();
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListTestAppointmentsForm listTestAppointments = new ListTestAppointmentsForm((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value,clsGlobalInstances.enTestType.VisionTest,GetSelectedRowID());
            listTestAppointments.EditSechduleText("Vision Test");
            listTestAppointments.ShowDialog();
            RefreshGridView();

        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListTestAppointmentsForm listTestAppointments = new ListTestAppointmentsForm((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsGlobalInstances.enTestType.WrittenTest, GetSelectedRowID());
            listTestAppointments.EditSechduleText("Written Test");
            listTestAppointments.ShowDialog();
            RefreshGridView();
        }

        private void SetContexMenuStrip()
        {
            if (_StatusApplication == "New")
            {
                showLicenseToolStripMenuItem.Enabled = false;
                IssueToolStripMenuItem.Enabled = false;
            }

            if (clsDriversBusines.isDriverExistByPersonID(_LocalDrivingLicenseApplication.ApplicantPersonID) && _StatusApplication == "Completed")
            {
                showLicenseToolStripMenuItem.Enabled = true;
                IssueToolStripMenuItem.Enabled = false;
                CancelToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                editToolStripMenuItem.Enabled = false;

            }

            if (_StatusApplication == "Cancelled")
            {
                showLicenseToolStripMenuItem.Enabled = false;
                IssueToolStripMenuItem.Enabled = false;
                CancelToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                editToolStripMenuItem.Enabled = false;

            }
        }


        // event that shows up when click right mouse to show the contextmenustrip 
        private void contextMenuStripManageApplications_Opening(object sender, CancelEventArgs e)
        {

           _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness.FindByLocalDrivingAppLicenseID((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            GetSelectedRowData();
            SetContexMenuStrip();


            int LocalDrivingLicenseApplicationID = (int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplicationsBusines LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusines.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);


            int TotalPassedTests = (int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();
            SechduleToolStripMenuItem.Enabled = !LicenseExists;

            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypesBusines.enTestType.VisionTest); 
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypesBusines.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypesBusines.enTestType.StreetTest);

            // Tests Menu
            SechduleToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && 
                (LocalDrivingLicenseApplication.ApplicationStatus == clsApplicationsBusines.enApplicationStatus.New);

            if(SechduleToolStripMenuItem.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                visionTestToolStripMenuItem.Enabled = !PassedVisionTest;

                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;

                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                scheduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;
            }

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListTestAppointmentsForm listTestAppointments = new ListTestAppointmentsForm((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsGlobalInstances.enTestType.StreetTest, GetSelectedRowID());
            listTestAppointments.EditSechduleText("Street Test");
            listTestAppointments.ShowDialog();
            RefreshGridView();
        }

        private void IssueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IssueDrivingLicenseForm issueDrivingLicenseForm = new IssueDrivingLicenseForm((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsGlobalInstances.enTestType.StreetTest, GetSelectedRowID());
            issueDrivingLicenseForm.ShowDialog();
            RefreshGridView();
        }
       
        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = 0;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness.FindByLocalDrivingAppLicenseID((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();

            DriverLicenseForm driverLicenseForm = new DriverLicenseForm(LicenseID);
            driverLicenseForm.ShowDialog();
        }

        private void CancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness
                .FindByLocalDrivingAppLicenseID((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);


            if(_LocalDrivingLicenseApplication != null)
            {

                if (_LocalDrivingLicenseApplication.Cancel())
                {

                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.

                }

                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness
                .FindByLocalDrivingAppLicenseID((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);


            if (_LocalDrivingLicenseApplication != null)
            {

                if (_LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //refresh the form again.
                }

                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ShowPersonLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication_ViewBusiness.FindByLocalDrivingAppLicenseID((int)GridViewLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            clsDriversBusines driver = clsDriversBusines.FindByPersonID(_LocalDrivingLicenseApplication.ApplicantPersonID);

            ShowPersonLicenseHistoryForm showPersonLicenseHistory = new ShowPersonLicenseHistoryForm(_LocalDrivingLicenseApplication.ApplicantPersonID,driver.DriverID);
            showPersonLicenseHistory.ShowDialog();
        }
    }
}
