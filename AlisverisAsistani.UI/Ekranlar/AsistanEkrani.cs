using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.AI;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Business.Strategies;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AlisverisAsistani.UI.Ekranlar;

// Asistan ekranı: kullanıcı isteğini yazar, yapay zeka sepeti hazırlar
public class AsistanEkrani : XtraUserControl
{
    private readonly AlisverisAsistaniServisi _asistan = new(new OllamaServisi());
    private readonly SepetServisi _sepetServisi = new();

    private readonly MemoEdit _istek = new() { Dock = DockStyle.Fill };
    private readonly RadioGroup _strateji = new() { Width = 420, Height = 36 };
    private readonly SimpleButton _sorButonu = new() { Text = "Asistana Sor", Width = 170, Height = 36 };
    private readonly MarqueeProgressBarControl _bekleme = new() { Dock = DockStyle.Fill, Visible = false };

    private readonly MemoEdit _sohbet = new() { Dock = DockStyle.Fill };
    private readonly GridControl _sonucTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _sonucGorunumu;
    private readonly LabelControl _ozet = new();
    private readonly SimpleButton _sepeteGit = new() { Text = "Sepetime Git  →", Width = 170, Height = 36, Enabled = false };

    public AsistanEkrani()
    {
        // ---------- Üst bölüm: istek yazma ----------
        var baslik = new LabelControl { Text = "Ne almak istiyorsunuz?" };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 13);

        _istek.Properties.NullValuePrompt = "Örnek: 300 TL ile kahvaltılık alışveriş yap";
        _istek.Properties.Appearance.Font = new Font("Segoe UI", 11);

        var ornekler = new FlowLayoutPanel { Dock = DockStyle.Fill };
        ornekler.Controls.Add(new LabelControl { Text = "Örnekler:", Padding = new Padding(0, 8, 6, 0) });
        foreach (var ornek in new[]
                 {
                     "300 TL ile kahvaltılık alışveriş yap",
                     "200 TL ile temizlik malzemesi al",
                     "Film gecesi için atıştırmalık ve içecek al"
                 })
        {
            var buton = new SimpleButton { Text = ornek, AutoSize = true, Height = 30 };
            buton.Click += (_, _) => _istek.Text = ornek;
            ornekler.Controls.Add(buton);
        }

        _strateji.Properties.Items.Add(new RadioGroupItem(0, "Her ürünü en ucuz mağazadan al"));
        _strateji.Properties.Items.Add(new RadioGroupItem(1, "Hepsini tek mağazadan al"));
        _strateji.Properties.Columns = 2;
        _strateji.EditValue = 0;

        _sorButonu.Appearance.Font = new Font("Segoe UI Semibold", 10);
        _sorButonu.Click += async (_, _) => await SorAsync();

        var altSatir = new FlowLayoutPanel { Dock = DockStyle.Fill };
        altSatir.Controls.Add(_strateji);
        altSatir.Controls.Add(_sorButonu);

        var ust = new TableLayoutPanel { Dock = DockStyle.Top, Height = 250, ColumnCount = 1, Padding = new Padding(12, 8, 12, 4) };
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
        ust.Controls.Add(baslik, 0, 0);
        ust.Controls.Add(_istek, 0, 1);
        ust.Controls.Add(ornekler, 0, 2);
        ust.Controls.Add(altSatir, 0, 3);
        ust.Controls.Add(_bekleme, 0, 4);

        // ---------- Sol: sohbet geçmişi ----------
        _sohbet.Properties.ReadOnly = true;
        _sohbet.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);

        var sohbetBasligi = new LabelControl { Text = "Sohbet", Dock = DockStyle.Top, Padding = new Padding(4, 6, 0, 6) };
        sohbetBasligi.Appearance.Font = new Font("Segoe UI Semibold", 11);

        // ---------- Sağ: asistanın hazırladığı sepet ----------
        _sonucGorunumu = new GridView(_sonucTablosu);
        _sonucTablosu.MainView = _sonucGorunumu;
        _sonucGorunumu.OptionsBehavior.Editable = false;
        _sonucGorunumu.OptionsView.ShowGroupPanel = false;
        _sonucGorunumu.OptionsView.ShowFooter = true;

        var sonucBasligi = new LabelControl { Text = "Asistanın hazırladığı sepet", Dock = DockStyle.Top, Padding = new Padding(4, 6, 0, 6) };
        sonucBasligi.Appearance.Font = new Font("Segoe UI Semibold", 11);

        _ozet.Appearance.Font = new Font("Segoe UI", 11);
        _ozet.Padding = new Padding(0, 8, 20, 0);
        _sepeteGit.Click += (_, _) => (FindForm() as AnaForm)?.SepetiAc();

        var sonucAlt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(4) };
        sonucAlt.Controls.Add(_ozet);
        sonucAlt.Controls.Add(_sepeteGit);

        var bolme = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            FixedPanel = SplitFixedPanel.Panel1,
            SplitterPosition = 560
        };
        bolme.Panel1.Controls.Add(_sohbet);
        bolme.Panel1.Controls.Add(sohbetBasligi);
        _sohbet.BringToFront();

        bolme.Panel2.Controls.Add(_sonucTablosu);
        bolme.Panel2.Controls.Add(sonucBasligi);
        bolme.Panel2.Controls.Add(sonucAlt);
        _sonucTablosu.BringToFront();

        Controls.Add(bolme);
        Controls.Add(ust);
        bolme.BringToFront();

        SohbeteYaz("Asistan", "Merhaba! Ne almak istediğinizi yazın, bütçenize uygun sepeti en ucuz mağazalardan ben hazırlayayım.");
    }

    private async Task SorAsync()
    {
        string istek = _istek.Text.Trim();
        if (istek.Length == 0)
        {
            Mesaj.Uyari("Lütfen asistana ne almak istediğinizi yazın.");
            return;
        }

        // Kullanıcının seçimine göre strateji nesnesi (çok biçimlilik)
        IMagazaSecimStratejisi strateji = (int)_strateji.EditValue == 1
            ? new TekMagazaStratejisi()
            : new EnUcuzMagazaStratejisi();

        SohbeteYaz("Siz", istek);
        Yukleniyor(true);

        try
        {
            var sonuc = await _asistan.SepetOlusturAsync(AnaForm.AktifKullanici.Id, istek, strateji);

            SohbeteYaz("Asistan", sonuc.Aciklama);
            if (sonuc.Cikarilanlar.Count > 0)
                SohbeteYaz("Asistan", $"Bütçenize ({sonuc.Butce:N2} TL) sığması için şunları çıkardım: {string.Join(", ", sonuc.Cikarilanlar)}.");
            if (sonuc.Bulunamayanlar.Count > 0)
                SohbeteYaz("Asistan", $"Şu ürünleri stokta bulamadım: {string.Join(", ", sonuc.Bulunamayanlar)}.");

            SonucuGoster(sonuc);
        }
        catch (YapayZekaException ex)
        {
            SohbeteYaz("Asistan", "⚠ " + ex.Message);
        }
        catch (IsKuraliException ex)
        {
            SohbeteYaz("Asistan", "⚠ " + ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata("Beklenmeyen bir hata oluştu:\n" + ex.Message);
        }
        finally
        {
            Yukleniyor(false);
        }
    }

    private void SonucuGoster(AsistanSonucu sonuc)
    {
        _sonucTablosu.DataSource = sonuc.Secimler.Select(s => new SonucSatiri
        {
            Urun = s.MagazaUrun.Urun!.Ad,
            Magaza = s.MagazaUrun.Magaza!.Ad,
            Adet = s.Adet,
            BirimFiyat = s.MagazaUrun.Fiyat,
            AraToplam = s.AraToplam
        }).ToList();

        var araToplamSutunu = _sonucGorunumu.Columns[nameof(SonucSatiri.AraToplam)];
        if (araToplamSutunu != null && araToplamSutunu.Summary.Count == 0)
            araToplamSutunu.Summary.Add(SummaryItemType.Sum, nameof(SonucSatiri.AraToplam), "Toplam: {0:N2} TL");

        _sonucGorunumu.BestFitColumns();

        decimal tasarruf = _sepetServisi.TasarrufHesapla(_sepetServisi.AktifSepetiGetir(AnaForm.AktifKullanici.Id));
        _ozet.Text = $"Toplam: {sonuc.Toplam:N2} TL   •   Bütçe: {sonuc.Butce:N2} TL   •   Tasarruf: {tasarruf:N2} TL";
        _sepeteGit.Enabled = sonuc.Secimler.Count > 0;
    }

    private void SohbeteYaz(string kim, string mesaj)
    {
        _sohbet.Text += $"[{DateTime.Now:HH:mm}] {kim}:{Environment.NewLine}{mesaj}{Environment.NewLine}{Environment.NewLine}";
        _sohbet.SelectionStart = _sohbet.Text.Length;
        _sohbet.ScrollToCaret();
    }

    private void Yukleniyor(bool durum)
    {
        _bekleme.Visible = durum;
        _sorButonu.Enabled = !durum;
        _sorButonu.Text = durum ? "Düşünüyor..." : "Asistana Sor";
        Cursor = durum ? Cursors.WaitCursor : Cursors.Default;
    }

    private class SonucSatiri
    {
        [Display(Name = "Ürün")] public string Urun { get; set; } = "";
        [Display(Name = "Mağaza")] public string Magaza { get; set; } = "";
        public int Adet { get; set; }
        [Display(Name = "Birim Fiyat"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal BirimFiyat { get; set; }
        [Display(Name = "Ara Toplam"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal AraToplam { get; set; }
    }
}
