using eiser.Models;
using Microsoft.EntityFrameworkCore;

namespace eiser.Data
{
    public class EiserDbContext : DbContext
    {
        public EiserDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<EiserCard> eiserCards { get; set; }
    }
}
