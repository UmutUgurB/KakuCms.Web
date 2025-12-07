using FluentAssertions;
using KakuCms.Application.Features.Posts.Commands.CreatePost;
using Xunit;

namespace KakuCms.Application.Tests.Features.Posts.Commands;

public class CreatePostCommandValidatorTests
{
    private readonly CreatePostCommandValidator _validator;

    public CreatePostCommandValidatorTests()
    {
        _validator = new CreatePostCommandValidator();
    }

    [Fact]
    public void Validate_ValidCommand_ShouldNotHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: "Valid Title",
            Slug: "valid-slug",
            Content: "Valid content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyTitle_ShouldHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: "",
            Slug: "valid-slug",
            Content: "Valid content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Title");
    }

    [Fact]
    public void Validate_TitleTooLong_ShouldHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: new string('a', 201),
            Slug: "valid-slug",
            Content: "Valid content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Title");
    }

    [Fact]
    public void Validate_EmptySlug_ShouldHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: "Valid Title",
            Slug: "",
            Content: "Valid content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Slug");
    }

    [Fact]
    public void Validate_EmptyContent_ShouldHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: "Valid Title",
            Slug: "valid-slug",
            Content: "",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Content");
    }

    [Fact]
    public void Validate_EmptyAuthorId_ShouldHaveValidationError()
    {
        var command = new CreatePostCommand(
            Title: "Valid Title",
            Slug: "valid-slug",
            Content: "Valid content",
            Summary: null,
            AuthorId: Guid.Empty,
            CategoryIds: null,
            TagIds: null
        );

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "AuthorId");
    }
}

