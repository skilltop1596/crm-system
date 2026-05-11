using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ModuleController : ControllerBase
    {
        private readonly IModuleService _moduleService;

        public ModuleController(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ModuleResponseDTO>>> GetAll()
        {
            var modules = await _moduleService.GetAllAsync();
            return Ok(modules);
        }

        [HttpGet("tree")]
        public async Task<ActionResult<List<ModuleResponseDTO>>> GetTree()
        {
            var tree = await _moduleService.GetTreeAsync();
            return Ok(tree);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ModuleResponseDTO>> GetById(int id)
        {
            var module = await _moduleService.GetByIdAsync(id);
            if (module == null)
                return NotFound();
            return Ok(module);
        }

        [HttpPost]
        public async Task<ActionResult<long>> Create([FromBody] ModuleCreateDTO dto)
        {
            var creater = User.Identity?.Name ?? "System";
            var id = await _moduleService.CreateAsync(dto, creater);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ModuleUpdateDTO dto)
        {
            var modifier = User.Identity?.Name ?? "System";
            await _moduleService.UpdateAsync(dto, modifier);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _moduleService.DeleteAsync(id);
            return NoContent();
        }
    }
}