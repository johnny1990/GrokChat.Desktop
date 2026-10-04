namespace GrokChat.Infrastructure.Configuration
{
    public sealed class GrokOptions
    {
        public const string SectionName = "Grok";

        public string ApiKey { get; set; } = string.Empty;

        public string BaseUrl { get; set; } = "https://api.x.ai/v1/";

        public string Model { get; set; } = "grok-3-mini";
    }
}
