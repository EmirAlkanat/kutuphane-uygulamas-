using System;
using System.Windows.Forms;

namespace ArelKutuphane
{
    // Ana program sınıfı - Uygulamanın giriş noktasını içerir
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// Windows Forms uygulamasını başlatır ve ana formu gösterir.
        /// </summary>
        [STAThread]  // Single-threaded apartment modunda çalıştır
        static void Main()
        {
            ApplicationConfiguration.Initialize();  // Windows Forms yapılandırmasını başlat
            Application.Run(new MainForm());       // Ana formu oluştur ve uygulamayı başlat
        }
    }
} 