namespace FChat.Infrastructure.Configuration.Options;

public sealed class GeminiOptions
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-embedding-001";
    public int EmbeddingDimensions { get; set; } = 768;
}
