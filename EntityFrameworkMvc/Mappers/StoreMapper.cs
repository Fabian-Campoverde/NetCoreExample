using AutoMapper;
using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;

namespace EntityFrameworkMvc.Mappers
{
    internal class StoreMapper: Profile
    {
        public StoreMapper()
        {
            CreateMap<Store, StoreDto> (). ReverseMap();
            CreateMap<SaveStoreDto, Store>().ReverseMap();
        }
    }
}
