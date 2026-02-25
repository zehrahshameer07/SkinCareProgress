using System;
using System.Windows.Forms;

namespace SkinCareProgress
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ProgressForm());
        }
    }
}