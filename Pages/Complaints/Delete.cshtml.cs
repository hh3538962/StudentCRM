using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Complaints
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public DeleteModel(DatabaseHelper db)
        {
            _db = db;
        }

        public Complaint Complaint { get; set; } = new();

        // Loads complaint info for confirmation page
        public IActionResult OnGet(int id)
        {
            string sql = @"
                SELECT c.ComplaintID, c.Title, c.Status, c.SubmittedDate,
                       s.Name AS StudentName, cat.CategoryName
                FROM Complaints c
                INNER JOIN Students s ON c.StudentID = s.StudentID
                INNER JOIN ComplaintCategories cat ON c.CategoryID = cat.CategoryID
                WHERE c.ComplaintID = @ID";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", id)
            };

            using SqlDataReader reader = _db.ExecuteReader(sql, parameters);

            if (reader.Read())
            {
                Complaint = new Complaint
                {
                    ComplaintID   = (int)reader["ComplaintID"],
                    Title         = reader["Title"].ToString()!,
                    Status        = reader["Status"].ToString()!,
                    SubmittedDate = (DateTime)reader["SubmittedDate"],
                    StudentName   = reader["StudentName"].ToString()!,
                    CategoryName  = reader["CategoryName"].ToString()!
                };
            }
            else
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        // Deletes the complaint
        public IActionResult OnPost(int id)
        {
            string sql = "DELETE FROM Complaints WHERE ComplaintID = @ID";
            _db.ExecuteNonQuery(sql, new List<SqlParameter>
            {
                new SqlParameter("@ID", id)
            });

            return RedirectToPage("Index");
        }
    }
}