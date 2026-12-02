namespace StudentManagementAPI.DTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public String FirstName { get; set; } = string.Empty;
        public String LastName { get; set; } = string.Empty;
        public String Email { get; set; } = string.Empty;
        public int Age { get; set; }

    }
}
