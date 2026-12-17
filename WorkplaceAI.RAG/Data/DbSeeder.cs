
using Microsoft.EntityFrameworkCore;

namespace WorkplaceAI.RAG.Data;

public static class DbSeeder
{
    public static async Task SeedDocumentsAsync(
        RagDbContext dbContext)
    {
        var sampleDocuments = SampleDocuments.GetDocuments();

        foreach (var document in sampleDocuments)
        {
            var exists = await dbContext.Documents
                .AnyAsync(d => d.Title == document.Title);

            if (!exists)
            {
                dbContext.Documents.Add(document);
            }
        }

        await dbContext.SaveChangesAsync();
    }
}
