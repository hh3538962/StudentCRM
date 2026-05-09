namespace StudentCRM.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int DeptID { get; set; }
        public string? DeptName { get; set; }
    }
}