using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Data;

namespace StudentManagementAPI.Services
{


    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<StudentDto> GetAllStudents()
        {
            return _context.Students.Select(student => new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Age = student.Age
            }).ToList();
        }

        public StudentDto? GetStudentById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return null;
            }

            return new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Age = student.Age
            };
        }

        public StudentDto CreateStudent(CreateStudentDto studentDto)
        {
            var student = new Student(
                0,
                studentDto.FirstName,
                studentDto.LastName,
                studentDto.Email,
                studentDto.Age
            );

            _context.Students.Add(student);
            _context.SaveChanges();

            return new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Age = student.Age
            };
        }

        public bool UpdateStudent(int id, UpdateStudentDto studentDto)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return false;
            }

            student.FirstName = studentDto.FirstName;
            student.LastName = studentDto.LastName;
            student.Email = studentDto.Email;
            student.Age = studentDto.Age;

            _context.SaveChanges();

            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            _context.SaveChanges();

            return true;
        }
    } 
}