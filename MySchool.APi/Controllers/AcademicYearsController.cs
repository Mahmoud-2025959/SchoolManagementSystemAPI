using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AcademicYearsController : BaseController
    {
        private readonly IAcademicYearService _service;

        public AcademicYearsController(IAcademicYearService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("current")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCurrent()
        {
            var result = await _service.GetCurrentAsync();
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAcademicYearDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAcademicYearDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost("semester")]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterDto dto)
        {
            var result = await _service.CreateSemesterAsync(dto);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("semester/{id}")]
        public async Task<IActionResult> UpdateSemester(Guid id, [FromBody] UpdateSemesterDto dto)
        {
            var result = await _service.UpdateSemesterAsync(id, dto);
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
