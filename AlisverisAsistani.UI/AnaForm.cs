using AlisverisAsistani.Business.Services;
using AlisverisAsistani.DataAccess.Concrete;
using AlisverisAsistani.Entities;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI
{
    // Uygulamanın ana penceresi: üstte Ribbon menü, ortada seçilen ekran, altta durum çubuğu
    public partial class AnaForm : RibbonForm
    {
        // Seçilen ekranın açılacağı orta alan
        private readonly PanelControl _icerik = new()
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };

        // Alttaki durum çubuğu yazıları
        private readonly BarStaticItem _kullaniciBilgisi = new();
        private readonly BarStaticItem _butceBilgisi = new();

        // Uygulamayı kullanan kişi (tüm ekranlar buradan okur)
        public static Kullanici AktifKullanici { get; private set; } = null!;

        public AnaForm()
        {
            InitializeComponent();

            Text = "Otonom Alışveriş Asistanı";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);

            AktifKullanici = new Repository<Kullanici>().GetirHepsi().First();

            MenuyuOlustur();
            DurumCubugunuOlustur();

            Controls.Add(_icerik);
            _icerik.BringToFront();   // ribbon ile durum çubuğu arasındaki alanı doldursun

            // Uygulama açılınca ilk olarak asistan ekranı gelsin
            AsistaniAc();
        }

        // ---------------- Ribbon menü ----------------

        private void MenuyuOlustur()
        {
            ribbon.Pages.Clear();
            ribbon.ShowApplicationButton = DefaultBoolean.False;
            ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

            // 1. sekme: Alışveriş
            var alisveris = SayfaEkle("Alışveriş");
            var grupAlisveris = GrupEkle(alisveris, "Alışveriş");
            ButonEkle(grupAlisveris, "Asistan", "Find", AsistaniAc);
            ButonEkle(grupAlisveris, "Sepetim", "BO_Order", SepetiAc);
            ButonEkle(grupAlisveris, "Siparişlerim", "BO_Sale", () => EkranAc("Siparişlerim", () => new Ekranlar.SiparislerEkrani()));

            // 2. sekme: Katalog (yönetim ekranları)
            var katalog = SayfaEkle("Katalog");
            var grupKatalog = GrupEkle(katalog, "Katalog Yönetimi");
            ButonEkle(grupKatalog, "Ürünler", "BO_Product", () => EkranAc("Ürünler", () => new Ekranlar.UrunlerEkrani()));
            ButonEkle(grupKatalog, "Kategoriler", "BO_Category", () => EkranAc("Kategoriler", () => new Ekranlar.KategorilerEkrani()));
            ButonEkle(grupKatalog, "Mağazalar", "BO_Address", () => EkranAc("Mağazalar", () => new Ekranlar.MagazalarEkrani()));

            // 3. sekme: Raporlar
            var raporlar = SayfaEkle("Raporlar");
            var grupRapor = GrupEkle(raporlar, "Raporlar");
            ButonEkle(grupRapor, "Harcama Raporu", "Chart", () => EkranAc("Harcama Raporu", () => new Ekranlar.RaporEkrani()));

            // 4. sekme: Geliştirici (sunumdan önce kaldırılabilir)
            var gelistirici = SayfaEkle("Geliştirici");
            var grupTest = GrupEkle(gelistirici, "Test");
            ButonEkle(grupTest, "Test Ekranı", "Bug", () => new Form1().Show());
        }

        private RibbonPage SayfaEkle(string baslik)
        {
            var sayfa = new RibbonPage(baslik);
            ribbon.Pages.Add(sayfa);
            return sayfa;
        }

        private static RibbonPageGroup GrupEkle(RibbonPage sayfa, string baslik)
        {
            var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false, ShowCaptionButton = false };
            sayfa.Groups.Add(grup);
            return grup;
        }

        private void ButonEkle(RibbonPageGroup grup, string baslik, string ikon, Action tiklaninca)
        {
            var buton = new BarButtonItem(ribbon.Manager, baslik)
            {
                RibbonStyle = RibbonItemStyles.Large
            };
            buton.ImageOptions.ImageUri.Uri = ikon;   // DevExpress'in hazır simge galerisinden
            buton.ItemClick += (_, _) => tiklaninca();
            grup.ItemLinks.Add(buton);
        }

        // ---------------- Durum çubuğu ----------------

        private void DurumCubugunuOlustur()
        {
            ribbon.Items.Add(_kullaniciBilgisi);
            ribbon.Items.Add(_butceBilgisi);
            ribbonStatusBar.ItemLinks.Add(_kullaniciBilgisi);
            ribbonStatusBar.ItemLinks.Add(_butceBilgisi, beginGroup: true);
            DurumCubugunuGuncelle();
        }

        // Sipariş verilince ekranlar bunu çağırıp kalan bütçeyi günceller
        public void DurumCubugunuGuncelle()
        {
            _kullaniciBilgisi.Caption = $"Kullanıcı: {AktifKullanici.AdSoyad}";
            try
            {
                decimal kalan = new SepetServisi().KalanButce(AktifKullanici.Id);
                _butceBilgisi.Caption = $"Bu ay kalan bütçe: {kalan:N2} TL";
            }
            catch (Exception)
            {
                _butceBilgisi.Caption = "Bütçe bilgisi alınamadı";
            }
        }

        // ---------------- Ekran açma ----------------

        // Diğer ekranlar da bunları çağırabilir (ör. asistandan "Sepetime Git")
        public void AsistaniAc() => EkranAc("Asistan", () => new Ekranlar.AsistanEkrani());
        public void SepetiAc() => EkranAc("Sepetim", () => new Ekranlar.SepetEkrani());

        private void EkranAc(string baslik, Func<Control> ekranOlustur)
        {
            // Önceki ekranı kapat
            foreach (var eskiEkran in _icerik.Controls.Cast<Control>().ToList())
                eskiEkran.Dispose();

            var ekran = ekranOlustur();
            ekran.Dock = DockStyle.Fill;
            _icerik.Controls.Add(ekran);

            Text = $"Otonom Alışveriş Asistanı - {baslik}";
            DurumCubugunuGuncelle();
        }

        // Henüz yapılmamış ekranlar için geçici yazı
        private static Control YapimAsamasinda(string baslik)
        {
            var yazi = new LabelControl
            {
                Text = $"{baslik} ekranı yakında burada olacak",
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = DockStyle.Fill
            };
            yazi.Appearance.Font = new Font("Segoe UI", 16);
            yazi.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            yazi.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            return yazi;
        }
    }
}
