using FluentAssertions;
using KakuCms.Domain.ValueObjects;
using Xunit;

namespace KakuCms.Domain.Tests.ValueObjects;

public class SliderOptionsTests
{
    [Fact]
    public void Create_ValidOptions_ShouldHaveCorrectProperties()
    {
        var options = new SliderOptions(
            autoPlay: true,
            autoPlayIntervalMs: 3000,
            showArrows: true,
            showIndicators: true
        );

        options.AutoPlay.Should().BeTrue();
        options.AutoPlayIntervalMs.Should().Be(3000);
        options.ShowArrows.Should().BeTrue();
        options.ShowIndicators.Should().BeTrue();
    }

    [Fact]
    public void Create_InvalidInterval_ShouldThrowException()
    {
        var act = () => new SliderOptions(
            autoPlay: true,
            autoPlayIntervalMs: 0,
            showArrows: true,
            showIndicators: true
        );

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void WithAutoPlay_ShouldReturnNewInstanceWithUpdatedValue()
    {
        var original = new SliderOptions(true, 3000, true, true);

        var updated = original.WithAutoPlay(false);

        updated.AutoPlay.Should().BeFalse();
        updated.AutoPlayIntervalMs.Should().Be(original.AutoPlayIntervalMs);
        updated.Should().NotBeSameAs(original);
    }

    [Fact]
    public void WithInterval_ShouldReturnNewInstanceWithUpdatedValue()
    {
        var original = new SliderOptions(true, 3000, true, true);

        var updated = original.WithInterval(5000);

        updated.AutoPlayIntervalMs.Should().Be(5000);
        updated.AutoPlay.Should().Be(original.AutoPlay);
        updated.Should().NotBeSameAs(original);
    }

    [Fact]
    public void Equals_SameValues_ShouldReturnTrue()
    {
        var options1 = new SliderOptions(true, 3000, true, true);
        var options2 = new SliderOptions(true, 3000, true, true);

        options1.Equals(options2).Should().BeTrue();
        (options1 == options2).Should().BeFalse();
    }

    [Fact]
    public void Equals_DifferentValues_ShouldReturnFalse()
    {
        var options1 = new SliderOptions(true, 3000, true, true);
        var options2 = new SliderOptions(false, 3000, true, true);

        options1.Equals(options2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_SameValues_ShouldReturnSameHash()
    {
        var options1 = new SliderOptions(true, 3000, true, true);
        var options2 = new SliderOptions(true, 3000, true, true);

        options1.GetHashCode().Should().Be(options2.GetHashCode());
    }
}

