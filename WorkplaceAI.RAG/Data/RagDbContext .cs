
using Microsoft.EntityFrameworkCore;
using WorkplaceAI.RAG.Models;

namespace WorkplaceAI.RAG.Data;

public class RagDbContext : DbContext
{
    public RagDbContext(DbContextOptions<RagDbContext> options)
        : base(options)
    {
    }

    public DbSet<CompanyDocument> Documents => Set<CompanyDocument>();

    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CompanyDocument>(entity =>
        {
            entity.ToTable("Documents");

            entity.HasKey(d => d.Id);

            entity.Property(d => d.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(d => d.Content)
                .IsRequired();

            entity.HasMany(d => d.Chunks)
                .WithOne(c => c.Document)
                .HasForeignKey(c => c.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.ToTable("DocumentChunks");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.ChunkText)
                .IsRequired();

            entity.Property(c => c.EmbeddingJson)
                .IsRequired(false);
        });
    }
}
