namespace KakuCms.Domain.ValueObjects
{
    public sealed class Color : IEquatable<Color>
    {
        public string Hex { get; }
        public string Value { get; set; }

        private Color() { }

        private Color(string hex)
        {
            Hex = hex;
        }

        public static Color FromHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                throw new ArgumentException("Color hex cannot be empty.", nameof(hex));

            hex = hex.Trim();

            if (!hex.StartsWith("#"))
                hex = "#" + hex;

            if (hex.Length is not (4 or 7 or 9))
                throw new ArgumentException("Invalid color hex format.", nameof(hex));

            return new Color(hex.ToUpperInvariant());
        }


        public bool Equals(Color? other)
            => other is not null && Hex == other.Hex;

        public override bool Equals(object? obj)
            => obj is Color other && Equals(other);

        public override int GetHashCode()
            => Hex.GetHashCode(StringComparison.OrdinalIgnoreCase);

        public override string ToString() => Hex;

        public static implicit operator string(Color color) => color.Hex;
    }
}
