using StudentManagmentAPI.DTOs;
using StudentManagmentAPI.Models;
using StudentManagmentAPI.Services;

namespace StudentManagementAPI.Services;

public class StudentService : IStudentService
{
    private readonly List<Student> _students = new();

    private int _nextId = 1;

    public List<StudentDto> GetAllStudents()
    {
        return _students.Select(student => new StudentDto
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
        var student = _students.FirstOrDefault(s => s.Id == id);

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
            _nextId++,
            studentDto.FirstName,
            studentDto.LastName,
            studentDto.Email,
            studentDto.Age
        );

        _students.Add(student);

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
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return false;
        }

        student.FirstName = studentDto.FirstName;
        student.LastName = studentDto.LastName;
        student.Email = studentDto.Email;
        student.Age = studentDto.Age;

        return true;
    }

    public bool DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return false;
        }

        _students.Remove(student);

        return true;
    }
}