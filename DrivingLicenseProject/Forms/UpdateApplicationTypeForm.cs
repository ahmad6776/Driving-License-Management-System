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
    public partial class UpdateApplicationTypeForm : Form
    {
        clsApplicationTypesBusines applicationType = new clsApplicationTypesBusines();


        public UpdateApplicationTypeForm()
        {
            InitializeComponent();
        }

        private void btnAddPersonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SetApplicationTypeData(int RowID,string ApplicationTypeTitle,string ApplicationFees)
        {           
            laIDInfo.Text = RowID.ToString();
            textTitle.Text = ApplicationTypeTitle.ToString();  
            textFees.Text = ApplicationFees.ToString();
        }

        private void SaveNewApplicationType()
        {        
            //Update Mode
            applicationType = new clsApplicationTypesBusines(int.Parse(laIDInfo.Text), textTitle.Text
                ,(int)decimal.Parse(textFees.Text.Trim()));
            applicationType.Save();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveNewApplicationType();
            MessageBox.Show("Message", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
