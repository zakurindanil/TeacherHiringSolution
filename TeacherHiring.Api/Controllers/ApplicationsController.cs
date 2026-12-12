using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public ApplicationsController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Application>>> GetApplications(
            [FromQuery] ulong? vacancyId,
            [FromQuery] ulong? candidateId,
            [FromQuery] string? status)
        {
            var query = _context.Applications
                .Include(a => a.Vacancy)
                .Include(a => a.Candidate)
                .Include(a => a.Resume)
                .AsQueryable();

            if (vacancyId.HasValue)
                query = query.Where(a => a.VacancyId == vacancyId.Value);
            if (candidateId.HasValue)
                query = query.Where(a => a.CandidateId == candidateId.Value);
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(a => a.Status == status);

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Application>> GetApplication(ulong id)
        {
            var application = await _context.Applications
                .Include(a => a.Vacancy)
                .Include(a => a.Candidate)
                .Include(a => a.Resume)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (application == null) return NotFound();
            return application;
        }

        [HttpPost]
        public async Task<ActionResult<Application>> PostApplication(Application application)
        {
            _context.Applications.Add(application);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetApplication), new { id = application.ApplicationId }, application);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutApplication(ulong id, Application application)
        {
            if (id != application.ApplicationId) return BadRequest();
            _context.Entry(application).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(ulong id, [FromBody] string status)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null) return NotFound();
            application.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(ulong id)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null) return NotFound();
            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
