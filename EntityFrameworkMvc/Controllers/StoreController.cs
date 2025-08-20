using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;
using EntityFrameworkMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameworkMvc.Controllers
{
    [ApiController]
    [Route("api/stores")]
    public class StoreController : ControllerBase
    {
        private readonly IStoreService _storeService;

        public StoreController(IStoreService service)
        {
            _storeService = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_storeService.Get());
        }

        [HttpPost]
        public IActionResult Post([FromBody] SaveStoreDto dto)
        {
            _storeService.Save(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id,[FromBody] SaveStoreDto dto)
        {
            _storeService.Update(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _storeService.Delete(id);
            return Ok();
        }
    }
}
