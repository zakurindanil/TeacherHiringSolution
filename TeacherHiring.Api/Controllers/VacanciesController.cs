using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeacherHiring.Api.Data;
using TeacherHiring.Api.Models;

namespace TeacherHiring.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VacanciesController : ControllerBase
    {
        private readonly TeacherHiringContext _context;

        public VacanciesController(TeacherHiringContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vacancy>>> GetVacancies([FromQuery] string? status, [FromQuery] string? subjectArea)
        {
            var query = _context.Vacancies.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(v => v.Status == status);
            if (!string.IsNullOrWhiteSpace(subjectArea))
                query = query.Where(v => v.SubjectArea.Contains(subjectArea));
            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Vacancy>> GetVacancy(ulong id)
        {
            var vacancy = await _context.Vacancies.FindAsync(id);
            if (vacancy == null) return NotFound();
            return vacancy;
        }

        [HttpPost]
        public async Task<ActionResult<Vacancy>> PostVacancy(Vacancy vacancy)
        {
            _context.Vacancies.Add(vacancy);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVacancy), new { id = vacancy.VacancyId }, vacancy);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVacancy(ulong id, Vacancy vacancy)
        {
            if (id != vacancy.VacancyId) return BadRequest();
            vacancy.UpdatedAt = DateTime.UtcNow;
            _context.Entry(vacancy).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVacancy(ulong id)
        {
            var vacancy = await _context.Vacancies.FindAsync(id);
            if (vacancy == null) return NotFound();
            _context.Vacancies.Remove(vacancy);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
