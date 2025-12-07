namespace KakuCms.Application.Features.MenuItems.Dtos
{
    public sealed class MenuItemDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Url { get; init; } = null!;
        public int Order { get; init; }
        public bool IsActive { get; init; }
        public Guid? ParentId { get; init; }
        public List<MenuItemDto> Children { get; init; } = new();
    }
}






