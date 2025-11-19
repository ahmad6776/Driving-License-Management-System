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
    public partial class ctrlDriverLiceneses : UserControl
    {
        private int _RecordsLable = 0;
        private DataTable _DriverLicenses;
        private int _licenseID = 0;

        public ctrlDriverLiceneses()
        {
            InitializeComponent();
        }

        private void _LoadLocalLicenesesHistory(int DriverID)
        {
            _DriverLicenses = clsDriversBusines.GetLicenses(DriverID);

            if (_DriverLicenses == null || _DriverLicenses.Rows.Count == 0)
            {
                MessageBox.Show("No Local Liceneses History data retrieved.");
                return;
            }

            // Clear the GridView
            GridLocalLicensesHistory.DataSource = null;

            // Set the DataSource to the DataTable
            GridLocalLicensesHistory.DataSource = _DriverLicenses;
            lblLocalLicensesRecords.Text = GridLocalLicensesHistory.Rows.Count.ToString();


            // Optional: Adjust column widths to fit the content
            GridLocalLicensesHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void _LoadInternationalLicenesesHistory(int DriverID)
        {
            _DriverLicenses = clsDriversBusines.GetInternationalLicenses(DriverID);

            if (_DriverLicenses == null || _DriverLicenses.Rows.Count == 0)
            {
                MessageBox.Show("No International Liceneses History data retrieved.");
                return;
            }

            // Clear the GridView
            gridInternationalLicensesHistory.DataSource = null;

            // Set the DataSource to the DataTable
            gridInternationalLicensesHistory.DataSource = _DriverLicenses;
            lblLocalLicensesRecords.Text = gridInternationalLicensesHistory.Rows.Count.ToString();

            // Optional: Adjust column widths to fit the content
            gridInternationalLicensesHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }

        public void PouplateListView(int DriverID)
        {
            _LoadLocalLicenesesHistory(DriverID);
            _LoadInternationalLicenesesHistory(DriverID);
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {                  
            DriverLicenseForm driverLicenseForm = new DriverLicenseForm((int)GridLocalLicensesHistory.SelectedRows[0].Cells["LicenseID"].Value);
            driverLicenseForm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            InternationalLiceneseInfoForm driverLicenseForm = new InternationalLiceneseInfoForm((int)gridInternationalLicensesHistory.SelectedRows[0].Cells["InternationalLicenseID"].Value);
            driverLicenseForm.ShowDialog();
        }
    }
}
