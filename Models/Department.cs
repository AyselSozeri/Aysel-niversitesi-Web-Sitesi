
namespace AyselUniversitesi.Models
{
    public class Department
    {
        public int Id { get; set; }

        // Bölüm adı (örn: Diş Hekimliği)
        public string Name { get; set; }

        // Fakülte (örn: Diş Hekimliği Fakültesi)
        public string Faculty { get; set; }

        // Kısa açıklama
        public string Description { get; set; }
    }
}
