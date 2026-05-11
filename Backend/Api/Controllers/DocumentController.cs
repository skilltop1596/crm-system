using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DocumentController(IDocumentService service, IConfiguration config) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentResponseDTO>>> GetAll()
        {
            var documents = await service.GetAllAsync();
            return Ok(documents);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentResponseDTO>> GetById(int id)
        {
            var document = await service.GetByIdAsync(id);
            if (document == null)
                return NotFound();
            return Ok(document);
        }

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<DocumentResponseDTO>>> GetByProjectId(int projectId)
        {
            var documents = await service.GetByProjectIdAsync(projectId);
            return Ok(documents);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<DocumentResponseDTO>>> Search([FromQuery] string keyword)
        {
            var documents = await service.SearchAsync(keyword);
            return Ok(documents);
        }

        [HttpGet("{id}/versions")]
        public async Task<ActionResult<IEnumerable<DocumentVersionDTO>>> GetVersions(int id)
        {
            var versions = await service.GetVersionsAsync(id);
            return Ok(versions);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("请选择要上传的文件");

            var uploadPath = config["FileUpload:DocumentPath"] ?? "./Uploads/Documents";
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { filePath = filePath, fileName = file.FileName, fileSize = file.Length, fileType = file.ContentType });
        }

        [HttpPost]
        public async Task<ActionResult<long>> Create([FromBody] DocumentCreateDTO dto)
        {
            var uploader = User.Identity?.Name ?? "System";
            var id = await service.CreateAsync(dto, uploader);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DocumentUpdateDTO dto)
        {
            await service.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteAsync(id);
            return NoContent();
        }
    }
}