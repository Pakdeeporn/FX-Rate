using FX_Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FX_Data.Contexts
{
    public class DBContext : DbContext
    {
        public DBContext() { }

        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<TbCurrency> TbCurrency { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseInMemoryDatabase("InMemoryDbTest");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TbCurrency>(entity =>
            {
                entity.HasKey(x => x.CurrencyId);

                entity.HasIndex(x => x.CurrencyCode)
                      .IsUnique();

                entity.Property(x => x.CurrencyCode)
                    .HasMaxLength(3)
                    .IsRequired();

                entity.Property(x => x.CurrencyName)
                    .HasMaxLength(200);

                entity.Property(x => x.IsActive)
                    .IsRequired();

                entity.Property(x => x.CreatedBy)
                    .HasMaxLength(4)
                    .IsRequired();

                entity.Property(x => x.CreatedDate)
                    .IsRequired();
            });
        }
    }
}
