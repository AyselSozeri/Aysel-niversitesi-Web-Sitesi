using Microsoft.EntityFrameworkCore;
using AyselUniversitesi.Models;

namespace AyselUniversitesi.Data
{
    public class UniversityContext : DbContext
    {
        public UniversityContext(DbContextOptions<UniversityContext> options)
            : base(options)
        {
        }

        public DbSet<Announcement> Announcements { get; set; }
    }
}
