using FluentAssertions;
using KakuCms.Domain.Entities.Content;
using KakuCms.Domain.Enums;
using Xunit;

namespace KakuCms.Domain.Tests.Entities;

public class PostTests
{
    [Fact]
    public void Create_ValidPost_ShouldHaveCorrectProperties()
    {
        var title = "Test Post";
        var slug = "test-post";
        var content = "Test content";
        var authorId = Guid.NewGuid();

        var post = new Post(title, slug, content, authorId);

        post.Title.Should().Be(title);
        post.Slug.Should().Be(slug);
        post.Content.Should().Be(content);
        post.AuthorId.Should().Be(authorId);
        post.Status.Should().Be(PostStatus.Draft);
        post.PublishedAt.Should().BeNull();
        post.IsDeleted.Should().BeFalse();
        post.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Publish_DraftPost_ShouldChangeStatusToPublished()
    {
        var post = new Post("Title", "slug", "Content", Guid.NewGuid());
        var publishDate = DateTime.UtcNow;

        post.Publish(publishDate);

        post.Status.Should().Be(PostStatus.Published);
        post.PublishedAt.Should().Be(publishDate);
    }

    [Fact]
    public void Update_Post_ShouldUpdateProperties()
    {
        var post = new Post("Old Title", "old-slug", "Old content", Guid.NewGuid());
        var newTitle = "New Title";
        var newSlug = "new-slug";
        var newContent = "New content";
        var newSummary = "New summary";

        post.Update(newTitle, newSlug, newContent, newSummary);

        post.Title.Should().Be(newTitle);
        post.Slug.Should().Be(newSlug);
        post.Content.Should().Be(newContent);
        post.Summary.Should().Be(newSummary);
    }

    [Fact]
    public void SoftDelete_Post_ShouldMarkAsDeleted()
    {
        var post = new Post("Title", "slug", "Content", Guid.NewGuid());
        var userId = "test-user";
        var deleteDate = DateTime.UtcNow;

        post.SoftDelete(userId, deleteDate);

        post.IsDeleted.Should().BeTrue();
        post.DeletedAt.Should().Be(deleteDate);
        post.DeletedBy.Should().Be(userId);
    }

    [Fact]
    public void Restore_DeletedPost_ShouldClearDeletionFlags()
    {
        var post = new Post("Title", "slug", "Content", Guid.NewGuid());
        post.SoftDelete("user", DateTime.UtcNow);

        post.Restore();

        post.IsDeleted.Should().BeFalse();
        post.DeletedAt.Should().BeNull();
        post.DeletedBy.Should().BeNull();
    }
}

