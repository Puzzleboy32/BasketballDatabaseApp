using System;
using System.Windows.Forms;

namespace BasketballDatabaseApp
{
    internal static class Program
    {
        // This is the starting point of the program 
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
