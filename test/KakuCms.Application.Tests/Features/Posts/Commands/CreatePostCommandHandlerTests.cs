using FluentAssertions;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Features.Posts.Commands.CreatePost;
using KakuCms.Domain.Entities.Content;
using Moq;
using Xunit;

namespace KakuCms.Application.Tests.Features.Posts.Commands;

public class CreatePostCommandHandlerTests
{
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly Mock<IGenericRepository<Category>> _categoryRepositoryMock;
    private readonly Mock<IGenericRepository<Tag>> _tagRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreatePostCommandHandler _handler;

    public CreatePostCommandHandlerTests()
    {
        _postRepositoryMock = new Mock<IPostRepository>();
        _categoryRepositoryMock = new Mock<IGenericRepository<Category>>();
        _tagRepositoryMock = new Mock<IGenericRepository<Tag>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new CreatePostCommandHandler(
            _postRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _tagRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccessWithPostId()
    {
        var command = new CreatePostCommand(
            Title: "Test Post",
            Slug: "test-post",
            Content: "Test content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        _postRepositoryMock
            .Setup(x => x.SlugExistsAsync(command.Slug, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _postRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Post>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Data.Should().NotBeEmpty();
        _postRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Post>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateSlug_ReturnsFailure()
    {
        var command = new CreatePostCommand(
            Title: "Test Post",
            Slug: "test-post",
            Content: "Test content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: null,
            TagIds: null
        );

        _postRepositoryMock
            .Setup(x => x.SlugExistsAsync(command.Slug, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain("Bu slug ile zaten bir yazı mevcut.");
        _postRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Post>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithCategories_AddsCategoriesToPost()
    {
        var categoryId = Guid.NewGuid();
        var command = new CreatePostCommand(
            Title: "Test Post",
            Slug: "test-post",
            Content: "Test content",
            Summary: null,
            AuthorId: Guid.NewGuid(),
            CategoryIds: new List<Guid> { categoryId },
            TagIds: null
        );

        _postRepositoryMock
            .Setup(x => x.SlugExistsAsync(command.Slug, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var category = Category.Create("Test Category", "test-category", null);
        _categoryRepositoryMock
            .Setup(x => x.ListAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Category> { category });

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        _categoryRepositoryMock.Verify(x => x.ListAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

