using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Complaints
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public IndexModel(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Complaint> Complaints { get; set; } = new();

        // Runs when page loads - fetches all complaints
        public void OnGet()
        {
            string sql = @"
                SELECT 
                    c.ComplaintID, c.Title, c.Status, c.SubmittedDate,
                    s.Name AS StudentName,
                    cat.CategoryName
                FROM Complaints c
                INNER JOIN Students s ON c.StudentID = s.StudentID
                INNER JOIN ComplaintCategories cat ON c.CategoryID = cat.CategoryID
                ORDER BY c.SubmittedDate DESC";

            using SqlDataReader reader = _db.ExecuteReader(sql);

            while (reader.Read())
            {
                Complaints.Add(new Complaint
                {
                    ComplaintID   = (int)reader["ComplaintID"],
                    Title         = reader["Title"].ToString()!,
                    Status        = reader["Status"].ToString()!,
                    SubmittedDate = (DateTime)reader["SubmittedDate"],
                    StudentName   = reader["StudentName"].ToString()!,
                    CategoryName  = reader["CategoryName"].ToString()!
                });
            }
        }
    }
}