
namespace WorkplaceAI.RAG.Models;

public class DocumentChunk
{
    public int Id { get; set; }

    public int DocumentId { get; set; }

    public int ChunkIndex { get; set; }

    public string ChunkText { get; set; } = string.Empty;

    public string? EmbeddingJson { get; set; }

    public CompanyDocument Document { get; set; } = null!;
}
