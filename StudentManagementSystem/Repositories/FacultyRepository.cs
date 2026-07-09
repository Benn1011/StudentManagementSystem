using System.Collections.Generic;
using System.Data;
using StudentManagementSystem.Database;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    internal class FacultyRepository
    {
        /// <summary>
        /// Gets all faculties for ComboBox binding.
        /// </summary>
        public List<Faculty> GetAllFaculties()
        {
            string query = "SELECT facultyID, facultyName, phone FROM Faculty ORDER BY facultyName";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            List<Faculty> faculties = new List<Faculty>();

            foreach (DataRow row in dt.Rows)
            {
                faculties.Add(new Faculty
                {
                    FacultyID = row["facultyID"].ToString().Trim(),
                    FacultyName = row["facultyName"].ToString().Trim(),
                    Phone = row["phone"] == System.DBNull.Value ? "" : row["phone"].ToString().Trim()
                });
            }
            return faculties;
        }
    }
}
