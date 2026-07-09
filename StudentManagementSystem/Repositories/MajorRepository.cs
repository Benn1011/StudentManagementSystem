using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    internal class MajorRepository
    {
        /// <summary>
        /// Gets all majors.
        /// </summary>
        public List<Major> GetAllMajors()
        {
            string query = @"SELECT m.majorID, m.facultyID, m.majorName, m.tuitionFeePerCredit, f.facultyName
                             FROM Major m
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             ORDER BY m.majorName";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            List<Major> majors = new List<Major>();

            foreach (DataRow row in dt.Rows)
            {
                majors.Add(MapRowToMajor(row));
            }
            return majors;
        }

        /// <summary>
        /// Gets majors filtered by faculty ID.
        /// </summary>
        public List<Major> GetMajorsByFaculty(string facultyId)
        {
            string query = @"SELECT m.majorID, m.facultyID, m.majorName, m.tuitionFeePerCredit, f.facultyName
                             FROM Major m
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             WHERE m.facultyID = @FacultyID
                             ORDER BY m.majorName";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@FacultyID", facultyId));
            List<Major> majors = new List<Major>();

            foreach (DataRow row in dt.Rows)
            {
                majors.Add(MapRowToMajor(row));
            }
            return majors;
        }

        private Major MapRowToMajor(DataRow row)
        {
            return new Major
            {
                MajorID = row["majorID"].ToString().Trim(),
                FacultyID = row["facultyID"].ToString().Trim(),
                MajorName = row["majorName"].ToString().Trim(),
                TuitionFeePerCredit = (decimal)row["tuitionFeePerCredit"],
                FacultyName = row["facultyName"].ToString().Trim()
            };
        }
    }
}
