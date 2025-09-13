using Microsoft.AspNetCore.Mvc;
using StudentCourseApi.Routes;

namespace StudentCourseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private static readonly List<Student> students = new List<Student>
        {
            new Student { Id = 1, FirstName = "Nana", LastName = "Kwadwo", Age = 99 },
            new Student { Id = 2, FirstName = "Ama", LastName = "Mensah", Age = 22 },
            new Student { Id = 3, FirstName = "Kwame", LastName = "Boateng", Age = 20 }
        };

        [HttpGet("student")]
        public ActionResult<Student> GetDefaultStudent()
        {
            return Ok(students[0]); // Just return the first student
        }

        [HttpGet("course")]
        public ActionResult<Course> GetCourse()
        {
            var course = new Course
            {
                CourseName = "Computer Science 316",
                CourseNumber = "CS316",
                CourseClassroomLocation = "Room A101"
            };

            return Ok(course);
        }

 
        [HttpGet("student/{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound($"No student found with ID = {id}");
            }

            return Ok(student);
        }
    }
}
