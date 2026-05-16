using System;
using System.Windows.Forms;

namespace EtkinlikOtomasyonSistemi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Program başladığında ilk olarak Form1 (Giriş Ekranı) açılır
            Application.Run(new Form1());
        }
    }
}