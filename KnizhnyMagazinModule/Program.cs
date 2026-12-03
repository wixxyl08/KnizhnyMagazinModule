using System;
using System.Windows.Forms;
using System.IO;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Base.EnsureDatabase();
            using var lf = new LoginForm();
            if (lf.ShowDialog() == DialogResult.OK)
                Application.Run(new MainForm(lf.Login, lf.Rol, lf.Fio));
        }
    }
}