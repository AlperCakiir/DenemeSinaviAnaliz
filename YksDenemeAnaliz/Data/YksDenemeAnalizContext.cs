using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities;

namespace YksDenemeAnaliz.Infrastructure.Data
{
    public class YksDenemeAnalizContext : DbContext
    {
        public YksDenemeAnalizContext(DbContextOptions<YksDenemeAnalizContext> options)
            : base(options)
        {
        }

        public DbSet<Kurum> Kurumlar => Set<Kurum>();
        public DbSet<Ders> Dersler => Set<Ders>();
        public DbSet<Konu> Konular => Set<Konu>();
        public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
        public DbSet<RehberOgretmen> RehberOgretmenler => Set<RehberOgretmen>();
        public DbSet<Sinav> Sinavlar => Set<Sinav>();
        public DbSet<SinavDersBolum> SinavDersBolumleri => Set<SinavDersBolum>();
        public DbSet<Soru> Sorular => Set<Soru>();
        public DbSet<OgrenciCevap> OgrenciCevaplar => Set<OgrenciCevap>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureKurum(modelBuilder);
            ConfigureDers(modelBuilder);
            ConfigureKonu(modelBuilder);
            ConfigureOgrenci(modelBuilder);
            ConfigureRehberOgretmen(modelBuilder);
            ConfigureSinav(modelBuilder);
            ConfigureSinavDersBolum(modelBuilder);
            ConfigureSoru(modelBuilder);
            ConfigureOgrenciCevap(modelBuilder);
        }

        private void ConfigureKurum(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Kurum>();

            entity.ToTable("t_Kurum");

            entity.HasKey(k => k.KurumId);
            entity.Property(k => k.KurumId).HasColumnName("KurumID");

            entity.Property(k => k.KurumAdi)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(k => k.KurumTuru)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(k => k.Sehir)
                .HasMaxLength(100);

            entity.Property(k => k.Ilce)
                .HasMaxLength(100);

            entity.Property(k => k.Adres)
                .HasMaxLength(250);

            entity.HasIndex(k => new { k.KurumAdi, k.KurumTuru })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_Kurum_KurumAdi_KurumTuru");
        }

        private void ConfigureDers(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Ders>();

            entity.ToTable("t_Ders");

            entity.HasKey(d => d.DersId);
            entity.Property(d => d.DersId).HasColumnName("DersID");

            entity.Property(d => d.DersAdi)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(d => d.DersAdi)
                  .IsUnique()
                  .HasDatabaseName("UQ_t_Ders_DersAdi");
        }

        private void ConfigureKonu(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Konu>();

            entity.ToTable("t_Konu");

            entity.HasKey(k => k.KonuId);
            entity.Property(k => k.KonuId).HasColumnName("KonuID");

            entity.Property(k => k.KonuAdi)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(k => k.DersId).HasColumnName("DersID");

            entity.HasOne(k => k.Ders)
                  .WithMany(d => d.Konular)
                  .HasForeignKey(k => k.DersId)
                  .HasConstraintName("FK_t_Konu_t_Ders");

            entity.HasIndex(k => new { k.DersId, k.KonuAdi })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_Konu_DersID_KonuAdi");
        }

        private void ConfigureOgrenci(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Ogrenci>();

            entity.ToTable("t_Ogrenci");

            entity.HasKey(o => o.OgrId);
            entity.Property(o => o.OgrId).HasColumnName("OgrID");

            entity.Property(o => o.KurumId).HasColumnName("KurumID");

            entity.Property(o => o.AdSoyad)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(o => o.Numara)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(o => o.Sinif)
                .HasMaxLength(20);

            entity.Property(o => o.Sube)
                .HasMaxLength(10);

            entity.HasOne(o => o.Kurum)
                  .WithMany(k => k.Ogrenciler)
                  .HasForeignKey(o => o.KurumId)
                  .HasConstraintName("FK_t_Ogrenci_t_Kurum");

            entity.HasIndex(o => new { o.KurumId, o.Numara })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_Ogrenci_KurumID_Numara");
        }

        private void ConfigureRehberOgretmen(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<RehberOgretmen>();

            entity.ToTable("t_RehberOgretmen");

            entity.HasKey(r => r.RehberId);
            entity.Property(r => r.RehberId).HasColumnName("RehberID");

            entity.Property(r => r.KurumId).HasColumnName("KurumID");

            entity.Property(r => r.AdSoyad)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(r => r.Brans)
                .HasMaxLength(100);

            entity.Property(r => r.Telefon)
                .HasMaxLength(20);

            entity.Property(r => r.Email)
                .HasMaxLength(150);

            entity.HasOne(r => r.Kurum)
                  .WithMany(k => k.RehberOgretmenler)
                  .HasForeignKey(r => r.KurumId)
                  .HasConstraintName("FK_t_RehberOgretmen_t_Kurum");
        }

        private void ConfigureSinav(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Sinav>();

            entity.ToTable("t_Sinav");

            entity.HasKey(s => s.SinavId);
            entity.Property(s => s.SinavId).HasColumnName("SinavID");

            entity.Property(s => s.SinavAdi)
                .HasMaxLength(150);

            entity.Property(s => s.Tarih)
                .IsRequired()
                .HasColumnType("date");

            entity.Property(s => s.Aciklama)
                .HasMaxLength(250);
        }

        private void ConfigureSinavDersBolum(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<SinavDersBolum>();

            entity.ToTable("t_SinavDersBolum");

            entity.HasKey(b => b.BolumId);
            entity.Property(b => b.BolumId).HasColumnName("BolumID");

            entity.Property(b => b.SinavId).HasColumnName("SinavID");
            entity.Property(b => b.DersId).HasColumnName("DersID");

            entity.Property(b => b.BaslangicSoruNo).IsRequired();
            entity.Property(b => b.BitisSoruNo).IsRequired();

            entity.HasOne(b => b.Sinav)
                  .WithMany(s => s.SinavDersBolumleri)
                  .HasForeignKey(b => b.SinavId)
                  .HasConstraintName("FK_t_SinavDersBolum_t_Sinav");

            entity.HasOne(b => b.Ders)
                  .WithMany(d => d.SinavDersBolumleri)
                  .HasForeignKey(b => b.DersId)
                  .HasConstraintName("FK_t_SinavDersBolum_t_Ders");

            // UNIQUE (SinavID, DersID, BaslangicSoruNo, BitisSoruNo)
            entity.HasIndex(b => new { b.SinavId, b.DersId, b.BaslangicSoruNo, b.BitisSoruNo })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_SinavDersBolum_Sinav_Ders_Aralik");

            // CHECK (BaslangicSoruNo <= BitisSoruNo)
            entity.HasCheckConstraint(
                "CK_t_SinavDersBolum_SoruAraligi",
                "[BaslangicSoruNo] <= [BitisSoruNo]"
            );
        }

        private void ConfigureSoru(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Soru>();

            entity.ToTable("t_Soru");

            entity.HasKey(s => s.SoruId);
            entity.Property(s => s.SoruId).HasColumnName("SoruID");

            entity.Property(s => s.SinavId).HasColumnName("SinavID");
            entity.Property(s => s.KonuId).HasColumnName("KonuID");

            entity.Property(s => s.SoruNo)
                .IsRequired();

            entity.Property(s => s.DogruCevap)
                .IsRequired()
                .HasColumnType("char(1)");

            entity.HasOne(s => s.Sinav)
                  .WithMany(sv => sv.Sorular)
                  .HasForeignKey(s => s.SinavId)
                  .HasConstraintName("FK_t_Soru_t_Sinav");

            entity.HasOne(s => s.Konu)
                  .WithMany(k => k.Sorular)
                  .HasForeignKey(s => s.KonuId)
                  .HasConstraintName("FK_t_Soru_t_Konu");

            entity.HasIndex(s => new { s.SinavId, s.SoruNo })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_Soru_SinavID_SoruNo");
        }

        private void ConfigureOgrenciCevap(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<OgrenciCevap>();

            entity.ToTable("t_OgrenciCevap");

            entity.HasKey(o => o.OgrCevapId);
            entity.Property(o => o.OgrCevapId).HasColumnName("OgrCevapID");

            entity.Property(o => o.OgrId).HasColumnName("OgrID");
            entity.Property(o => o.SinavId).HasColumnName("SinavID");
            entity.Property(o => o.SoruId).HasColumnName("SoruID");
            entity.Property(o => o.GirisYapanRehberId).HasColumnName("GirisYapanRehberID");

            entity.Property(o => o.OgrenciCevapDegeri)
                  .HasColumnName("OgrenciCevap")
                  .HasColumnType("char(1)");

            entity.Property(o => o.DogruMu)
                  .HasColumnType("bit");

            entity.Property(o => o.GirisTipi)
                  .IsRequired()
                  .HasMaxLength(20);

            entity.Property(o => o.GirisTarihi)
                  .HasColumnType("datetime2")
                  .HasDefaultValueSql("SYSDATETIME()");

            entity.HasOne(o => o.Ogrenci)
                  .WithMany(ogr => ogr.OgrenciCevaplar)
                  .HasForeignKey(o => o.OgrId)
                  .HasConstraintName("FK_t_OgrenciCevap_t_Ogrenci");

            entity.HasOne(o => o.Sinav)
                  .WithMany(s => s.OgrenciCevaplar)
                  .HasForeignKey(o => o.SinavId)
                  .HasConstraintName("FK_t_OgrenciCevap_t_Sinav");

            entity.HasOne(o => o.Soru)
                  .WithMany(s => s.OgrenciCevaplar)
                  .HasForeignKey(o => o.SoruId)
                  .HasConstraintName("FK_t_OgrenciCevap_t_Soru");

            entity.HasOne(o => o.GirisYapanRehber)
                  .WithMany(r => r.GirilenOgrenciCevaplari)
                  .HasForeignKey(o => o.GirisYapanRehberId)
                  .HasConstraintName("FK_t_OgrenciCevap_t_RehberOgretmen");

            entity.HasIndex(o => new { o.OgrId, o.SoruId })
                  .IsUnique()
                  .HasDatabaseName("UQ_t_OgrenciCevap_OgrID_SoruID");
        }
    }
}
