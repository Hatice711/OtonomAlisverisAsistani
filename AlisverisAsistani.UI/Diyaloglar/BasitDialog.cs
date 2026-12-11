using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Diyaloglar;

// Ekle/düzenle pencerelerinin ortak ata sınıfı.
// Alt sınıflar sadece alanlarını ekler ve KaydetmeyiDene() metodunu yazar.
public abstract class BasitDialog : XtraForm
{
    private readonly TableLayoutPanel _tablo = new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        Padding = new Padding(12)
    };

    protected BasitDialog(string baslik)
    {
        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 120);

        _tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        _tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var butonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 52,
            Padding = new Padding(8)
        };

        var iptal = new SimpleButton { Text = "İptal", Width = 100, Height = 32, DialogResult = DialogResult.Cancel };
        var kaydet = new SimpleButton { Text = "Kaydet", Width = 100, Height = 32 };
        kaydet.Click += (_, _) => Mesaj.Calistir(() =>
        {
            if (KaydetmeyiDene())
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        });

        butonlar.Controls.Add(iptal);
        butonlar.Controls.Add(kaydet);

        Controls.Add(_tablo);
        Controls.Add(butonlar);
        _tablo.BringToFront();

        AcceptButton = kaydet;
        CancelButton = iptal;
    }

    // Pencereye "Etiket: [kutu]" şeklinde bir satır ekler
    protected void AlanEkle(string etiket, Control kutu)
    {
        kutu.Dock = DockStyle.Fill;
        int satir = _tablo.RowCount;

        _tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        _tablo.Controls.Add(new LabelControl { Text = etiket, Anchor = AnchorStyles.Left }, 0, satir);
        _tablo.Controls.Add(kutu, 1, satir);
        _tablo.RowCount = satir + 1;

        ClientSize = new Size(460, 24 + _tablo.RowCount * 38 + 60);
    }

    // Kaydetme başarılıysa true döner; hata varsa exception fırlatır (Mesaj.Calistir yakalar)
    protected abstract bool KaydetmeyiDene();
}
