using AutoMapper;
using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkMvc.Services
{
    public class StoreService : IStoreService
    {
        private readonly ModelDBContext _dbContext;

        private readonly IMapper _mapper;

        public StoreService(ModelDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public void Delete(int id)
        {
            var currentStore = _dbContext.Stores.Find(id);

            if (currentStore != null)
            {
                _dbContext.Remove(currentStore);
                _dbContext.SaveChanges();
            }
        }

        public IList<StoreDto> Get()
        {
            var list = _dbContext.Stores
                                .Include(p => p.Sucursal)
                                .Include(p=> p.Libro)
                                .Include(p=> p.Libro.Editorial)
                                .ToList();

            return _mapper.Map<IList<StoreDto>>(list);
        }

        public void Save(SaveStoreDto dto)
        {
            var store = _mapper.Map<Store>(dto);
            _dbContext.Stores.Add(store);
            _dbContext.SaveChanges();
        }

        public void Update(int id, SaveStoreDto dto)
        {
            var currentStore = _dbContext.Stores.Find(id);

            if (currentStore != null && currentStore.Id == dto.Id)
            {
                _mapper.Map(dto, currentStore);
                _dbContext.SaveChanges();
            }
        }
    }

        public interface IStoreService
        {
            IList<StoreDto> Get();

            void Save(SaveStoreDto dto);

            void Update(int id, SaveStoreDto dto);

            void Delete(int id);
        }
    }


