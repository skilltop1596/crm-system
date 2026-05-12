using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FollowRecordController : ControllerBase
    {
        private readonly IFollowRecordService _followRecordService;

        public FollowRecordController(IFollowRecordService followRecordService)
        {
            _followRecordService = followRecordService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _followRecordService.GetByIdAsync(id);
            if (record == null)
                return NotFound();
            return Ok(record);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await _followRecordService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomerId(int customerId)
        {
            var records = await _followRecordService.GetByCustomerIdAsync(customerId);
            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FollowRecordCreateDTO dto)
        {
            var id = await _followRecordService.CreateAsync(dto, "admin");
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] FollowRecordUpdateDTO dto)
        {
            await _followRecordService.UpdateAsync(dto, "admin");
            return NoContent();
        }
    }
}