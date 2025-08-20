using EntityFrameworkMvc.Dtos;
using EntityFrameworkMvc.Model;
using EntityFrameworkMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameworkMvc.Controllers
{
    [ApiController]
    [Route("api/sucursales")]
    public class SubsidiaryController  : ControllerBase
    {
        private readonly ISubsidiaryService _sucursalService;

        public SubsidiaryController (ISubsidiaryService service)
        {
            _sucursalService = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_sucursalService.Get());
        }

        [HttpPost]
        public IActionResult Post([FromBody] SaveSubsidiaryDto dto)
        {
            _sucursalService.Save(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] SaveSubsidiaryDto dto)
        {
            _sucursalService.Update(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _sucursalService.Delete(id);
            return Ok();
        }
    }
}
