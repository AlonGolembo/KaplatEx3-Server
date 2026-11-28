using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using KaplatEx3_Server;

namespace KaplatEx3_Server.Data;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var genresConverter = new ValueConverter<List<Genre>, string>(
            v => JsonSerializer.Serialize(v.Select(g => g.ToString()).ToList()),
            v => JsonSerializer.Deserialize<List<string>>(v)!.Select(Enum.Parse<Genre>).ToList());

        var genresComparer = new ValueComparer<List<Genre>>(
            (a, b) => a!.SequenceEqual(b!),
            v => v.Aggregate(0, (hash, g) => HashCode.Combine(hash, g.GetHashCode())),
            v => v.ToList());

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("books");
            entity.HasKey(b => b.id);
            entity.Property(b => b.id).HasColumnName("rawid").ValueGeneratedNever();
            entity.Property(b => b.title).HasColumnName("title");
            entity.Property(b => b.author).HasColumnName("author");
            entity.Property(b => b.year).HasColumnName("year");
            entity.Property(b => b.price).HasColumnName("price");
            entity.Property(b => b.genres)
                .HasColumnName("genres")
                .HasConversion(genresConverter)
                .Metadata.SetValueComparer(genresComparer);
        });
    }
}
