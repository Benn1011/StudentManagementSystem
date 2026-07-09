namespace StudentManagementSystem.Models
{
    public class Faculty
    {
        public string FacultyID { get; set; }
        public string FacultyName { get; set; }
        public string Phone { get; set; }

        public Faculty() { }

        public Faculty(string facultyId, string facultyName, string phone)
        {
            FacultyID = facultyId;
            FacultyName = facultyName;
            Phone = phone;
        }

        public override string ToString()
        {
            return FacultyName;
        }
    }
}
