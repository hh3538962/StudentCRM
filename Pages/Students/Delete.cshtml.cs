using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Students
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public DeleteModel(DatabaseHelper db)
        {
            _db = db;
        }

        public Student Student { get; set; } = new();

        // Loads student info for confirmation page
        public IActionResult OnGet(int id)
        {
            string sql = @"
                SELECT s.StudentID, s.Name, s.Email, s.Phone, d.DeptName
                FROM Students s
                INNER JOIN Departments d ON s.DeptID = d.DeptID
                WHERE s.StudentID = @ID";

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
                    DeptName  = reader["DeptName"].ToString()!
                };
            }
            else
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        // Deletes complaints first then the student
        public IActionResult OnPost(int id)
        {
            string deleteComplaints = "DELETE FROM Complaints WHERE StudentID = @ID";
            _db.ExecuteNonQuery(deleteComplaints, new List<SqlParameter>
            {
                new SqlParameter("@ID", id)
            });

            string deleteStudent = "DELETE FROM Students WHERE StudentID = @ID";
            _db.ExecuteNonQuery(deleteStudent, new List<SqlParameter>
            {
                new SqlParameter("@ID", id)
            });

            return RedirectToPage("Index");
        }
    }
}