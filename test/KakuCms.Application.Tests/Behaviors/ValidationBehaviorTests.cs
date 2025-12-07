using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KakuCms.Application.Behaviors;
using MediatR;
using Moq;
using Xunit;

namespace KakuCms.Application.Tests.Behaviors;

public class ValidationBehaviorTests
{
    private readonly Mock<IValidator<TestRequest>> _validatorMock;
    private readonly ValidationBehavior<TestRequest, TestResponse> _behavior;
    private readonly Mock<RequestHandlerDelegate<TestResponse>> _nextMock;

    public ValidationBehaviorTests()
    {
        _validatorMock = new Mock<IValidator<TestRequest>>();
        _behavior = new ValidationBehavior<TestRequest, TestResponse>(new[] { _validatorMock.Object });
        _nextMock = new Mock<RequestHandlerDelegate<TestResponse>>();
    }

    [Fact]
    public async Task Handle_NoValidationErrors_CallsNext()
    {
        var request = new TestRequest();
        var expectedResponse = new TestResponse();

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<ValidationContext<TestRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _nextMock
            .Setup(x => x())
            .ReturnsAsync(expectedResponse);

        var result = await _behavior.Handle(request, _nextMock.Object, CancellationToken.None);

        result.Should().Be(expectedResponse);
        _nextMock.Verify(x => x(), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidationErrors_ThrowsValidationException()
    {
        var request = new TestRequest();
        var validationFailure = new ValidationFailure("PropertyName", "Error message");

        _validatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<ValidationContext<TestRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { validationFailure }));

        var act = async () => await _behavior.Handle(request, _nextMock.Object, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        _nextMock.Verify(x => x(), Times.Never);
    }

    [Fact]
    public async Task Handle_NoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(Array.Empty<IValidator<TestRequest>>());
        var request = new TestRequest();
        var expectedResponse = new TestResponse();

        _nextMock
            .Setup(x => x())
            .ReturnsAsync(expectedResponse);

        var result = await behavior.Handle(request, _nextMock.Object, CancellationToken.None);

        result.Should().Be(expectedResponse);
        _nextMock.Verify(x => x(), Times.Once);
    }

    private class TestRequest : IRequest<TestResponse> { }
    private class TestResponse { }
}

