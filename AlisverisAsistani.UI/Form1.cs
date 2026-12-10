using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Payments;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Business.Strategies;
using AlisverisAsistani.DataAccess.Concrete;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.UI
{
    // GEÇİCİ TEST EKRANI: DevExpress arayüzü yapılınca silinecek
    public partial class Form1 : Form
    {
        private readonly TextBox _log = new()
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            ReadOnly = true
        };

        private readonly UrunServisi _urunServisi = new();
        private readonly SepetServisi _sepetServisi = new();
        private readonly SiparisServisi _siparisServisi = new();
        private readonly int _kullaniciId;

        public Form1()
        {
            InitializeComponent();
            Text = "Test Ekranı (geçici)";
            Width = 1000;
            Height = 650;

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5) };
            panel.Controls.Add(Buton("1) Ürünler", UrunleriListele));
            panel.Controls.Add(Buton("2) En ucuz sepet", () => KahvaltiSepeti(new EnUcuzMagazaStratejisi())));
            panel.Controls.Add(Buton("3) Tek mağaza sepet", () => KahvaltiSepeti(new TekMagazaStratejisi())));
            panel.Controls.Add(Buton("4) Sipariş ver (kapıda)", SiparisVer));
            panel.Controls.Add(Buton("5) Bütçe testi", ButceTesti));

            Controls.Add(_log);
            Controls.Add(panel);

            _kullaniciId = new Repository<Kullanici>().GetirHepsi().First().Id;
        }

        private Button Buton(string yazi, Action islem)
        {
            var buton = new Button { Text = yazi, AutoSize = true };
            buton.Click += (_, _) => Calistir(islem);
            return buton;
        }

        // Tüm butonlar buradan çalışır: hata türüne göre farklı mesaj
        private void Calistir(Action islem)
        {
            try
            {
                islem();
            }
            catch (ButceAsildiException ex)
            {
                Yaz($"[BÜTÇE UYARISI] {ex.Message}");
                Yaz($"Aşım miktarı: {ex.AsimMiktari:N2} TL");
                Yaz("");
            }
            catch (IsKuraliException ex)
            {
                Yaz($"[KURAL] {ex.Message}");
                Yaz("");
            }
            catch (Exception ex)
            {
                Yaz($"[HATA] {ex.Message}");
                Yaz("");
            }
        }

        private void Yaz(string satir) => _log.AppendText(satir + Environment.NewLine);

        private void UrunleriListele()
        {
            var urunler = _urunServisi.Listele();
            Yaz($"--- Toplam {urunler.Count} ürün (ilk 5) ---");

            foreach (var urun in urunler.Take(5))
            {
                var fiyatlar = _urunServisi.FiyatlariGetir(urun.Id);
                var enUcuz = fiyatlar.First();
                Yaz($"{urun.Ad,-26} {urun.Kategori!.Ad,-13} en ucuz: {enUcuz.Fiyat,7:N2} TL ({enUcuz.Magaza!.Ad}), {fiyatlar.Count} mağazada var");
            }
            Yaz("");
        }

        private void KahvaltiSepeti(IMagazaSecimStratejisi strateji)
        {
            var istenenAdlar = new[]
            {
                "Beyaz Peynir 500 g", "Siyah Zeytin 500 g", "Yumurta 15'li",
                "Tam Buğday Ekmeği 400 g", "Siyah Çay 1 kg"
            };

            var istenenler = _urunServisi.Listele()
                .Where(u => istenenAdlar.Contains(u.Ad))
                .ToDictionary(u => u.Id, u => 1);

            _sepetServisi.StratejiIleDoldur(_kullaniciId, istenenler, strateji);
            var sepet = _sepetServisi.AktifSepetiGetir(_kullaniciId);

            Yaz($"--- Strateji: {strateji.Ad} ---");
            foreach (var kalem in sepet.Kalemler)
            {
                Yaz($"{kalem.MagazaUrun!.Urun!.Ad,-26} {kalem.MagazaUrun.Magaza!.Ad,-12} " +
                    $"{kalem.Adet} x {kalem.BirimFiyat,7:N2} = {kalem.AraToplam,8:N2} TL");
            }
            Yaz($"TOPLAM: {sepet.ToplamTutar:N2} TL | Tasarruf: {_sepetServisi.TasarrufHesapla(sepet):N2} TL " +
                $"| Kalan bütçe: {_sepetServisi.KalanButce(_kullaniciId):N2} TL");
            Yaz("");
        }

        private void SiparisVer()
        {
            var (siparis, mesaj) = _siparisServisi.SiparisVer(_kullaniciId, new KapidaOdeme());
            Yaz($"Sipariş #{siparis.Id} oluşturuldu. {mesaj}");
            Yaz($"Kalan bütçe: {_sepetServisi.KalanButce(_kullaniciId):N2} TL");
            Yaz("");
        }

        private void ButceTesti()
        {
            var deterjan = _urunServisi.Listele().First(u => u.Ad.StartsWith("Çamaşır Deterjanı"));

            _sepetServisi.StratejiIleDoldur(_kullaniciId,
                new Dictionary<int, int> { [deterjan.Id] = 15 },
                new EnUcuzMagazaStratejisi());

            var sepet = _sepetServisi.AktifSepetiGetir(_kullaniciId);
            Yaz($"Sepete 15 x {deterjan.Ad} kondu: {sepet.ToplamTutar:N2} TL");

            _sepetServisi.ButceKontrol(_kullaniciId, sepet.ToplamTutar);   // burada hata fırlatmalı
            Yaz("Bütçe yetti (bu beklenmiyordu!)");
        }
    }
}