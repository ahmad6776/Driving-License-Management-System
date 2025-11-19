using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DrivingLicenseBusinessLayer;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Microsoft.Win32;
using System.ComponentModel.Design;

namespace DrivingLicenseProject
{
    public static class clsGlobalInstances
    {

       public static bool FlageUpdatePersonShowForm = false;
       public static bool FlageTestLocked = false;
       public static string keyPath = @"HKEY_CURRENT_USER\Software\User Login";
       public static string SubkeyPath = @"Software\User Login";
       public static string sourceName = "DVLD SYSTEM";



        public static bool FlageTestAppointment = false;
       public static bool FlageUpdateTestAppointment = false;
       public static bool FlagVisonTestPassOrNot = true;
       public static bool FlageStreetTestPassOrNot = false;
       public static bool FlageWriteTestPassOrNot = false;

       public static short TestResult = 1;

       public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };


       public static bool ChangePasswordFormShowFlag = false;
       public static bool ExceptionShowMessageFlag = false;

       public static clsUsersBusines CurrentUser;
       public static string UserID = "";

       public static string PersonID = "";

       public static string ImagePath = "";
       public static string userName = "";
       public static string password = "";
       public struct UserInfo
       {
        public string UserID;
        public string UserName;
        public bool IsActive;
       }

        public static UserInfo user;

        public static void Button1_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                
                // Define the gradient colors
                Color startColor = Color.FromArgb(53, 48, 112); // RGB for a blue color
                Color endColor = Color.FromArgb(72, 58, 159); // RGB for light blue

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Create a GraphicsPath to define the rounded rectangle
                using (GraphicsPath path = new GraphicsPath())
                {
                    int cornerRadius = 20; // Radius of the corners
                    RectangleF rectF = new RectangleF(0, 0, btn.Width, btn.Height);

                    path.AddArc(rectF.X, rectF.Y, cornerRadius, cornerRadius, 180, 90);
                    path.AddArc(rectF.Right - cornerRadius, rectF.Y, cornerRadius, cornerRadius, 270, 90);
                    path.AddArc(rectF.Right - cornerRadius, rectF.Bottom - cornerRadius, cornerRadius, cornerRadius, 0, 90);
                    path.AddArc(rectF.X, rectF.Bottom - cornerRadius, cornerRadius, cornerRadius, 90, 90);
                    path.CloseFigure();

                    // Draw the gradient background
                    using (LinearGradientBrush brush = new LinearGradientBrush(rectF, startColor, endColor, 45F))
                    {
                        e.Graphics.FillPath(brush, path);
                    }

                    // Draw the button's text
                    Rectangle rect = new Rectangle((int)rectF.X, (int)rectF.Y, (int)rectF.Width, (int)rectF.Height);
                    TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }


        }

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            StreamWriter sw;
            string filePath = @"E:\New Folder\LoginAdmins.txt";

            bool LoginFlag = true;

            //in case the username is empty, delete the file
            if (Username == "" && File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }

            while (LoginFlag == true)
            {

                if (Username != "" && Password != "")
                {
                    try
                    {
                       
                        using (sw = File.CreateText(filePath))
                        {
                            sw.WriteLine(Username + "#//#" + Password);                             
                        }

                        // exit the while loop
                        LoginFlag = false;
                        return true;
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                        return false;
                    }

                }
                LoginFlag = false;

            }

            return false;
        }


        public static bool RegisterUsernameAndPassword(string Username, string Password)
        {
            string HasshedPassword = "";

            HasshedPassword = clsUsersBusines.ComputeHash(Password);

            try
            {

                Registry.SetValue(keyPath, Username, Password, RegistryValueKind.String);
                return true;

            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }


            return false;
        }

        public static bool GetRegisterUser(ref string Username, ref string Password)
        {
           
            string[] Key;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(SubkeyPath))
            {
                if(key != null)
                {
                    Key = key.GetValueNames();
                   
                    Username = Key[0];              
                    Password = key.GetValue(Username).ToString();
                   
                    return true;
                }
              
            }

            return false;

        }



        public static bool GetStoredUser(ref string Username, ref string Password)
        {

            string filePath = @"E:\New Folder\LoginAdmins.txt";

            try
            {
                if (File.Exists(filePath))
                {
                    // Create a StreamReader to read from the file
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        // Read data line by line until the end of the file
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            Console.WriteLine(line); // Output each line of data to the console
                            string[] result = line.Split(new string[] {"#//#"}, StringSplitOptions.None);

                            Username = result[0];
                            Password = result[1];
                        }

                        return true;
                    }
                }

                else
                {
                    return false;
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

    }
}


