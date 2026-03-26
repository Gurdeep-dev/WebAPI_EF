using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_EF.Models;

namespace WebAPI_EF.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoterController : Controller
    {
        private readonly AppDBContext _appDBContext;
        public VoterController(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        // CREATE
        [HttpPost("SaveStudents")]
        public ActionResult<Students> CreateStudent([FromBody] Students students)
        {
            _appDBContext.Students.Add(students);
            _appDBContext.SaveChanges();
            return CreatedAtAction(nameof(GetStudentById), new { id = students.Id }, students);
        }

        // READ ALL
        [HttpPost("GetAllStudents")]
        public ActionResult<IEnumerable<Students>> GetAllStudents(int pageNumber, int PageSize)
        {
            var RecordsToSkip = (pageNumber - 1) * PageSize;
            var students = _appDBContext.Students.OrderBy(x => x.Rollno).Skip(RecordsToSkip).Take(PageSize).ToList();
            return Ok(students);
        }

        // READ BY ID
        [HttpGet("GetStudent/{id}")]
        public ActionResult<Students> GetStudentById(int id)
        {
            var student = _appDBContext.Students.Find(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        // UPDATE
        [HttpPut("UpdateStudent/{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Students updatedStudent)
        {
            if (id != updatedStudent.Id)
                return BadRequest();

            var student = _appDBContext.Students.Find(id);
            if (student == null)
                return NotFound();

            student.Name = updatedStudent.Name;
            student.Class = updatedStudent.Class;
            student.Rollno = updatedStudent.Rollno;

            _appDBContext.SaveChanges();
            return NoContent();
        }

        // DELETE
        [HttpDelete("DeleteStudent/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _appDBContext.Students.Find(id);
            if (student == null)
                return NotFound();

            _appDBContext.Students.Remove(student);
            _appDBContext.SaveChanges();
            return NoContent();
        }

        [HttpPost("SearchbyName")]
        public IActionResult SearchbyName(string? Name , int Rollno)
        {
            if (!string.IsNullOrWhiteSpace(Name) || !string.IsNullOrEmpty(Convert.ToString(Rollno)))
            {
                var student = _appDBContext.Students.Where(x => x.Name == Name || x.Rollno==Rollno).ToList();
                return Ok(student);
            }
            return NoContent();
           
        }
    }
}
