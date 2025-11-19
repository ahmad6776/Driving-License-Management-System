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
using System.Xml.Serialization;

namespace DrivingLicenseProject
{
    public partial class ListTestAppointmentsForm : Form
    {
        int _ApplicationID = 0;
        clsGlobalInstances.enTestType _enTestType;
        private DataTable _TestAppointmentsDataTable;
        private int _LocalDrivingLicenseApplicationID;
        private int _SelectedRowAppointmentTestID = 0;

        int RecordsLable = 0;

       
        public ListTestAppointmentsForm(int ApplicationID, clsGlobalInstances.enTestType enTestType, int localDrivingLicenseApplicationID)
        {
            _ApplicationID = ApplicationID;
            InitializeComponent();
            _enTestType = enTestType;
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        public void EditSechduleText(string SechduleType)
        {
            TexSechduleType.Text = SechduleType;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowingRecordsNumber(int RecordsNumber)
        {
            laRecordsResult.Text = RecordsNumber.ToString();
            laRecordsResult.Visible = true;
        }

        private void PopulateLastRowListView()
        {

            _TestAppointmentsDataTable = clsTestAppointmentsBusines.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID,(int)_enTestType);

            RecordsLable = clsTestAppointmentsBusines.CountTestAppointments();

            if (_TestAppointmentsDataTable == null || _TestAppointmentsDataTable.Rows.Count == 0)
            {
                return;
            }

            
            // Clear the GridView
            GridViewLocalDrivingLicenseApplications.DataSource = null;

            // Set the DataSource to the DataTable
            GridViewLocalDrivingLicenseApplications.DataSource = _TestAppointmentsDataTable;

            // Optional: Adjust column widths to fit the content
            GridViewLocalDrivingLicenseApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            GridViewLocalDrivingLicenseApplications.Columns["IsLocked"].ReadOnly = true;

            ShowingRecordsNumber(RecordsLable);
       
        }

        private void RefreshGridView()
        {
            RecordsLable = clsTestAppointmentsBusines.CountTestAppointments();
            GridViewLocalDrivingLicenseApplications.DataSource = clsTestAppointmentsBusines.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, (int)_enTestType);
            GridViewLocalDrivingLicenseApplications.Refresh();
            ShowingRecordsNumber(RecordsLable);
        }

        private void ListTestAppointmentsForm_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID);
            PopulateLastRowListView();
        }

        private int GetSelectedRowID()
        {

            if (GridViewLocalDrivingLicenseApplications.SelectedRows.Count > 0)
            {
                // Get the selected row (index 0 means the first selected row)
                DataGridViewRow selectedRow = GridViewLocalDrivingLicenseApplications.SelectedRows[0];

                // retrive the personID in external variable to delete it or something else
                _SelectedRowAppointmentTestID = (int)selectedRow.Cells["TestAppointmentID"].Value;

                // Check if "IsLocked" is ticked (true) or not (false)
                bool isLocked = Convert.ToBoolean(selectedRow.Cells["IsLocked"].Value);

                // to use the flag in the editToolStripMenuItem_Click() function
                if (isLocked)
                {
                    clsGlobalInstances.FlageTestLocked = true;
                }

            }
          
            return _SelectedRowAppointmentTestID;

        }

        private short CheckTestResult(ScheduleTestForm scheduleTestForm)
        {
            clsGlobalInstances.TestResult = clsTestsBusines.FindByTesAppointmentID(GetSelectedRowID());

            if (clsGlobalInstances.TestResult == 0)
                scheduleTestForm.EnableRetakeTestBox();
            else
            {
                MessageBox.Show("Person Already has passed this test,", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                scheduleTestForm.DisableRetakeTestBox();

            }
            return clsGlobalInstances.TestResult;
        }

        // هذا الكود يحتاج شرح لماذا يتم اخذ النتيجة ان الشخص راسب في الاختبار النظري على الرغم من انه في الداتابيز يظهر انه ناجح
        private void NewAppointment()
        {


            clsLocalDrivingLicenseApplicationsBusines localDrivingLicenseApplicationsBusines = 
                clsLocalDrivingLicenseApplicationsBusines.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);
          


            if (localDrivingLicenseApplicationsBusines.IsThereAnActiveScheduledTest((int)_enTestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTestsBusines LastTest = localDrivingLicenseApplicationsBusines.GetLastTestPerTestType((int)_enTestType);
            ScheduleTestForm scheduleTestForm = new ScheduleTestForm(_LocalDrivingLicenseApplicationID, _enTestType, GetSelectedRowID());



            if (LastTest == null)
            {           
                scheduleTestForm.ShowDialog();
                PopulateLastRowListView();
                //ListTestAppointmentsForm_Load(null, null);
                return;
            }


            //if person already passed the test s/he cannot retak it.
            if (LastTest.TestResult == 1)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                scheduleTestForm.DisableRetakeTestBox();
                return;
            }

            ScheduleTestForm scheduleTestForm2 = new ScheduleTestForm(_LocalDrivingLicenseApplicationID, _enTestType, GetSelectedRowID());
            scheduleTestForm2.EnableRetakeTestBox();
            scheduleTestForm2.ShowDialog();
            ListTestAppointmentsForm_Load(null, null);

        }


        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            // هذا الكود يحتاج شرح لماذا يتم اخذ النتيجة ان الشخص راسب في الاختبار النظري على الرغم من انه في الداتابيز يظهر انه ناجح
            NewAppointment();


            /*ScheduleTestForm scheduleTestForm = new ScheduleTestForm(_ApplicationID, _enTestType,GetSelectedRowID());

            


            // To check if the Appointment is exist or not and if the Driver didn't pass the Appointment
            if ( (!clsTestAppointmentsBusines.isTestAppointmentByLocalDrivingLicenseApplicationIDAndTestTypeIDExist
               (_LocalDrivingLicenseApplicationID, (int)_enTestType) ) || (CheckTestResult(scheduleTestForm) == 0 ) )
            {

                scheduleTestForm.ShowDialog();

                // To check if the appointment was saved successfully or not to view the list of the appointment
                if (clsGlobalInstances.FlageTestAppointment == true)
                {
                    PopulateLastRowListView();
                    clsGlobalInstances.FlageTestAppointment = false;
                }

                // To exit the func without showing the second error message.
                if(clsGlobalInstances.TestResult == 1)
                    return;
            }

            else
                MessageBox.Show("Person Already have an active appointment for this test, You cann't add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

*/

        }
    
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobalInstances.FlageUpdateTestAppointment = true;
            ScheduleTestForm scheduleTestForm = new ScheduleTestForm(_ApplicationID, _enTestType,GetSelectedRowID());

            if (clsGlobalInstances.FlageTestLocked == true)
            {
                scheduleTestForm.DisableBtnSaveAndDateTimePicker();
                clsGlobalInstances.FlageTestLocked = false;
            }
            else
                scheduleTestForm.DisableRetakeTestBox();

            scheduleTestForm.ShowDialog();
            RefreshGridView();
        }

        private void TakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //clsGlobalInstances.FlageUpdateTestAppointment = true;
            clsGlobalInstances.FlageTestLocked = true;
            TakeTestForm TakeTestForm = new TakeTestForm(_ApplicationID, _enTestType, GetSelectedRowID());
            TakeTestForm.ShowDialog();
            RefreshGridView();
        }
    }
}
