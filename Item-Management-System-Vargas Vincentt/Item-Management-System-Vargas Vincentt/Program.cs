using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Item_Management_System_Vargas_Vincentt
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
