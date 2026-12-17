
namespace WorkplaceAI.RAG.Models;

public class CompanyDocument
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public ICollection<DocumentChunk> Chunks { get; set; }
        = new List<DocumentChunk>();
}
