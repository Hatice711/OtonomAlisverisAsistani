using AlisverisAsistani.Business.Exceptions;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Yardimcilar;

// Tüm ekranlarda aynı görünümde mesaj kutuları ve tek tip hata yönetimi
public static class Mesaj
{
    public static void Bilgi(string mesaj)
        => XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string mesaj)
        => XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Hata(string mesaj)
        => XtraMessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Onay(string mesaj)
        => XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // Bir işlemi çalıştırır, hata olursa türüne göre uygun mesajı gösterir
    public static void Calistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (IsKuraliException ex)        // bütçe, stok, "bu kategori silinemez" gibi kurallar
        {
            Uyari(ex.Message);
        }
        catch (ArgumentException ex)        // entity'lerdeki doğrulamalar (boş ad, negatif fiyat...)
        {
            Uyari(Temizle(ex.Message));
        }
        catch (Exception ex)                // beklenmeyen her şey
        {
            Hata("Beklenmeyen bir hata oluştu:\n" + ex.Message);
        }
    }

    // .NET mesajın sonuna " (Parameter 'Fiyat')" ekler, kullanıcıya göstermeyelim
    private static string Temizle(string mesaj)
    {
        int konum = mesaj.IndexOf(" (Parameter", StringComparison.Ordinal);
        return konum >= 0 ? mesaj[..konum] : mesaj;
    }
}
