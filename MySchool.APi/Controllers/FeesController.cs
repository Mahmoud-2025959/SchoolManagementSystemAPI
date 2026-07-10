using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeesController : ControllerBase
    {
        private readonly IFeeSercives _sercives;
        private readonly ILogger<FeesController> _logger;

        public FeesController(IFeeSercives sercives,ILogger<FeesController> logger)
        {
            _sercives = sercives;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewFee([FromBody] CreateNewFeeDTO dTO)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            try
            {
                var Result = await _sercives.CreateFee(dTO);
                if (Result == null)
                {
                    _logger.LogError("New  User creation failed");
                    return BadRequest("Failed to create User");
                }
                return CreatedAtAction(nameof(GetFeeById), new { id = Result.Id }, Result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while adding User: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeById(Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var Result = await _sercives.GetFeebyId(id);
                if (Result == null)
                {
                    _logger.LogInformation($"No Users With id {id} Found");
                    return NotFound($"No Users With id {id} Found");
                }
                return Ok(Result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while GetAll department: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllFees()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var Result = await _sercives.GetAllFees();
                if (Result == null || !Result.Any())
                {
                    _logger.LogInformation("No Users Found");
                    return NotFound("No Users found.");
                }
                return Ok(Result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while GetAll department: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFee(Guid id, [FromBody] UpdateFeeDTO dTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var ExcittingFee = await _sercives.GetFeebyId(id);
                if (ExcittingFee == null)
                {
                    _logger.LogInformation($"No Users With id {id} Found");
                    return NotFound($"No Users With id {id} Found");
                }
                var updateFeeDto = new UpdateFeeDTO
                {
                    
                    CreatedById = dTO.CreatedById,
                    Description = dTO.Description,
                    PaidAmount = dTO.PaidAmount,
                    PaidDate = dTO.PaidDate,
                    StudentId = dTO.StudentId,                 
                };
                var UpdatedFee= await _sercives.UpdateFee(id,updateFeeDto);
                return Ok(UpdatedFee);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while Updatting User: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFee(Guid id)
        {
            try
            {
                var DeleteFee = await _sercives.GetFeebyId(id);
                if (DeleteFee == null)
                {
                    _logger.LogInformation($"No Users With id {id} Found");
                    return NotFound($"No Users With id {id} Found");
                }
                await _sercives.DeleteFee(id);
                return Ok(DeleteFee);
            } 
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting user with id {id}: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
    }
}
