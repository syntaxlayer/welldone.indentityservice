using AutoMapper;

namespace IdentityService.Web.Mapper
{
    public static class AutoMapperConfiguration
    {
        public static IServiceCollection ConfigureMapper(this IServiceCollection serviceCollection)
        {
            IMapper mapper = new Mapper(configuration: Configuration());
            return serviceCollection;
        }

        private static MapperConfiguration Configuration()
        {
            var conf = new MapperConfiguration(cf =>
            {
                cf.AddProfile<MappingProfile>();
            });
            return conf;
        }
    }
}