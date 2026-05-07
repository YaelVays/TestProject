using Microsoft.AspNetCore.Mvc;
using TestProject.Entities;
using TestProject.Services;
using TestProject.DTOs;

namespace TestProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly ICandidateService _service;

        public CandidatesController(ICandidateService service)
        {
            _service = service;
        }

        // --- ניהול מועמדים (CRUD) ---

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobCandidate>>> GetAll()
        {
            var candidates = await _service.GetAllCandidatesAsync();
            return Ok(candidates);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobCandidate>> GetById(int id)
        {
            var candidate = await _service.GetCandidateByIdAsync(id);
            if (candidate == null) return NotFound();
            return Ok(candidate);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JobCandidate candidate)
        {
            await _service.AddCandidateAsync(candidate);
            return CreatedAtAction(nameof(GetById), new { id = candidate.Id }, candidate);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] JobCandidate candidate)
        {
            if (id != candidate.Id) return BadRequest("ID mismatch");
            await _service.UpdateCandidateAsync(candidate);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCandidateAsync(id);
            return NoContent();
        }

        // --- חיפושים וסינונים ---

        [HttpGet("search/email")]
        public async Task<ActionResult<JobCandidate>> GetByEmail([FromQuery] string email)
        {
            var candidate = await _service.GetCandidateByEmailAsync(email);
            if (candidate == null) return NotFound();
            return Ok(candidate);
        }

        [HttpGet("filter/stack")]
        public async Task<ActionResult<IEnumerable<JobCandidate>>> GetByStack([FromQuery] TechStack stack)
        {
            var results = await _service.GetCandidatesByStackAsync(stack);
            return Ok(results);
        }

        // --- ניהול משימות בית ---

        [HttpGet("assignments")]
        public async Task<ActionResult<IEnumerable<HomeAssignment>>> GetAllAssignments()
        {
            var assignments = await _service.GetAllAssignmentsAsync();
            return Ok(assignments);
        }

        // שליחת משימה (מנהל)
        [HttpPost("{id}/send-assignment")]
        public async Task<IActionResult> SendAssignment(int id, [FromBody] HomeAssignment details)
        {
            try
            {
                await _service.SendAssignmentAsync(id, details.Title, details.Description, details.DueDate, details.Difficulty);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // הגשת משימה (מסך ציבורי למועמד)
        [HttpPost("{id}/submit-assignment")]
        public async Task<IActionResult> SubmitAssignment(int id, [FromBody] SubmissionDto submission)
        {
            try
            {
                await _service.SubmitAssignmentAsync(id, submission.ProjectUrl, submission.Notes);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // בדיקה ומתן ציון (בודק)
        [HttpPost("{id}/review")]
        public async Task<IActionResult> ReviewAssignment(int id, [FromBody] HomeAssignment reviewData)
        {
            try
            {
                await _service.ReviewAssignmentAsync(id, reviewData);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("recommended")]
        public async Task<ActionResult<IEnumerable<JobCandidate>>> GetRecommended()
        {
            var recommended = await _service.GetRecommendedCandidatesAsync();
            return Ok(recommended);
        }
        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            var stats = await _service.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
   
}