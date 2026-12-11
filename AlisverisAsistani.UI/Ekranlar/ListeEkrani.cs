using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AlisverisAsistani.UI.Ekranlar;

// Tablolarda gösterilen her satırın bir Id'si olmalı
public interface ISatir
{
    int Id { get; }
}

// Kategoriler, Mağazalar gibi basit "listele-ekle-düzenle-sil" ekranlarının ortak ata sınıfı.
// Alt sınıflar sadece verinin nereden geleceğini ve butonların ne yapacağını söyler.
public abstract class ListeEkrani : XtraUserControl
{
    protected readonly GridControl Tablo = new() { Dock = DockStyle.Fill };
    protected readonly GridView Gorunum;

    protected ListeEkrani(string aramaIpucu)
    {
        Gorunum = new GridView(Tablo);
        Tablo.MainView = Gorunum;
        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = aramaIpucu;
        Gorunum.OptionsFind.ShowFindButton = false;
        Gorunum.OptionsFind.ShowClearButton = false;
        Gorunum.DoubleClick += (_, _) => Mesaj.Calistir(DuzenleTikla);

        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        cubuk.Controls.Add(Buton("Yeni", () => { Ekle(); Yenile(); }));
        cubuk.Controls.Add(Buton("Düzenle", DuzenleTikla));
        cubuk.Controls.Add(Buton("Sil", SilTikla));
        cubuk.Controls.Add(Buton("Yenile", Yenile));

        Controls.Add(Tablo);
        Controls.Add(cubuk);
        Tablo.BringToFront();

        Load += (_, _) => Mesaj.Calistir(Yenile);
    }

    // ---- Alt sınıfların dolduracağı kısımlar ----
    protected abstract object VerileriGetir();
    protected abstract void Ekle();
    protected abstract void Duzenle(int id);
    protected abstract void Sil(int id);
    protected abstract string SeciliAd { get; }

    // ---- Ortak davranışlar ----
    protected int? SeciliId => (Gorunum.GetFocusedRow() as ISatir)?.Id;

    protected void Yenile()
    {
        Tablo.DataSource = VerileriGetir();
        Gorunum.BestFitColumns();
    }

    private void DuzenleTikla()
    {
        int id = SeciliId ?? throw new IsKuraliException("Önce listeden bir kayıt seçin.");
        Duzenle(id);
        Yenile();
    }

    private void SilTikla()
    {
        int id = SeciliId ?? throw new IsKuraliException("Önce listeden bir kayıt seçin.");
        if (!Mesaj.Onay($"'{SeciliAd}' silinsin mi?"))
            return;

        Sil(id);
        Yenile();
    }

    private static SimpleButton Buton(string yazi, Action islem)
    {
        var buton = new SimpleButton { Text = yazi, Width = 130, Height = 34 };
        buton.Click += (_, _) => Mesaj.Calistir(islem);
        return buton;
    }
}
