using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.IO;
using System.Diagnostics;
using CMaker5.Config;
using CMaker5.UI;

namespace CMaker5
{
    public class Forms : Form
    {
        // Yoooo
    }

    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        
        [STAThread]
        static void Main()
        {
            //AntiDBG();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ApplicationExit += (sender, e) => {} ;
            Application.Run(new Dashboard());
        }

        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        static void AntiDBG()
        {
            string _BYTESDATA;

            using (MD5 md = MD5.Create())
            {
                var _DATASTREAMER = File.ReadAllBytes(Process.GetCurrentProcess().MainModule.FileName);
                byte[] _DATA = md.ComputeHash(_DATASTREAMER);
                _BYTESDATA = BitConverter.ToString(_DATA).Replace("-", "").ToLowerInvariant();
                
            }

            if (Configuration.Debuggers.Others.ToString() == _BYTESDATA)
            {
                Environment.FailFast("Debugger has been Detected.");

            }
        }

    }
}
