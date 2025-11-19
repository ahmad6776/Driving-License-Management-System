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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DrivingLicenseProject
{
    public partial class ManageApplicationTypesForm : Form
    {
        private DataTable _peopleDataTable;
        private int _SelectedRowUserID = 0;
        int RecordsLable = 0;
        UpdateApplicationTypeForm updateApplicationTypeForm = new UpdateApplicationTypeForm();

        public ManageApplicationTypesForm()
        {
            InitializeComponent();
            PopulateListView();

        }

        private void PopulateListView()
        {


            _peopleDataTable = clsApplicationTypesBusines.GetAllApplicationTypes();


            RecordsLable = clsApplicationTypesBusines.CountApplicationTypesRecords();

            if (_peopleDataTable == null || _peopleDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewManageApplicationTypes.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewManageApplicationTypes.DataSource = _peopleDataTable;


            // Optional: Adjust column widths to fit the content
            GridViewManageApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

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
            RecordsLable = clsApplicationTypesBusines.CountApplicationTypesRecords();
            GridViewManageApplicationTypes.DataSource = clsApplicationTypesBusines.GetAllApplicationTypes();
            GridViewManageApplicationTypes.Refresh();
            ShowingRecordsNumber(RecordsLable);
        }

        private void GetSelectedRowData()
        {
            string ApplicationTypeTitle = "";
            string ApplicationFees = "";

            if (GridViewManageApplicationTypes.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManageApplicationTypes.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowUserID = (int)selectedRow.Cells["ApplicationTypeID"].Value;

                // Retrieve data from specific columns in the selected row
                ApplicationTypeTitle = selectedRow.Cells["ApplicationTypeTitle"].Value.ToString();
                ApplicationFees = selectedRow.Cells["ApplicationFees"].Value.ToString();

                updateApplicationTypeForm.SetApplicationTypeData(_SelectedRowUserID,ApplicationTypeTitle,ApplicationFees);

            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }


        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetSelectedRowData();           
            updateApplicationTypeForm.ShowDialog();
            RefreshGridView();
        }
    }
}
