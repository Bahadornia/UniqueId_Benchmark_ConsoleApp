using Microsoft.EntityFrameworkCore;
using UniqueId_Benchmark_ConsoleApp.Models;

namespace UniqueId_Benchmark_ConsoleApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public AppDbContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer("Server=.;Database=UniqueId_Benchmark;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person_ULID>()
            .Property(p => p.Id).HasConversion(p => p.ToString(), p => Ulid.Parse(p));

        modelBuilder.Entity<Person_Snowflake>().HasKey(p => p.Id);
        modelBuilder.Entity<Person_Snowflake>().Property(p => p.Id).ValueGeneratedNever();

    }
   
    public DbSet<Person_Snowflake> Persons_SnowFlake => Set<Person_Snowflake>();
    public DbSet<Person_GuidV7> Persons_GuidV7 => Set<Person_GuidV7>();
    public DbSet<Person_ULID> Persons_ULID => Set<Person_ULID>();
}
