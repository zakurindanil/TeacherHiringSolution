using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public TestsController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Test>>> GetTests([FromQuery] ulong? vacancyId)
        {
            var query = _context.Tests
                .Include(t => t.Vacancy)
                .Include(t => t.Creator)
                .AsQueryable();

            if (vacancyId.HasValue)
                query = query.Where(t => t.VacancyId == vacancyId.Value);

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Test>> GetTest(ulong id)
        {
            var test = await _context.Tests
                .Include(t => t.Vacancy)
                .Include(t => t.Creator)
                .FirstOrDefaultAsync(t => t.TestId == id);

            if (test == null) return NotFound();
            return test;
        }

        [HttpPost]
        public async Task<ActionResult<Test>> PostTest(Test test)
        {
            _context.Tests.Add(test);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTest), new { id = test.TestId }, test);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTest(ulong id, Test test)
        {
            if (id != test.TestId) return BadRequest();
            _context.Entry(test).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTest(ulong id)
        {
            var test = await _context.Tests.FindAsync(id);
            if (test == null) return NotFound();
            _context.Tests.Remove(test);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
