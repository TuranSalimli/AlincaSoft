using AlincaSoftApi.DTOs.BlogDTOs;
using AutoMapper;

namespace AlincaSoftApi.Mappings;

/// <summary>Entity → DTO. Some of these are translated to SQL by ProjectTo.</summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<About, AboutGetDTO>();
        CreateMap<Category, CategoryGetDTO>();
        CreateMap<ContactInfo, ContactInfoGetDTO>();
        CreateMap<ContactUs, MessageGetDTO>();
        // Use mapper.ToUserDto(), which also fills the permissions.
        CreateMap<User, UserGetDTO>()
            .ForMember(dest => dest.Permissions, opt => opt.Ignore())
            .ForMember(dest => dest.HasCustomPermissions, opt => opt.Ignore());

        CreateMap<ProjectImage, ProjectImageGetDTO>();
        CreateMap<Project, ProjectGetDTO>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProjectImages.OrderBy(i => i.CreatedAt)));

        CreateMap<Service, ServiceGetDTO>();
        CreateMap<Product, ProductGetDTO>();
        CreateMap<Stat, StatGetDTO>();
        CreateMap<Partner, PartnerGetDTO>();
        CreateMap<ContentBlock, ContentBlockGetDTO>();
        CreateMap<TechGroup, TechGroupGetDTO>();

        CreateMap<Blog, BlogGetDTO>();
    }
}

/// <summary>DTO → entity.</summary>
public class InputMappingProfile : Profile
{
    public InputMappingProfile()
    {
        // Every incoming string is stored trimmed.
        ValueTransformers.Add<string>(value => value == null ? null! : value.Trim());

        // Owned values are copied into the existing instance, which keeps EF change tracking intact.
        CreateMap<LocalizedText, LocalizedText>();
        CreateMap<LocalizedList, LocalizedList>();

        // About mappings (the image is handled by the service)
        CreateMap<AboutPostDTO, About>(MemberList.None)
            .ForMember(dest => dest.ImageAlt, opt => opt.Ignore());
        CreateMap<AboutPutDTO, About>(MemberList.None)
            .ForMember(dest => dest.ImageAlt, opt => opt.Ignore());

        // Category mappings
        CreateMap<CategoryPostDTO, Category>(MemberList.Source);
        CreateMap<CategoryPutDTO, Category>(MemberList.Source);

        // ContactInfo mappings
        CreateMap<ContactInfoPutDTO, ContactInfo>(MemberList.None)
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => NullIfBlank(src.Address)))
            .ForMember(dest => dest.Instagram, opt => opt.MapFrom(src => NullIfBlank(src.Instagram)))
            .ForMember(dest => dest.Facebook, opt => opt.MapFrom(src => NullIfBlank(src.Facebook)))
            .ForMember(dest => dest.LinkedIn, opt => opt.MapFrom(src => NullIfBlank(src.LinkedIn)))
            .ForMember(dest => dest.YouTube, opt => opt.MapFrom(src => NullIfBlank(src.YouTube)))
            .ForMember(dest => dest.GitHub, opt => opt.MapFrom(src => NullIfBlank(src.GitHub)));

        // Site content mappings
        CreateMap<ServicePostDTO, Service>(MemberList.Source);
        CreateMap<ServicePutDTO, Service>(MemberList.Source);

        CreateMap<ProductPostDTO, Product>(MemberList.Source);
        CreateMap<ProductPutDTO, Product>(MemberList.Source);

        CreateMap<StatPostDTO, Stat>(MemberList.Source);
        CreateMap<StatPutDTO, Stat>(MemberList.Source);

        CreateMap<ContentBlockPostDTO, ContentBlock>(MemberList.None)
            .ForMember(dest => dest.Icon, opt => opt.MapFrom(src => NullIfBlank(src.Icon)));
        CreateMap<ContentBlockPutDTO, ContentBlock>(MemberList.None)
            .ForMember(dest => dest.Icon, opt => opt.MapFrom(src => NullIfBlank(src.Icon)));

        CreateMap<TechGroupPostDTO, TechGroup>(MemberList.Source);
        CreateMap<TechGroupPutDTO, TechGroup>(MemberList.Source);


        // Blog mappings
        CreateMap<BlogPostDTO, Blog>(MemberList.None)
            .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
            .ForMember(dest => dest.ImageAlt, opt => opt.Ignore());

        CreateMap<BlogPutDTO, Blog>(MemberList.None)
            .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
            .ForMember(dest => dest.ImageAlt, opt => opt.Ignore());
    }

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
