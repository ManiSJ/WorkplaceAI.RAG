namespace WorkplaceAI.RAG.Dtos
{
    public class RetrievedSourceResponse
    {
        public int DocumentId { get; set; }

        public string DocumentTitle { get; set; } = string.Empty;

        public int ChunkIndex { get; set; }

        public double Similarity { get; set; }

        public string Content { get; set; } = string.Empty;
    }
}
