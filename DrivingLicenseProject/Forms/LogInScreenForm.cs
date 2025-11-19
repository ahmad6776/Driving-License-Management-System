using DrivingLicenseBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingLicenseProject
{
    public partial class LogInScreenForm : Form
    {
       
        public LogInScreenForm()
        {
            InitializeComponent(); 
            btnLogIn.Paint += clsGlobalInstances.Button1_Paint;
             
            // Create EventLog NOTICE: YOU SHOULD RUN THE SYSTEM BY ADMINSTRAITOR TO WORK
            if (!EventLog.SourceExists(clsGlobalInstances.sourceName))
            {
                EventLog.CreateEventSource(clsGlobalInstances.sourceName, "Application");
            }
        }

        private void CallMainForm()
        {
            Main frm = new Main(this);
            frm.ShowDialog();
        }

        public bool CheckHasshedPassword(string OriginalPassword, string PasswordRegister)
        {
            OriginalPassword = clsUsersBusines.ComputeHash(texPassword.Text);
            PasswordRegister = clsUsersBusines.ComputeHash(texPassword.Text);

            return OriginalPassword == PasswordRegister;
                 
        }
   
        private void LogIn()
        {

           
            clsUsersBusines User = clsUsersBusines.FindUserByUserNameAndPassword(texUserName.Text,texPassword.Text);

            if (User != null)
            {

                if (checkRememberMe.Checked)
                {
                    clsGlobalInstances.RegisterUsernameAndPassword(texUserName.Text, texPassword.Text);
                }

                else
                {
                    clsGlobalInstances.RegisterUsernameAndPassword("", "");
                }

                if (User.IsActive == false)
                {

                    texUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (User.IsActive == false)
                {

                    texUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsGlobalInstances.CurrentUser = User;
                this.Hide();
                CallMainForm();

            }

            else
            {
                texUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            LogIn();                   
        }

        // btn Close Form
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LogInScreenForm_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if (clsGlobalInstances.GetRegisterUser(ref UserName, ref Password))
            {
                if(CheckHasshedPassword(texPassword.Text, Password))
                {
                    texUserName.Text = UserName;
                    texPassword.Text = Password;


                    checkRememberMe.Checked = true;
                }

              
            }
            else
                checkRememberMe.Checked = false;

        }

    }
}
