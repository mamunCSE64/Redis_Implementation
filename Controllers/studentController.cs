using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2.Context;
using Project2.Model;
using Project2.Repo;
using System.Text.Json;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IRedisService redis;
        private const string AllStudentsKey = "students_all";

        public StudentController(ApplicationDbContext context, IRedisService redis)
        {
            this.context = context;
            this.redis = redis;
        }

        // ================= CREATE =================
        [HttpPost("add-student")]
        public async Task<IActionResult> AddStudent([FromBody] StudentDto student)
        {
            if (student == null) return BadRequest("Invalid data");

            var entity = new Students
            {
                Name = student.Name,
                Description = student.Description
            };

            await context.Students.AddAsync(entity);
            await context.SaveChangesAsync();

            // Clear list cache because data has changed
            await redis.RemoveAsync(AllStudentsKey);

            return Ok(entity);
        }

        // ================= READ BY ID (Fixed Logic) =================
        [HttpGet("student/{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            string individualKey = $"student_{id}";

            // 1. Check individual cache (Fastest)
            var cachedIndividual = await redis.GetAsync(individualKey);
            if (!string.IsNullOrEmpty(cachedIndividual))
            {
                return Ok(JsonSerializer.Deserialize<Students>(cachedIndividual));
            }

            // 2. Check "All Students" cache to avoid DB hit
            var cachedAll = await redis.GetAsync(AllStudentsKey);
            if (!string.IsNullOrEmpty(cachedAll))
            {
                var allStudents = JsonSerializer.Deserialize<List<Students>>(cachedAll);
                var studentFromList = allStudents?.FirstOrDefault(s => s.Id == id);

                if (studentFromList != null)
                {
                    // Sync the individual cache for future quick lookups
                    await redis.SetAsync(individualKey, JsonSerializer.Serialize(studentFromList));
                    return Ok(studentFromList);
                }
            }

            // 3. DB Fallback
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound("Student not found");

            // 4. Update cache
            await redis.SetAsync(individualKey, JsonSerializer.Serialize(student));

            return Ok(student);
        }

        // ================= READ ALL =================
        [HttpGet("studentAll")]
        public async Task<IActionResult> GetAllStudents()
        {
            var cached = await redis.GetAsync(AllStudentsKey);

            if (!string.IsNullOrEmpty(cached))
            {
                return Ok(JsonSerializer.Deserialize<List<Students>>(cached));
            }

            var students = await context.Students.ToListAsync();
            await redis.SetAsync(AllStudentsKey, JsonSerializer.Serialize(students));

            return Ok(students);
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound("Student not found");

            context.Students.Remove(student);
            await context.SaveChangesAsync();

            // Clear both caches to keep data consistent
            await redis.RemoveAsync($"student_{id}");
            await redis.RemoveAsync(AllStudentsKey);

            return Ok("Deleted successfully");
        }

        // ================= UPDATE =================
        [HttpPut("update-student/{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentDto dto)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound("Student not found");

            student.Name = dto.Name;
            student.Description = dto.Description;

            await context.SaveChangesAsync();

            // Clear both caches
            await redis.RemoveAsync($"student_{id}");
            await redis.RemoveAsync(AllStudentsKey);

            return Ok(student);
        }
    }
}
