using CedulaChecker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CedulaChecker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Upload> Uploads { get; set; } = null!;
    public DbSet<ExtractedData> ExtractedData { get; set; } = null!;
    public DbSet<ExternalResponse> ExternalResponses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Upload>(entity =>
        {
            entity.ToTable("uploads");
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<ExtractedData>(entity =>
        {
            entity.ToTable("extracted_data");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DataJson).HasColumnType("nvarchar(max)");
        });

        modelBuilder.Entity<ExternalResponse>(entity =>
        {
            entity.ToTable("external_responses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RequestJson).HasColumnType("nvarchar(max)");
            entity.Property(e => e.ResponseJson).HasColumnType("nvarchar(max)");
        });
    }
}
