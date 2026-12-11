using AlisverisAsistani.DataAccess.Context;
using AlisverisAsistani.DataAccess.Seed;
using DevExpress.LookAndFeel;
using Microsoft.EntityFrameworkCore;

namespace AlisverisAsistani.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // DevExpress'in modern Windows 11 görünümü
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            try
            {
                using var db = new AppDbContext();
                db.Database.Migrate();          // Eksik tablo varsa oluşturur
                VeriTohumlayici.Doldur(db);     // Veritabanı boşsa örnek verileri ekler
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanına bağlanılamadı.\n\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}