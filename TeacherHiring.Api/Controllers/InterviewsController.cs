using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewsController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public InterviewsController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Interview>>> GetInterviews(
            [FromQuery] ulong? applicationId,
            [FromQuery] ulong? organizerId,
            [FromQuery] string? status)
        {
            var query = _context.Interviews
                .Include(i => i.Application)
                .Include(i => i.Organizer)
                .AsQueryable();

            if (applicationId.HasValue)
                query = query.Where(i => i.ApplicationId == applicationId.Value);
            if (organizerId.HasValue)
                query = query.Where(i => i.OrganizerId == organizerId.Value);
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(i => i.Status == status);

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Interview>> GetInterview(ulong id)
        {
            var interview = await _context.Interviews
                .Include(i => i.Application)
                .Include(i => i.Organizer)
                .FirstOrDefaultAsync(i => i.InterviewId == id);

            if (interview == null) return NotFound();
            return interview;
        }

        [HttpPost]
        public async Task<ActionResult<Interview>> PostInterview(Interview interview)
        {
            _context.Interviews.Add(interview);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInterview), new { id = interview.InterviewId }, interview);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutInterview(ulong id, Interview interview)
        {
            if (id != interview.InterviewId) return BadRequest();
            _context.Entry(interview).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInterview(ulong id)
        {
            var interview = await _context.Interviews.FindAsync(id);
            if (interview == null) return NotFound();
            _context.Interviews.Remove(interview);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
