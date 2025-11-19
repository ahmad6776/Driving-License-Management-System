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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DrivingLicenseProject
{
    public partial class ManageUsersForm : Form
    {
        AddUserForm updateAddUserForm = new AddUserForm();
        ChangePasswordForm passwordForm = new ChangePasswordForm();
    
        private DataTable _peopleDataTable;
        private int _SelectedRowUserID = 0;
        int RecordsLable = 0;

        string UserName = "";
        bool IsActive = false;

        public ManageUsersForm()
        {
            
            InitializeComponent();
            PopulateListView();
        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }

        private void RefreshGridView()
        {
            RecordsLable = clsUsersBusines.CountUsersRecords();
            GridViewManageUsers.DataSource = clsUsersBusines.GetAllUsers();
            GridViewManageUsers.Refresh();         
            ShowingRecordsNumber(RecordsLable);
        }

        private void PopulateListView(string filterValue = null)
        {
       
            _peopleDataTable = clsUsersBusines.GetAllUsers();

            RecordsLable = clsUsersBusines.CountUsersRecords();

            if (_peopleDataTable == null || _peopleDataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data retrieved.");
                return;
            }


            // Clear the GridView
            GridViewManageUsers.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewManageUsers.DataSource = _peopleDataTable;

            // Optional: Adjust column widths to fit the content
            GridViewManageUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ShowingRecordsNumber(RecordsLable);
         
        }       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
                case "User ID":
                    filterExpression = $"Convert(UserID, 'System.String') LIKE'%{filterValue}%'";
                    break;
                case "UserName":
                    filterExpression = $"UserName LIKE '%{filterValue}%'";
                    break;
                case "Full Name":
                    filterExpression = $"FullName LIKE '%{filterValue}%'";
                    break;
                case "Is Active":
                    filterExpression = $"IsActive LIKE '%{filterValue}%'";
                    break;             
            }

            // Apply the filter to the DataView
            dataView.RowFilter = filterExpression;

            // Set the filtered DataView as the DataSource for the DataGridView
            GridViewManageUsers.DataSource = dataView;
        }

        private void FilterProvider()
        {
            // Get the selected filter field from the ComboBox
            string selectedField = comboManageUsers.SelectedItem.ToString();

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
                GridViewManageUsers.DataSource = _peopleDataTable;

            }
        }

        private void comboManageUsers_SelectionChangeCommitted(object sender, EventArgs e)
        {
            FilterProvider();
        }

        private void FilterVisibleMode()
        {

            if (comboManageUsers.SelectedIndex == 0)
            {
                texFilterBy.Visible = false;
                comboActive.Visible = false;
            }

            else if (comboManageUsers.SelectedIndex == 5)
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

        private void comboManageUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterVisibleMode();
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

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddUserForm userForm = new AddUserForm();
            userForm.ShowDialog();

            RefreshGridView();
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
                _peopleDataTable.DefaultView.RowFilter = "";
            else
                //in this case we deal with numbers not string.
                _peopleDataTable.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);
            // Which translates to: // "[IsActive] = 1 " // or "[IsActive] = 0 "

        }

        private void GetSelectedRowID()
        {

            if (GridViewManageUsers.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManageUsers.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowUserID = (int)selectedRow.Cells["UserID"].Value;
            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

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

        private void SetUserInfo()
        {
            GetSelectedRowData();
            clsGlobalInstances.user.UserID = _SelectedRowUserID.ToString();
            clsGlobalInstances.user.UserName = UserName;
            clsGlobalInstances.user.IsActive = IsActive;
        }

        private void showDeteailsToolStripMenuItem_Click(object sender, EventArgs e)
        {         
            GetSelectedRowID();
            SetUserInfo();
            clsGlobalInstances.ExceptionShowMessageFlag = true;
                                                                // the personID set from the GetSelectedRowID()
            UserInfoForm userInfoForm = new UserInfoForm(int.Parse(clsGlobalInstances.PersonID));
            userInfoForm.ShowDialog();
            RefreshGridView();
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PopulateListView();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewPersonFormShowDialog();
            RefreshGridView();
        }

        private void DeleteNotifaction(string Message, bool DeleteFlag)
        {
            if (DeleteFlag)
                MessageBox.Show(Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            else
                MessageBox.Show(Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private bool ConfirmDelete()
        {
            DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete User " + _SelectedRowUserID,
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

            if (ConfirmDelete())
            {
                if (clsUsersBusines.DeleteUser(_SelectedRowUserID))
                    DeleteNotifaction("User Deleted Successfully", true);
                else
                    DeleteNotifaction("User was not deleted becuase it has data linked to it", false);


            }

            RefreshGridView();
        }

        private void SetUserDataForChangePasswordForm()
        {
            passwordForm.SendPersonData(int.Parse(clsGlobalInstances.PersonID));
            SetUserInfo();
            passwordForm.SendUserData(clsGlobalInstances.user);
        }

       
        private void GetSelectedRowData()
        {
           
            if (GridViewManageUsers.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewManageUsers.SelectedRows[0];
                
                // retrive the personID in external variable to delete it or something else
                _SelectedRowUserID = (int)selectedRow.Cells["UserID"].Value;

                // Retrieve data from specific columns in the selected row
                clsGlobalInstances.PersonID = selectedRow.Cells["PersonID"].Value.ToString();
               
                clsGlobalInstances.UserID = _SelectedRowUserID.ToString();
                UserName = selectedRow.Cells["UserName"].Value.ToString();
                IsActive = (bool)selectedRow.Cells["IsActive"].Value;

                // check if the ChangePassword was clicked or not to set the user data
                if (clsGlobalInstances.ChangePasswordFormShowFlag)
                {            
                    SetUserDataForChangePasswordForm();

                    clsGlobalInstances.ChangePasswordFormShowFlag = false;
                    return;
                }

                updateAddUserForm.SendPersonData(int.Parse(clsGlobalInstances.PersonID));

            }

            else
            {
                MessageBox.Show("No row is selected.");
            }

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobalInstances.FlageUpdatePersonShowForm = true;
            GetSelectedRowData();
            updateAddUserForm.DisableFilterBy();
            updateAddUserForm.ShowDialog();
            RefreshGridView();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobalInstances.ChangePasswordFormShowFlag = true;
            GetSelectedRowData();
            passwordForm.ShowDialog();
        }
    }
}
