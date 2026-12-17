namespace WorkplaceAI.RAG.Dtos
{
    public class AskQuestionResponse
    {
        public string Answer { get; set; } = string.Empty;

        public List<RetrievedSourceResponse> Sources { get; set; } = new();
    }
}
