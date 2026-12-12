using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAttemptsController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public TestAttemptsController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TestAttempt>>> GetTestAttempts(
            [FromQuery] ulong? testId,
            [FromQuery] ulong? applicationId)
        {
            var query = _context.TestAttempts
                .Include(ta => ta.Test)
                .Include(ta => ta.Application)
                .AsQueryable();

            if (testId.HasValue)
                query = query.Where(ta => ta.TestId == testId.Value);
            if (applicationId.HasValue)
                query = query.Where(ta => ta.ApplicationId == applicationId.Value);

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TestAttempt>> GetTestAttempt(ulong id)
        {
            var attempt = await _context.TestAttempts
                .Include(ta => ta.Test)
                .Include(ta => ta.Application)
                .FirstOrDefaultAsync(ta => ta.AttemptId == id);

            if (attempt == null) return NotFound();
            return attempt;
        }

        [HttpPost]
        public async Task<ActionResult<TestAttempt>> PostTestAttempt(TestAttempt attempt)
        {
            _context.TestAttempts.Add(attempt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTestAttempt), new { id = attempt.AttemptId }, attempt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTestAttempt(ulong id, TestAttempt attempt)
        {
            if (id != attempt.AttemptId) return BadRequest();
            _context.Entry(attempt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTestAttempt(ulong id)
        {
            var attempt = await _context.TestAttempts.FindAsync(id);
            if (attempt == null) return NotFound();
            _context.TestAttempts.Remove(attempt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
