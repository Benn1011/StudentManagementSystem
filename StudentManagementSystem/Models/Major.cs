namespace StudentManagementSystem.Models
{
    public class Major
    {
        public string MajorID { get; set; }
        public string FacultyID { get; set; }
        public string MajorName { get; set; }
        public decimal TuitionFeePerCredit { get; set; }

        // Navigation display property
        public string FacultyName { get; set; }

        public Major() { }

        public Major(string majorId, string facultyId, string majorName, decimal tuitionFeePerCredit)
        {
            MajorID = majorId;
            FacultyID = facultyId;
            MajorName = majorName;
            TuitionFeePerCredit = tuitionFeePerCredit;
        }

        public override string ToString()
        {
            return MajorName;
        }
    }
}
