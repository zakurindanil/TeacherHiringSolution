using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public ResumesController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Resume>>> GetResumes([FromQuery] ulong? candidateId)
        {
            var query = _context.Resumes.Include(r => r.Candidate).AsQueryable();
            if (candidateId.HasValue)
                query = query.Where(r => r.CandidateId == candidateId.Value);
            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Resume>> GetResume(ulong id)
        {
            var resume = await _context.Resumes.Include(r => r.Candidate).FirstOrDefaultAsync(r => r.ResumeId == id);
            if (resume == null) return NotFound();
            return resume;
        }

        [HttpPost]
        public async Task<ActionResult<Resume>> PostResume(Resume resume)
        {
            _context.Resumes.Add(resume);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetResume), new { id = resume.ResumeId }, resume);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutResume(ulong id, Resume resume)
        {
            if (id != resume.ResumeId) return BadRequest();
            _context.Entry(resume).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResume(ulong id)
        {
            var resume = await _context.Resumes.FindAsync(id);
            if (resume == null) return NotFound();
            _context.Resumes.Remove(resume);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
