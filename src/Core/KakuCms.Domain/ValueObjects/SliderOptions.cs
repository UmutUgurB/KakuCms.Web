namespace KakuCms.Domain.ValueObjects
{


    public sealed class SliderOptions : IEquatable<SliderOptions>
    {
        private SliderOptions() { }

        public SliderOptions(
            bool autoPlay,
            int autoPlayIntervalMs,
            bool showArrows,
            bool showIndicators)
        {
            if (autoPlayIntervalMs <= 0)
                throw new ArgumentOutOfRangeException(nameof(autoPlayIntervalMs));

            AutoPlay = autoPlay;
            AutoPlayIntervalMs = autoPlayIntervalMs;
            ShowArrows = showArrows;
            ShowIndicators = showIndicators;
        }

        public bool AutoPlay { get; }
        public int AutoPlayIntervalMs { get; }
        public bool ShowArrows { get; }
        public bool ShowIndicators { get; }

        public SliderOptions WithAutoPlay(bool autoPlay)
            => new SliderOptions(autoPlay, AutoPlayIntervalMs, ShowArrows, ShowIndicators);

        public SliderOptions WithInterval(int ms)
            => new SliderOptions(AutoPlay, ms, ShowArrows, ShowIndicators);

        public bool Equals(SliderOptions? other)
            => other is not null &&
               AutoPlay == other.AutoPlay &&
               AutoPlayIntervalMs == other.AutoPlayIntervalMs &&
               ShowArrows == other.ShowArrows &&
               ShowIndicators == other.ShowIndicators;

        public override bool Equals(object? obj) => obj is SliderOptions other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(AutoPlay, AutoPlayIntervalMs, ShowArrows, ShowIndicators);
    }

}
