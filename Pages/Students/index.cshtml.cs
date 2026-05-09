using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using StudentCRM.Data;
using StudentCRM.Models;

namespace StudentCRM.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseHelper _db;

        public IndexModel(DatabaseHelper db)
        {
            _db = db;
        }

        public List<Student> Students { get; set; } = new();

        public void OnGet()
        {
            string sql = @"
                SELECT s.StudentID, s.Name, s.Email, s.Phone, d.DeptName
                FROM Students s
                INNER JOIN Departments d ON s.DeptID = d.DeptID
                ORDER BY s.StudentID";

            using SqlDataReader reader = _db.ExecuteReader(sql);

            while (reader.Read())
            {
                Students.Add(new Student
                {
                    StudentID = (int)reader["StudentID"],
                    Name      = reader["Name"].ToString()!,
                    Email     = reader["Email"].ToString()!,
                    Phone     = reader["Phone"] as string,
                    DeptName  = reader["DeptName"].ToString()!
                });
            }
        }
    }
}