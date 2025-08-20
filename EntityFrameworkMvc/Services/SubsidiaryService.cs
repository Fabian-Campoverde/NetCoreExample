using AutoMapper;
using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;

namespace EntityFrameworkMvc.Services
{
    public class SubsidiaryService : ISubsidiaryService
    {
        private readonly ModelDBContext _dbContext;

        private readonly IMapper _mapper;

        public SubsidiaryService(ModelDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public void Delete(int id)
        {
            var currentSucursal = _dbContext.Subsidiaries.Find(id);

            if (currentSucursal != null)
            {
                _dbContext.Remove(currentSucursal);
                _dbContext.SaveChanges();
            }
        }

        public IList<SubsidiaryDto> Get()
        {
            var list= _dbContext.Subsidiaries.ToList();

            return _mapper.Map<IList<SubsidiaryDto>>(list);
        }

        public void Save(SaveSubsidiaryDto dto)
        {
            var sucursal = _mapper.Map<Subsidiary>(dto);
            _dbContext.Subsidiaries.Add(sucursal);
            _dbContext.SaveChanges();
        }

        public void Update(int id, SaveSubsidiaryDto dto)
        {
            var currentSucursal = _dbContext.Subsidiaries.Find(id);

            if (currentSucursal != null && currentSucursal.Id == dto.Id)
            {
                _mapper.Map(dto, currentSucursal);
                _dbContext.SaveChanges();
            }
        }
    }

    public interface ISubsidiaryService
    {
        IList<SubsidiaryDto> Get();

        void Save(SaveSubsidiaryDto dto);

        void Update(int id, SaveSubsidiaryDto dto);

        void Delete(int id);
    }
}

