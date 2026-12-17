
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WorkplaceAI.RAG.Data;
using WorkplaceAI.RAG.Models;

namespace WorkplaceAI.RAG.Services;

public class DocumentChunkService
{
    private readonly RagDbContext _dbContext;
    private readonly DocumentChunker _chunker;

    private readonly GeminiEmbeddingService _embeddingService;

    public DocumentChunkService(
        RagDbContext dbContext,
        DocumentChunker chunker,
        GeminiEmbeddingService embeddingService)
    {
        _dbContext = dbContext;
        _chunker = chunker;
        _embeddingService = embeddingService;
    }

    public async Task<int> CreateChunksAsync()
    {
        var documents = await _dbContext.Documents.ToListAsync();
        var chunksCreated = 0;

        foreach (var document in documents)
        {
            var exists = await _dbContext.DocumentChunks
                .AnyAsync(c => c.DocumentId == document.Id);

            if (exists)
            {
                continue;
            }

            var texts = _chunker.Split(document.Content);

            for (var index = 0; index < texts.Count; index++)
            {
                var text = texts[index];
                var embedding = await _embeddingService.EmbedAsync(
                    text,
                    "RETRIEVAL_DOCUMENT");

                var chunk = new DocumentChunk
                {
                    DocumentId = document.Id,
                    ChunkIndex = index,
                    ChunkText = text,
                    EmbeddingJson = System.Text.Json.JsonSerializer.Serialize(embedding),
                };

                _dbContext.DocumentChunks.Add(chunk);
                chunksCreated++;
            }
        }

        await _dbContext.SaveChangesAsync();

        return chunksCreated;
    }
}
