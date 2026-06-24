using Contoso.Clients.Persistence.Contexts;
using Contoso.Clients.Application.Common.Mappings;
using AutoMapper;

namespace  Contoso.Clients.Application.UnitTests.Mocks.Persistence
{
    public static class  AutoMapperMock
    {
        public static IMapper mapper;

        static AutoMapperMock()
        {
            var mapperConfiguration = new MapperConfiguration(c => {
                c.AddProfile<AutoMapperProfile>();
            });

            mapper = mapperConfiguration.CreateMapper();
        }        
    }
}