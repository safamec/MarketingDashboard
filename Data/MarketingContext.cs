using Microsoft.EntityFrameworkCore;
using MarketingDashboard.Models;

namespace MarketingDashboard.Data
{
    public class MarketingContext : DbContext
    {
        public MarketingContext(DbContextOptions<MarketingContext> options) : base(options) { }

        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
