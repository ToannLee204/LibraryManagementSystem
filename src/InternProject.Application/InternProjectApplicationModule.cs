using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace InternProject;

[DependsOn(
    typeof(InternProjectCoreModule),
    typeof(AbpAutoMapperModule))]
public class InternProjectApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Modules.AbpAutoMapper().Configurators.Add(config =>
        {
            //config.CreateMap<CreateUpdateBookDto, Book>().ForMember(x => x.Id, opt => opt.Ignore());
            //config.CreateMap<Book, BookDto>()
            //.ForMember(dto => dto.AuthorName, opt => opt.MapFrom(src => src.Author != null ? src.Author.Name : ""))
            //.ForMember(dto => dto.PublisherName, opt => opt.MapFrom(src => src.Publisher != null ? src.Publisher.Name : ""));
        });
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(InternProjectApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
