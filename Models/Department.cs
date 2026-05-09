namespace StudentCRM.Models
{
    public class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}