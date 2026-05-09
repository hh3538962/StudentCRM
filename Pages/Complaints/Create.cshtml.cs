using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Complaints
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public CreateModel(DatabaseHelper db)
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

        // Loads students and categories for dropdowns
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

        // Runs when page loads
        public void OnGet()
        {
            LoadDropdowns();
            Complaint.SubmittedDate = DateTime.Today;
        }

        // Runs when form is submitted
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            string sql = @"
                INSERT INTO Complaints (Title, Description, Status, SubmittedDate, StudentID, CategoryID)
                VALUES (@Title, @Description, @Status, @SubmittedDate, @StudentID, @CategoryID)";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Title",         Complaint.Title),
                new SqlParameter("@Description",   (object?)Complaint.Description ?? DBNull.Value),
                new SqlParameter("@Status",        Complaint.Status),
                new SqlParameter("@SubmittedDate", Complaint.SubmittedDate),
                new SqlParameter("@StudentID",     Complaint.StudentID),
                new SqlParameter("@CategoryID",    Complaint.CategoryID)
            };

            _db.ExecuteNonQuery(sql, parameters);
            return RedirectToPage("Index");
        }
    }
}