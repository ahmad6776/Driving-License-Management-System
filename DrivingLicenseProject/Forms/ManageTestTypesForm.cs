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
    public partial class ManageTestTypesForm : Form
    {
        private DataTable _peopleDataTable;
        private int _SelectedRowUserID = 0;
        int RecordsLable = 0;

        UpdateTestTypeForm UpdateTestTypeForm = new UpdateTestTypeForm();

        public ManageTestTypesForm()
        {
            InitializeComponent();
            PopulateListView();
        }

        private void PopulateListView()
        {


            _peopleDataTable = clsTestTypesBusines.GetAllTestTypes();


            RecordsLable = clsTestTypesBusines.CountTestTypesRecords();

            if (_peopleDataTable == null || _peopleDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewManageTestTypes.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewManageTestTypes.DataSource = _peopleDataTable;


            // Optional: Adjust column widths to fit the content
            GridViewManageTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ShowingRecordsNumber(RecordsLable);

        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RefreshGridView()
        {
            RecordsLable = clsTestTypesBusines.CountTestTypesRecords();
            GridViewManageTestTypes.DataSource = clsTestTypesBusines.GetAllTestTypes();
            GridViewManageTestTypes.Refresh();
            ShowingRecordsNumber(RecordsLable);
        }

        private void GetSelectedRowData()
        {
            string TestTypeTitle = "";
            string TestTypeDescription = "";
            string TestTypeFees = "";

            if (GridViewManageTestTypes.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManageTestTypes.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowUserID = (int)selectedRow.Cells["TestTypeID"].Value;

                // Retrieve data from specific columns in the selected row
                TestTypeTitle   = selectedRow.Cells["TestTypeTitle"].Value.ToString();
                TestTypeDescription = selectedRow.Cells["TestTypeDescription"].Value.ToString();
                TestTypeFees = selectedRow.Cells["TestTypeFees"].Value.ToString();


                UpdateTestTypeForm.SetTestTypeData(_SelectedRowUserID,TestTypeTitle,TestTypeDescription,TestTypeFees);

            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedRowData();
            UpdateTestTypeForm.ShowDialog();
            RefreshGridView();
        }
    }
}
