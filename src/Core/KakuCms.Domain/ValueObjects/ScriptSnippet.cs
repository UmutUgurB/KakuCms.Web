using KakuCms.Domain.Enums;

namespace KakuCms.Domain.ValueObjects
{

    public sealed class ScriptSnippet : IEquatable<ScriptSnippet>
    {
        private ScriptSnippet() { }

        public ScriptSnippet(string key, string content, ScriptLocation location, bool isEnabled)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key cannot be empty.", nameof(key));

            Key = key;
            Content = content ?? string.Empty;
            Location = location;
            IsEnabled = isEnabled;
        }

        public string Key { get; }
        public string Content { get; }
        public ScriptLocation Location { get; }
        public bool IsEnabled { get; }

        public ScriptSnippet Enable() => new ScriptSnippet(Key, Content, Location, true);
        public ScriptSnippet Disable() => new ScriptSnippet(Key, Content, Location, false);

        public bool Equals(ScriptSnippet? other)
            => other is not null &&
               Key == other.Key &&
               Content == other.Content &&
               Location == other.Location &&
               IsEnabled == other.IsEnabled;

        public override bool Equals(object? obj)
            => obj is ScriptSnippet other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Key, Content, Location, IsEnabled);
    }
}
