using AutoMapper;
using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;

namespace EntityFrameworkMvc.Mappers
{
    internal class SubsidiaryMapper : Profile
    {
        public SubsidiaryMapper()
        {
            CreateMap<Subsidiary,SubsidiaryDto>().ReverseMap();
            CreateMap<SaveSubsidiaryDto, Subsidiary>().ReverseMap();
        }
    }
}
