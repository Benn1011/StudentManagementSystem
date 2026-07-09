namespace StudentManagementSystem.Models
{
    public class Course
    {
        public string CourseID { get; set; }
        public string MajorID { get; set; }
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public string Description { get; set; }

        // Navigation display properties (not stored in DB, used for UI)
        public string MajorName { get; set; }
        public string FacultyName { get; set; }

        public Course() { }

        public Course(string courseId, string majorId, string courseName, int credits, string description)
        {
            CourseID = courseId;
            MajorID = majorId;
            CourseName = courseName;
            Credits = credits;
            Description = description;
        }

        public override string ToString()
        {
            return string.Format("{0} - {1}", CourseID, CourseName);
        }
    }
}
