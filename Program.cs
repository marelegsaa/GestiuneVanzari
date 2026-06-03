using System;
using System.Windows.Forms;
using GestiuneVanzari.DataAccess;

namespace GestiuneVanzari
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.SetData("DataDirectory", Application.StartupPath);

            try
            {
                DatabaseInitializer.Initializeaza();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nu s-a putut initializa baza de date.\n\n" +
                    "Asigurati-va ca SQL Server LocalDB este instalat " +
                    "(inclus cu Visual Studio).\n\nDetalii: " + ex.Message,
                    "Eroare baza de date", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPrincipal());
        }
    }
}
