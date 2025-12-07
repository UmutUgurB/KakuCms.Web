using AutoMapper;
using CategoryDto = KakuCms.Application.Features.Category.Dtos.CategoryDto;
using KakuCms.Application.Features.Comments.Dtos;
using KakuCms.Application.Features.MediaFiles.Dtos;
using KakuCms.Application.Features.MenuItems.Dtos;
using KakuCms.Application.Features.Pages.Dtos;
using KakuCms.Application.Features.Posts.Dtos;
using KakuCms.Application.Features.Projects.Dtos;
using KakuCms.Application.Features.Settings.Dtos;
using KakuCms.Application.Features.Sliders.Dtos;
using KakuCms.Application.Features.Tags.Dtos;
using KakuCms.Domain.Entities.Content;
using KakuCms.Domain.Entities.Media;
using KakuCms.Domain.Entities.Settings;

namespace KakuCms.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Post, PostDto>();

            CreateMap<Category, CategoryDto>();
            
            CreateMap<Tag, Features.Tags.Dtos.TagDto>();

            CreateMap<Page, PageDto>();

            CreateMap<MediaFile, MediaFileDto>();

            CreateMap<Slider, SliderDto>();
            CreateMap<SliderItem, SliderItemDto>();

            CreateMap<MenuItem, MenuItemDto>();

            CreateMap<Project, ProjectDto>()
                .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.CoverImage != null ? src.CoverImage.Url : null));

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.PostTitle, opt => opt.MapFrom(src => src.Post != null ? src.Post.Title : null))
                .ForMember(dest => dest.PageTitle, opt => opt.MapFrom(src => src.Page != null ? src.Page.Title : null))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            CreateMap<ThemeSettings, ThemeSettingsDto>();
            CreateMap<AdsSettings, AdsSettingsDto>();
            CreateMap<HomeSectionVisibility, HomeSectionVisibilityDto>();
            CreateMap<CommentSettings, CommentSettingsDto>();
            CreateMap<ContactSettings, ContactSettingsDto>();
        }
    }
}


