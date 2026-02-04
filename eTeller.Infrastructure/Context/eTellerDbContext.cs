using eTeller.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace eTeller.Infrastructure.Context
{
    public class eTellerDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public eTellerDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<sp_GalileoManager>().HasNoKey();
        }

    }
}
