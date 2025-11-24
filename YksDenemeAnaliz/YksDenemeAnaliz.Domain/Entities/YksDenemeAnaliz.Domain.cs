// YksDenemeAnaliz.Domain/Entities/Kurum.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Kurum
    {
        public int KurumId { get; set; }
        public string KurumAdi { get; set; } = null!;
        public string KurumTuru { get; set; } = null!;
        public string? Sehir { get; set; }
        public string? Ilce { get; set; }
        public string? Adres { get; set; }

        // Navigations
        public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
        public ICollection<RehberOgretmen> RehberOgretmenler { get; set; } = new List<RehberOgretmen>();
    }
}

// YksDenemeAnaliz.Domain/Entities/Ders.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Ders
    {
        public int DersId { get; set; }
        public string DersAdi { get; set; } = null!;

        public ICollection<Konu> Konular { get; set; } = new List<Konu>();
        public ICollection<SinavDersBolum> SinavDersBolumleri { get; set; } = new List<SinavDersBolum>();
    }
}

// YksDenemeAnaliz.Domain/Entities/Konu.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Konu
    {
        public int KonuId { get; set; }
        public int DersId { get; set; }
        public string KonuAdi { get; set; } = null!;

        public Ders? Ders { get; set; }
        public ICollection<Soru> Sorular { get; set; } = new List<Soru>();
    }
}

// YksDenemeAnaliz.Domain/Entities/Ogrenci.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Ogrenci
    {
        public int OgrId { get; set; }
        public int KurumId { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string Numara { get; set; } = null!;
        public string? Sinif { get; set; }
        public string? Sube { get; set; }

        public Kurum? Kurum { get; set; }
        public ICollection<OgrenciCevap> OgrenciCevaplar { get; set; } = new List<OgrenciCevap>();
    }
}

// YksDenemeAnaliz.Domain/Entities/RehberOgretmen.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class RehberOgretmen
    {
        public int RehberId { get; set; }
        public int KurumId { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string? Brans { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }

        public Kurum? Kurum { get; set; }
        public ICollection<OgrenciCevap> GirilenOgrenciCevaplari { get; set; } = new List<OgrenciCevap>();
    }
}

// YksDenemeAnaliz.Domain/Entities/Sinav.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Sinav
    {
        public int SinavId { get; set; }
        public string? SinavAdi { get; set; }
        public DateTime Tarih { get; set; }
        public string? Aciklama { get; set; }

        public ICollection<SinavDersBolum> SinavDersBolumleri { get; set; } = new List<SinavDersBolum>();
        public ICollection<Soru> Sorular { get; set; } = new List<Soru>();
        public ICollection<OgrenciCevap> OgrenciCevaplar { get; set; } = new List<OgrenciCevap>();
    }
}

// YksDenemeAnaliz.Domain/Entities/SinavDersBolum.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class SinavDersBolum
    {
        public int BolumId { get; set; }
        public int SinavId { get; set; }
        public int DersId { get; set; }
        public int BaslangicSoruNo { get; set; }
        public int BitisSoruNo { get; set; }

        public Sinav? Sinav { get; set; }
        public Ders? Ders { get; set; }
    }
}

// YksDenemeAnaliz.Domain/Entities/Soru.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class Soru
    {
        public int SoruId { get; set; }
        public int SinavId { get; set; }
        public int SoruNo { get; set; }
        public int KonuId { get; set; }
        public string DogruCevap { get; set; } = null!; // char(1) -> string(1)

        public Sinav? Sinav { get; set; }
        public Konu? Konu { get; set; }
        public ICollection<OgrenciCevap> OgrenciCevaplar { get; set; } = new List<OgrenciCevap>();
    }
}

// YksDenemeAnaliz.Domain/Entities/OgrenciCevap.cs
namespace YksDenemeAnaliz.YksDenemeAnaliz.Domain.Entities
{
    public class OgrenciCevap
    {
        public int OgrCevapId { get; set; }
        public int OgrId { get; set; }
        public int SinavId { get; set; }
        public int SoruId { get; set; }

        public string? OgrenciCevapDegeri { get; set; } // DB'de OgrenciCevap
        public bool? DogruMu { get; set; }
        public string GirisTipi { get; set; } = null!; // 'Optik' / 'Manuel'
        public int? GirisYapanRehberId { get; set; }
        public DateTime GirisTarihi { get; set; }

        public Ogrenci? Ogrenci { get; set; }
        public Sinav? Sinav { get; set; }
        public Soru? Soru { get; set; }
        public RehberOgretmen? GirisYapanRehber { get; set; }
    }
}
