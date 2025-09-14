using System;
using System.Windows.Forms;

namespace Ex05_BoolPgia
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
            UserInterfaceManager userInterfaceManager = new UserInterfaceManager();

            userInterfaceManager.RunBoolPgiaGame();
        }
    }
}
