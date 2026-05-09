using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public CreateModel(DatabaseHelper db)
        {
            _db = db;
        }

        [BindProperty]
        public Student Student { get; set; } = new();

        public List<SelectListItem> Departments { get; set; } = new();

        // Loads departments for dropdown
        private void LoadDepartments()
        {
            string sql = "SELECT DeptID, DeptName FROM Departments ORDER BY DeptName";
            using SqlDataReader reader = _db.ExecuteReader(sql);
            while (reader.Read())
            {
                Departments.Add(new SelectListItem
                {
                    Value = reader["DeptID"].ToString(),
                    Text  = reader["DeptName"].ToString()
                });
            }
        }

        // Runs when page loads
        public void OnGet()
        {
            LoadDepartments();
        }

        // Runs when form is submitted
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDepartments();
                return Page();
            }

            string sql = @"
                INSERT INTO Students (Name, Email, Phone, DeptID)
                VALUES (@Name, @Email, @Phone, @DeptID)";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name",   Student.Name),
                new SqlParameter("@Email",  Student.Email),
                new SqlParameter("@Phone",  (object?)Student.Phone ?? DBNull.Value),
                new SqlParameter("@DeptID", Student.DeptID)
            };

            _db.ExecuteNonQuery(sql, parameters);
            return RedirectToPage("Index");
        }
    }
}