namespace GrokChat.Infrastructure.Configuration
{
    public sealed class GrokOptions
    {
        public const string SectionName = "Grok";

        public string ApiKey { get; set; } = string.Empty;

        public string BaseUrl { get; set; } = "https://api.grok.com/v1/";

        public string Model { get; set; } = "grok-4.7";
    }
}
