using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public EditModel(DatabaseHelper db)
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

        // Loads existing student data into form
        public IActionResult OnGet(int id)
        {
            LoadDepartments();

            string sql = "SELECT * FROM Students WHERE StudentID = @ID";
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", id)
            };

            using SqlDataReader reader = _db.ExecuteReader(sql, parameters);

            if (reader.Read())
            {
                Student = new Student
                {
                    StudentID = (int)reader["StudentID"],
                    Name      = reader["Name"].ToString()!,
                    Email     = reader["Email"].ToString()!,
                    Phone     = reader["Phone"] as string,
                    DeptID    = (int)reader["DeptID"]
                };
            }
            else
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        // Saves updated student data
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDepartments();
                return Page();
            }

            string sql = @"
                UPDATE Students
                SET Name = @Name, Email = @Email, Phone = @Phone, DeptID = @DeptID
                WHERE StudentID = @StudentID";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name",      Student.Name),
                new SqlParameter("@Email",     Student.Email),
                new SqlParameter("@Phone",     (object?)Student.Phone ?? DBNull.Value),
                new SqlParameter("@DeptID",    Student.DeptID),
                new SqlParameter("@StudentID", Student.StudentID)
            };

            _db.ExecuteNonQuery(sql, parameters);
            return RedirectToPage("Index");
        }
    }
}