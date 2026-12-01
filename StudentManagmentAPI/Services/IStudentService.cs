using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Data;

namespace StudentManagementAPI.Services
{
    public interface IStudentService
    {
        List<StudentDto> GetAllStudents();

        StudentDto? GetStudentById(int id);

        StudentDto CreateStudent(CreateStudentDto studentDto);

        bool UpdateStudent(int id, UpdateStudentDto studentDto);

        bool DeleteStudent(int id);
    }
}
