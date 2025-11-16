using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Start with Login form
            Application.Run(new frmLogin());
            
            // For testing with specific roles, uncomment one of these:
            // Application.Run(new MDIMain(1, "Admin"));
            // Application.Run(new MDIMain(2, "Lecturer"));
            // Application.Run(new MDIMain(3, "Student"));
        }
    }
}
