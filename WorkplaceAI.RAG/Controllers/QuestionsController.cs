using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WorkplaceAI.RAG.Data;
using WorkplaceAI.RAG.Dtos;
using WorkplaceAI.RAG.DTOs;
using WorkplaceAI.RAG.Services;

namespace WorkplaceAI.RAG.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly RagDbContext _dbContext;
    private readonly GeminiEmbeddingService _embeddingService;
    private readonly GeminiAnswerService _answerService;

    public QuestionsController(
        RagDbContext dbContext,
        GeminiEmbeddingService embeddingService,
        GeminiAnswerService answerService)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
        _answerService = answerService;
    }

    [HttpPost("ask")]
    public async Task<ActionResult<AskQuestionResponse>> Ask(
        AskQuestionRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Question is required.");
        }

        var topK = Math.Clamp(request.TopK, 1, 10);

        // 1. Convert the user's question into an embedding.
        var questionEmbedding = await _embeddingService.EmbedAsync(
            request.Question,
            "RETRIEVAL_QUERY",
            cancellationToken);

        // 2. Load saved chunks that already have embeddings.
        var chunks = await _dbContext.DocumentChunks
            .Include(c => c.Document)
            .Where(c => c.EmbeddingJson != null)
            .ToListAsync(cancellationToken);

        if (chunks.Count == 0)
        {
            return NotFound(
                "No embedded document chunks are available. " +
                "Create a document first.");
        }

        // 3. Calculate similarity between the question and each chunk.
        var rankedChunks = chunks
            .Select(chunk =>
            {
                var embedding =
                    JsonSerializer.Deserialize<float[]>(
                        chunk.EmbeddingJson!);

                if (embedding == null ||
                    embedding.Length != questionEmbedding.Length)
                {
                    throw new InvalidOperationException(
                        $"Invalid embedding for chunk {chunk.Id}. " +
                        "Check that document and query embeddings " +
                        "use the same model and dimensions.");
                }

                return new
                {
                    Chunk = chunk,
                    Similarity = CosineSimilarity.Calculate(
                        questionEmbedding,
                        embedding)
                };
            })
            .OrderByDescending(item => item.Similarity)
            .Take(topK)
            .ToList();

        // 4. Prepare the retrieved text for Gemini.
        var context = string.Join(
            "\n\n",
            rankedChunks.Select(item =>
                $"""
                Document: {item.Chunk.Document.Title}
                Chunk index: {item.Chunk.ChunkIndex}
                Text: {item.Chunk.ChunkText}
                """));

        // 5. Ask Gemini to answer using the retrieved text.
        var answer = await _answerService.GenerateAnswerAsync(
            request.Question,
            context,
            cancellationToken);

        // 6. Return the answer and its retrieved sources.
        var result = new AskQuestionResponse
        {
            Answer = answer,

            Sources = rankedChunks.Select(item =>
                new RetrievedSourceResponse
                {
                    DocumentId = item.Chunk.DocumentId,
                    DocumentTitle = item.Chunk.Document.Title,
                    ChunkIndex = item.Chunk.ChunkIndex,
                    Similarity = Math.Round(item.Similarity, 4),
                    Content = item.Chunk.ChunkText
                }).ToList()
        };

        return Ok(result);
    }
}