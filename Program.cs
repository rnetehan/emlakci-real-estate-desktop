using System;
using System.Windows.Forms;
using emlakci.Data;

namespace emlakci
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanını başlat
            Database.Initialize();

            // Ana menüyü (Form1) başlat
            Application.Run(new Form1());
        }
    }
}