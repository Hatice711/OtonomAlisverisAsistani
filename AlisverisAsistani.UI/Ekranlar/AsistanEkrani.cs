using System.ComponentModel.DataAnnotations;
using System.Drawing.Drawing2D;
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

// Asistan ekranı: solda mesaj balonlu sohbet, sağda asistanın hazırladığı sepet
public class AsistanEkrani : XtraUserControl
{
    private static readonly Color ArkaPlan = Color.FromArgb(245, 247, 251);
    private static readonly Color Mavi = Color.FromArgb(37, 99, 235);
    private static readonly Color AcikGri = Color.FromArgb(232, 236, 242);

    private readonly AlisverisAsistaniServisi _asistan = new(new OllamaServisi());
    private readonly SepetServisi _sepetServisi = new();
    private readonly string? _baslangicIstegi;

    private readonly TextEdit _istek = new();
    private readonly RadioGroup _strateji = new() { Size = new Size(600, 32) };
    private readonly SimpleButton _sorButonu = new() { Text = "Gönder", Size = new Size(120, 38) };

    private readonly FlowLayoutPanel _sohbet = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        BackColor = Color.White,
        Padding = new Padding(12)
    };

    private readonly GridControl _sonucTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _sonucGorunumu;
    private readonly Label _ozet = new();
    private readonly SimpleButton _sepeteGit = new() { Text = "Sepetime Git  →", Size = new Size(170, 38), Enabled = false };

    public AsistanEkrani(string? baslangicIstegi = null)
    {
        _baslangicIstegi = baslangicIstegi;

        // ================= SOL: Sohbet =================
        var sohbetBasligi = Baslik("Alışveriş Asistanı", "Ne almak istediğini yaz, bütçene uygun sepeti en ucuz mağazalardan hazırlayayım.");

        // Örnek istekler
        var ornekler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White, Padding = new Padding(8, 4, 8, 0) };
        foreach (var ornek in new[] { "500 TL ile kahvaltılık al", "250 TL ile temizlik malzemesi al", "Film gecesi için atıştırmalık al" })
        {
            var buton = new SimpleButton { Text = ornek, AutoSize = true, Height = 28 };
            buton.Click += (_, _) => { _istek.Text = ornek; _istek.Focus(); };
            ornekler.Controls.Add(buton);
        }

        // Alt kısım: strateji seçimi + mesaj yazma kutusu
        _strateji.Properties.Items.Add(new RadioGroupItem(0, "Her ürünü en ucuz mağazadan al"));
        _strateji.Properties.Items.Add(new RadioGroupItem(1, "Hepsini tek mağazadan al"));
        _strateji.Properties.Columns = 2;
        _strateji.EditValue = 0;

        _istek.Properties.NullValuePrompt = "Mesajını yaz... (ör. 500 TL ile kahvaltılık alışveriş yap)";
        _istek.Properties.Appearance.Font = new Font("Segoe UI", 11);
        _istek.Dock = DockStyle.Fill;
        _istek.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await SorAsync(); } };

        _sorButonu.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        _sorButonu.Dock = DockStyle.Right;
        _sorButonu.Click += async (_, _) => await SorAsync();

        var yazmaSatiri = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White };
        yazmaSatiri.Controls.Add(_istek);
        yazmaSatiri.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8, BackColor = Color.White });
        yazmaSatiri.Controls.Add(_sorButonu);

        var altBolum = new Panel { Dock = DockStyle.Bottom, Height = 96, BackColor = Color.White, Padding = new Padding(12, 6, 12, 10) };
        altBolum.Controls.Add(yazmaSatiri);
        var stratejiSatiri = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White };
        stratejiSatiri.Controls.Add(_strateji);
        altBolum.Controls.Add(stratejiSatiri);

        var solKart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        solKart.Controls.Add(_sohbet);
        solKart.Controls.Add(ornekler);
        solKart.Controls.Add(sohbetBasligi);
        solKart.Controls.Add(altBolum);
        _sohbet.BringToFront();

        // ================= SAĞ: Hazırlanan sepet =================
        _sonucGorunumu = new GridView(_sonucTablosu);
        _sonucTablosu.MainView = _sonucGorunumu;
        _sonucGorunumu.OptionsBehavior.Editable = false;
        _sonucGorunumu.OptionsView.ShowGroupPanel = false;
        _sonucGorunumu.OptionsView.ShowFooter = true;

        var sepetBasligi = Baslik("Hazırlanan Sepet", "Asistanın seçtiği ürünler ve en ucuz oldukları mağazalar");

        _ozet.Font = new Font("Segoe UI Semibold", 11);
        _ozet.ForeColor = Color.FromArgb(31, 41, 55);
        _ozet.Dock = DockStyle.Fill;
        _ozet.TextAlign = ContentAlignment.MiddleLeft;
        _ozet.Text = "Henüz sepet hazırlanmadı.";

        _sepeteGit.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        _sepeteGit.Dock = DockStyle.Right;
        _sepeteGit.Click += (_, _) => (FindForm() as AnaForm)?.SepetiAc();

        var sagAlt = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = Color.White, Padding = new Padding(12, 10, 12, 10) };
        sagAlt.Controls.Add(_ozet);
        sagAlt.Controls.Add(_sepeteGit);

        var sagKart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        sagKart.Controls.Add(_sonucTablosu);
        sagKart.Controls.Add(sepetBasligi);
        sagKart.Controls.Add(sagAlt);
        _sonucTablosu.BringToFront();

        // ================= İki kart yan yana =================
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = ArkaPlan, Padding = new Padding(16) };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        solKart.Margin = new Padding(0, 0, 8, 0);
        sagKart.Margin = new Padding(8, 0, 0, 0);
        duzen.Controls.Add(solKart, 0, 0);
        duzen.Controls.Add(sagKart, 1, 0);
        Controls.Add(duzen);

        _sohbet.Resize += (_, _) => { foreach (Panel satir in _sohbet.Controls) Hizala(satir); };

        Load += async (_, _) =>
        {
            MesajEkle("Merhaba! Ne almak istediğini yaz, bütçene uygun sepeti en ucuz mağazalardan ben hazırlayayım.", benim: false);
            if (!string.IsNullOrWhiteSpace(_baslangicIstegi))
            {
                _istek.Text = _baslangicIstegi;
                await SorAsync();
            }
        };
    }

    // ---------------- Asistana sorma ----------------

    private async Task SorAsync()
    {
        string istek = _istek.Text.Trim();
        if (istek.Length == 0 || !_sorButonu.Enabled)
            return;

        IMagazaSecimStratejisi strateji = (int)_strateji.EditValue == 1
            ? new TekMagazaStratejisi()
            : new EnUcuzMagazaStratejisi();

        MesajEkle(istek, benim: true);
        _istek.Text = "";
        var dusunuyor = MesajEkle("Düşünüyorum, ürünlere ve fiyatlara bakıyorum...", benim: false, soluk: true);
        Yukleniyor(true);

        try
        {
            var sonuc = await _asistan.SepetOlusturAsync(AnaForm.AktifKullanici.Id, istek, strateji);
            MesajiSil(dusunuyor);

            MesajEkle(sonuc.Aciklama, benim: false);
            if (sonuc.Cikarilanlar.Count > 0)
                MesajEkle($"Bütçene ({sonuc.Butce:N2} TL) sığması için şunları çıkardım: {string.Join(", ", sonuc.Cikarilanlar)}.", benim: false);
            if (sonuc.Bulunamayanlar.Count > 0)
                MesajEkle($"Şu ürünleri stokta bulamadım: {string.Join(", ", sonuc.Bulunamayanlar)}.", benim: false);

            SonucuGoster(sonuc);
        }
        catch (Exception ex) when (ex is YapayZekaException or IsKuraliException)
        {
            MesajiSil(dusunuyor);
            MesajEkle("Üzgünüm, bir sorun oldu: " + ex.Message, benim: false);
        }
        catch (Exception ex)
        {
            MesajiSil(dusunuyor);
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
        _ozet.Text = $"Toplam {sonuc.Toplam:N2} TL   •   Bütçe {sonuc.Butce:N2} TL   •   Tasarruf {tasarruf:N2} TL";
        _sepeteGit.Enabled = sonuc.Secimler.Count > 0;
    }

    private void Yukleniyor(bool durum)
    {
        _sorButonu.Enabled = !durum;
        _istek.Enabled = !durum;
        _sorButonu.Text = durum ? "Bekle..." : "Gönder";
    }

    // ---------------- Mesaj balonları ----------------

    private int SatirGenisligi => Math.Max(200, _sohbet.ClientSize.Width - _sohbet.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

    private Panel MesajEkle(string mesaj, bool benim, bool soluk = false)
    {
        var yaziTipi = new Font("Segoe UI", 10.5f, soluk ? FontStyle.Italic : FontStyle.Regular);
        int enFazlaGenislik = (int)(SatirGenisligi * 0.78);
        var olcu = TextRenderer.MeasureText(mesaj, yaziTipi, new Size(enFazlaGenislik - 28, 0), TextFormatFlags.WordBreak);

        var balon = new Label
        {
            Text = mesaj,
            Font = yaziTipi,
            AutoSize = false,
            Size = new Size(olcu.Width + 30, olcu.Height + 20),
            Padding = new Padding(12, 9, 12, 9),
            BackColor = benim ? Mavi : AcikGri,
            ForeColor = benim ? Color.White : (soluk ? Color.Gray : Color.FromArgb(31, 41, 55))
        };
        balon.Region = Yuvarlak(balon.Size, 16);

        string kim = benim ? "Sen" : "Asistan";
        var bilgiYaziTipi = new Font("Segoe UI", 8.5f);
        var bilgi = new Label
        {
            Text = $"{kim}  •  {DateTime.Now:HH:mm}",
            Font = bilgiYaziTipi,
            ForeColor = Color.Gray,
            AutoSize = false,
            Size = TextRenderer.MeasureText($"{kim}  •  {DateTime.Now:HH:mm}", bilgiYaziTipi) + new Size(6, 2),
            Top = 0
        };
        balon.Top = bilgi.Height + 2;

        var satir = new Panel { Height = balon.Bottom + 4, Margin = new Padding(0, 2, 0, 8), Tag = benim, BackColor = Color.White };
        satir.Controls.Add(bilgi);
        satir.Controls.Add(balon);
        Hizala(satir);

        _sohbet.Controls.Add(satir);
        _sohbet.ScrollControlIntoView(satir);
        return satir;
    }

    private void MesajiSil(Panel satir)
    {
        _sohbet.Controls.Remove(satir);
        satir.Dispose();
    }

    // Senin mesajların sağda, asistanınkiler solda.
    // Pencere boyutu değişince balonlar da yeni genişliğe göre yeniden ölçülür.
    private void Hizala(Panel satir)
    {
        satir.Width = SatirGenisligi;
        bool benim = (bool)satir.Tag!;

        var balon = satir.Controls[1];
        int enFazlaGenislik = (int)(SatirGenisligi * 0.78);
        var olcu = TextRenderer.MeasureText(balon.Text, balon.Font, new Size(enFazlaGenislik - 28, 0), TextFormatFlags.WordBreak);
        balon.Size = new Size(olcu.Width + 30, olcu.Height + 20);
        balon.Region = Yuvarlak(balon.Size, 16);
        satir.Height = balon.Bottom + 4;

        foreach (Control parca in satir.Controls)
            parca.Left = benim ? satir.Width - parca.Width - 4 : 4;
    }

    // ---------------- Görsel yardımcılar ----------------

    private static Panel Baslik(string baslik, string aciklama)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(16, 10, 16, 6) };
        var alt = new Label { Text = aciklama, Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.Gray };
        var ust = new Label { Text = baslik, Dock = DockStyle.Top, Height = 36, Font = new Font("Segoe UI Semibold", 14), ForeColor = Color.FromArgb(17, 24, 39) };
        panel.Controls.Add(alt);
        panel.Controls.Add(ust);
        return panel;
    }

    private static Region Yuvarlak(Size boyut, int yaricap)
    {
        var yol = new GraphicsPath();
        yol.AddArc(0, 0, yaricap, yaricap, 180, 90);
        yol.AddArc(boyut.Width - yaricap, 0, yaricap, yaricap, 270, 90);
        yol.AddArc(boyut.Width - yaricap, boyut.Height - yaricap, yaricap, yaricap, 0, 90);
        yol.AddArc(0, boyut.Height - yaricap, yaricap, yaricap, 90, 90);
        yol.CloseFigure();
        return new Region(yol);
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
