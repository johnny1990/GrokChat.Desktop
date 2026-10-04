using System;
using System.Collections.Generic;
using System.Text;

namespace GrokChat.Infrastructure.Grok
{
    public sealed class GrokChatResponse
    {
        public IReadOnlyList<GrokChoice> Choices { get; init; } = [];
    }

    public sealed class GrokChoice
    {
        public GrokResponseMessage Message { get; init; } = new();
    }

    public sealed class GrokResponseMessage
    {
        public string Role { get; init; } = string.Empty;

        public string Content { get; init; } = string.Empty;
    }
}
