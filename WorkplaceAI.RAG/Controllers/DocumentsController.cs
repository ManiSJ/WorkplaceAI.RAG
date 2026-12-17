
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkplaceAI.RAG.Data;
using WorkplaceAI.RAG.Services;

namespace WorkplaceAI.RAG.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly RagDbContext _dbContext;
    private readonly DocumentChunkService _chunkService;


    public DocumentsController(RagDbContext dbContext,
        DocumentChunkService chunkService)
    {
        _dbContext = dbContext;
        _chunkService = chunkService;
    }

    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments()
    {
        var documents = await _dbContext.Documents
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync();

        return Ok(documents);
    }

    [HttpGet("chunks")]
    public async Task<IActionResult> GetChunks()
    {
        var chunks = await _dbContext.DocumentChunks
            .AsNoTracking()
            .OrderBy(c => c.DocumentId)
            .ThenBy(c => c.Id)
            .Select(c => new
            {
                c.Id,
                c.DocumentId,
                DocumentTitle = c.Document.Title,
                c.ChunkText,
                HasEmbedding = c.EmbeddingJson != null
            })
            .ToListAsync();

        return Ok(chunks);
    }
}
