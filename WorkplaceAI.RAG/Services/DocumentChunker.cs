
namespace WorkplaceAI.RAG.Services;

public class DocumentChunker
{
    private const int ChunkSize = 120;
    private const int Overlap = 30;

    public List<string> Split(string content)
    {
        var text = string.Join(
            " ",
            content.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        var chunks = new List<string>();
        var start = 0;

        while (start < text.Length)
        {
            var end = Math.Min(start + ChunkSize, text.Length);

            // Prefer splitting at a word boundary.
            if (end < text.Length)
            {
                var boundary = text.LastIndexOf(
                    ' ',
                    end - 1,
                    end - start);

                if (boundary > start)
                {
                    end = boundary;
                }
            }

            var chunk = text[start..end].Trim();

            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk);
            }

            if (end == text.Length)
            {
                break;
            }

            // Start the next chunk with some overlapping text.
            start = Math.Max(start + 1, end - Overlap);

            while (start < text.Length && text[start] == ' ')
            {
                start++;
            }
        }

        return chunks;
    }
}
