using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Complaints
{
    public class EditModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public EditModel(DatabaseHelper db)
        {
            _db = db;
        }

        [BindProperty]
        public Complaint Complaint { get; set; } = new();

        public List<SelectListItem> Students { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> StatusOptions { get; set; } = new()
        {
            new SelectListItem("Pending",     "Pending"),
            new SelectListItem("In Progress", "In Progress"),
            new SelectListItem("Resolved",    "Resolved")
        };

        // Loads dropdowns for students and categories
        private void LoadDropdowns()
        {
            string sqlStudents = "SELECT StudentID, Name FROM Students ORDER BY Name";
            using SqlDataReader sr = _db.ExecuteReader(sqlStudents);
            while (sr.Read())
            {
                Students.Add(new SelectListItem
                {
                    Value = sr["StudentID"].ToString(),
                    Text  = sr["Name"].ToString()
                });
            }

            string sqlCats = "SELECT CategoryID, CategoryName FROM ComplaintCategories ORDER BY CategoryName";
            using SqlDataReader cr = _db.ExecuteReader(sqlCats);
            while (cr.Read())
            {
                Categories.Add(new SelectListItem
                {
                    Value = cr["CategoryID"].ToString(),
                    Text  = cr["CategoryName"].ToString()
                });
            }
        }

        // Loads existing complaint data into form
        public IActionResult OnGet(int id)
        {
            LoadDropdowns();

            string sql = "SELECT * FROM Complaints WHERE ComplaintID = @ID";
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
                    Description   = reader["Description"] as string,
                    Status        = reader["Status"].ToString()!,
                    SubmittedDate = (DateTime)reader["SubmittedDate"],
                    StudentID     = (int)reader["StudentID"],
                    CategoryID    = (int)reader["CategoryID"]
                };
            }
            else
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        // Saves updated complaint
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            string sql = @"
                UPDATE Complaints
                SET Title = @Title, Description = @Description, Status = @Status,
                    SubmittedDate = @SubmittedDate, StudentID = @StudentID, CategoryID = @CategoryID
                WHERE ComplaintID = @ComplaintID";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Title",         Complaint.Title),
                new SqlParameter("@Description",   (object?)Complaint.Description ?? DBNull.Value),
                new SqlParameter("@Status",        Complaint.Status),
                new SqlParameter("@SubmittedDate", Complaint.SubmittedDate),
                new SqlParameter("@StudentID",     Complaint.StudentID),
                new SqlParameter("@CategoryID",    Complaint.CategoryID),
                new SqlParameter("@ComplaintID",   Complaint.ComplaintID)
            };

            _db.ExecuteNonQuery(sql, parameters);
            return RedirectToPage("Index");
        }
    }
}