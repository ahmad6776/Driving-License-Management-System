using DrivingLicenseProject;
using Syncfusion.Windows.Forms.Tools;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace DrivingLicenseProject
{

    
    internal static class Program
    {
        public static void SyncfusionKey()
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NCaF1cWWhIfEx1RHxQdld5ZFRHallYTnNWUj0eQnxTdEFjUX1ccXNQT2JeVkR1Xg==");
        }


        [STAThread]
        static void Main()
        {

            SyncfusionKey();

            /// this code is for low the bluring in the form
            if (Environment.OSVersion.Version.Major >= 5)
                SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
          
            Application.Run(new LogInScreenForm());
          



        }

        /// this code is for low the bluring in the form
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}
