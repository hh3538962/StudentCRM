namespace StudentCRM.Models
{
    public class Complaint
    {
        public int ComplaintID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime SubmittedDate { get; set; } = DateTime.Today;
        public int StudentID { get; set; }
        public int CategoryID { get; set; }
        public string? StudentName { get; set; }
        public string? CategoryName { get; set; }
    }
}