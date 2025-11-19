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
    public partial class UpdateTestTypeForm : Form
    {
        clsTestTypesBusines TestType = new clsTestTypesBusines();

        public UpdateTestTypeForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SetTestTypeData(int RowID, string TestTypeTitle,
            string TestTypeDescription,string TestTypeFees)
        {
            laIDInfo.Text = RowID.ToString();
            textTitle.Text = TestTypeTitle;
            textFees.Text = TestTypeFees.ToString();
            richtextDescription.Text = TestTypeDescription;
        }

        private void SaveNewTestType()
        {
            //Update Mode
            TestType = new clsTestTypesBusines(int.Parse(laIDInfo.Text), textTitle.Text
               ,richtextDescription.Text, (int)decimal.Parse(textFees.Text.Trim()));
            TestType.Save();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveNewTestType();
            MessageBox.Show("Message", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
