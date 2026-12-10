using AlisverisAsistani.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AlisverisAsistani.DataAccess.Context;

public class AppDbContext : DbContext
{
    // Her DbSet veritabanında bir tabloya karşılık gelir
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<KullaniciTercih> KullaniciTercihleri => Set<KullaniciTercih>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Magaza> Magazalar => Set<Magaza>();
    public DbSet<MagazaUrun> MagazaUrunleri => Set<MagazaUrun>();
    public DbSet<FiyatGecmisi> FiyatGecmisleri => Set<FiyatGecmisi>();
    public DbSet<Sepet> Sepetler => Set<Sepet>();
    public DbSet<SepetKalemi> SepetKalemleri => Set<SepetKalemi>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<AsistanKaydi> AsistanKayitlari => Set<AsistanKaydi>();

    // Bağlantı bilgisini appsettings.json dosyasından okur
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var baglantiDizesi = config.GetConnectionString("AlisverisDb")
            ?? throw new InvalidOperationException("appsettings.json içinde 'AlisverisDb' bağlantı dizesi bulunamadı.");

        optionsBuilder.UseSqlServer(baglantiDizesi);
    }

    // Tablo kuralları ve ilişkiler
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Para alanları: toplam 10 basamak, virgülden sonra 2 ----
        modelBuilder.Entity<Kullanici>().Property(x => x.AylikButce).HasPrecision(10, 2);
        modelBuilder.Entity<MagazaUrun>().Property(x => x.Fiyat).HasPrecision(10, 2);
        modelBuilder.Entity<FiyatGecmisi>().Property(x => x.EskiFiyat).HasPrecision(10, 2);
        modelBuilder.Entity<FiyatGecmisi>().Property(x => x.YeniFiyat).HasPrecision(10, 2);
        modelBuilder.Entity<SepetKalemi>().Property(x => x.BirimFiyat).HasPrecision(10, 2);
        modelBuilder.Entity<Siparis>().Property(x => x.ToplamTutar).HasPrecision(10, 2);

        // ---- Metin uzunlukları ----
        modelBuilder.Entity<Kullanici>().Property(x => x.AdSoyad).HasMaxLength(100);
        modelBuilder.Entity<Kullanici>().Property(x => x.Email).HasMaxLength(100);
        modelBuilder.Entity<Kategori>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Kategori>().Property(x => x.Aciklama).HasMaxLength(250);
        modelBuilder.Entity<Urun>().Property(x => x.Ad).HasMaxLength(100);
        modelBuilder.Entity<Urun>().Property(x => x.Marka).HasMaxLength(50);
        modelBuilder.Entity<Magaza>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Magaza>().Property(x => x.Adres).HasMaxLength(200);
        modelBuilder.Entity<KullaniciTercih>().Property(x => x.Deger).HasMaxLength(100);
        modelBuilder.Entity<AsistanKaydi>().Property(x => x.Istek).HasMaxLength(1000);

        // ---- Benzersizlik kuralları (aynı değerden iki tane olamaz) ----
        modelBuilder.Entity<Kullanici>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Kategori>().HasIndex(x => x.Ad).IsUnique();
        modelBuilder.Entity<Magaza>().HasIndex(x => x.Ad).IsUnique();
        modelBuilder.Entity<MagazaUrun>().HasIndex(x => new { x.MagazaId, x.UrunId }).IsUnique();

        // ---- İlişkiler ve silme kuralları ----
        // İçinde ürün olan kategori silinemez
        modelBuilder.Entity<Urun>()
            .HasOne(u => u.Kategori)
            .WithMany(k => k.Urunler)
            .HasForeignKey(u => u.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MagazaUrun>()
            .HasOne(mu => mu.Magaza)
            .WithMany(m => m.MagazaUrunleri)
            .HasForeignKey(mu => mu.MagazaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MagazaUrun>()
            .HasOne(mu => mu.Urun)
            .WithMany(u => u.MagazaUrunleri)
            .HasForeignKey(mu => mu.UrunId)
            .OnDelete(DeleteBehavior.Restrict);

        // Mağaza-ürün kaydı silinirse fiyat geçmişi de silinir
        modelBuilder.Entity<FiyatGecmisi>()
            .HasOne(f => f.MagazaUrun)
            .WithMany(mu => mu.FiyatGecmisleri)
            .HasForeignKey(f => f.MagazaUrunId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sepet silinirse içindeki kalemler de silinir
        modelBuilder.Entity<SepetKalemi>()
            .HasOne(k => k.Sepet)
            .WithMany(s => s.Kalemler)
            .HasForeignKey(k => k.SepetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sepette bulunan bir ürün kaydı silinemez
        modelBuilder.Entity<SepetKalemi>()
            .HasOne(k => k.MagazaUrun)
            .WithMany()
            .HasForeignKey(k => k.MagazaUrunId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sepet>()
            .HasOne(s => s.Kullanici)
            .WithMany(k => k.Sepetler)
            .HasForeignKey(s => s.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sepet ile sipariş arasında 1-1 ilişki
        modelBuilder.Entity<Siparis>()
            .HasOne(s => s.Sepet)
            .WithOne(se => se.Siparis)
            .HasForeignKey<Siparis>(s => s.SepetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<KullaniciTercih>()
            .HasOne(t => t.Kullanici)
            .WithMany(k => k.Tercihler)
            .HasForeignKey(t => t.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AsistanKaydi>()
            .HasOne(a => a.Kullanici)
            .WithMany(k => k.AsistanKayitlari)
            .HasForeignKey(a => a.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}