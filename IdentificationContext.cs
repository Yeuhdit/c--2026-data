// שתי השורות הבאות הן הקסם - הן מייבאות את הטבלאות והממשקים מהרפוזיטורי!
using c__nRepository_2026.Entities;
using c__nRepository_2026.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace c__2026_data
{
    public class IdentificationContext : DbContext,IContext
    {
        public IdentificationContext(DbContextOptions<IdentificationContext> options) : base(options)
        {
        }

        public DbSet<Character> Characters { get; set; }
        public DbSet<DetectedCharacter> DetectedCharacters { get; set; }
        public DbSet<Gallery> Galleries { get; set; }

        // כאן אנחנו מונעים את הבלבול של המילה Image פעם אחת ולתמיד:
        public DbSet<c__nRepository_2026.Entities.Image> Images { get; set; }

        public DbSet<User> Users { get; set; }
    }
}