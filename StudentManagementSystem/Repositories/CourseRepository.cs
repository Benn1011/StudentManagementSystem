using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    internal class CourseRepository
    {
        /// <summary>
        /// Gets all courses with joined Major and Faculty names.
        /// </summary>
        public List<Course> GetAllCourses()
        {
            string query = @"SELECT c.courseID, c.majorID, c.courseName, c.credits, c.description,
                                    m.majorName, f.facultyName
                             FROM Course c
                             INNER JOIN Major m ON c.majorID = m.majorID
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             ORDER BY c.courseID";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            List<Course> courses = new List<Course>();

            foreach (DataRow row in dt.Rows)
            {
                courses.Add(MapRowToCourse(row));
            }
            return courses;
        }

        /// <summary>
        /// Gets a single course by its code.
        /// </summary>
        public Course GetCourseByCode(string courseId)
        {
            string query = @"SELECT c.courseID, c.majorID, c.courseName, c.credits, c.description,
                                    m.majorName, f.facultyName
                             FROM Course c
                             INNER JOIN Major m ON c.majorID = m.majorID
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             WHERE c.courseID = @CourseID";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@CourseID", courseId));

            if (dt.Rows.Count > 0)
                return MapRowToCourse(dt.Rows[0]);

            return null;
        }

        /// <summary>
        /// Checks if a course code already exists.
        /// </summary>
        public bool CourseExists(string courseId)
        {
            string query = "SELECT COUNT(*) FROM Course WHERE courseID = @CourseID";
            object result = DatabaseHelper.ExecuteScalar(query, new SqlParameter("@CourseID", courseId));
            return (int)result > 0;
        }

        /// <summary>
        /// Inserts a new course into the database.
        /// </summary>
        public bool InsertCourse(Course course)
        {
            string query = @"INSERT INTO Course (courseID, majorID, courseName, credits, description)
                             VALUES (@CourseID, @MajorID, @CourseName, @Credits, @Description)";

            int rows = DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@CourseID", course.CourseID),
                new SqlParameter("@MajorID", course.MajorID),
                new SqlParameter("@CourseName", course.CourseName),
                new SqlParameter("@Credits", course.Credits),
                new SqlParameter("@Description", (object)course.Description ?? System.DBNull.Value));

            return rows > 0;
        }

        /// <summary>
        /// Deletes a course by its code.
        /// </summary>
        public bool DeleteCourse(string courseId)
        {
            string query = "DELETE FROM Course WHERE courseID = @CourseID";
            int rows = DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@CourseID", courseId));
            return rows > 0;
        }

        /// <summary>
        /// Gets courses filtered by major ID (curriculum for a major).
        /// </summary>
        public List<Course> GetCoursesByMajor(string majorId)
        {
            string query = @"SELECT c.courseID, c.majorID, c.courseName, c.credits, c.description,
                                    m.majorName, f.facultyName
                             FROM Course c
                             INNER JOIN Major m ON c.majorID = m.majorID
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             WHERE c.majorID = @MajorID
                             ORDER BY c.courseID";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@MajorID", majorId));
            List<Course> courses = new List<Course>();

            foreach (DataRow row in dt.Rows)
            {
                courses.Add(MapRowToCourse(row));
            }
            return courses;
        }

        /// <summary>
        /// Checks if a course is referenced in CourseSection (cannot delete if so).
        /// </summary>
        public bool IsCourseInUse(string courseId)
        {
            string query = "SELECT COUNT(*) FROM CourseSection WHERE courseID = @CourseID";
            object result = DatabaseHelper.ExecuteScalar(query, new SqlParameter("@CourseID", courseId));
            return (int)result > 0;
        }

        /// <summary>
        /// Searches courses by courseID or courseName.
        /// </summary>
        public List<Course> SearchCourses(string keyword)
        {
            string query = @"SELECT c.courseID, c.majorID, c.courseName, c.credits, c.description,
                                    m.majorName, f.facultyName
                             FROM Course c
                             INNER JOIN Major m ON c.majorID = m.majorID
                             INNER JOIN Faculty f ON m.facultyID = f.facultyID
                             WHERE c.courseID LIKE @Keyword OR c.courseName LIKE @Keyword
                             ORDER BY c.courseID";

            string searchPattern = "%" + keyword + "%";
            DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@Keyword", searchPattern));
            List<Course> courses = new List<Course>();

            foreach (DataRow row in dt.Rows)
            {
                courses.Add(MapRowToCourse(row));
            }
            return courses;
        }

        /// <summary>
        /// Maps a DataRow to a Course object.
        /// </summary>
        private Course MapRowToCourse(DataRow row)
        {
            return new Course
            {
                CourseID = row["courseID"].ToString().Trim(),
                MajorID = row["majorID"].ToString().Trim(),
                CourseName = row["courseName"].ToString().Trim(),
                Credits = (int)row["credits"],
                Description = row["description"] == System.DBNull.Value ? "" : row["description"].ToString().Trim(),
                MajorName = row["majorName"].ToString().Trim(),
                FacultyName = row["facultyName"].ToString().Trim()
            };
        }
    }
}
