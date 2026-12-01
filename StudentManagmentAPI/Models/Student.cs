namespace StudentManagementAPI.Models;

public class Student
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;    

    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    // Parameterless constructor for Entity Framework Core
    public Student()
    {
    }

    // Constructor for creating students manually
    public Student(int id, string firstName, string lastName, string email, int age)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Age = age;
    }
}