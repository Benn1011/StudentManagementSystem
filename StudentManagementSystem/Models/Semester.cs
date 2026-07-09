using System;

namespace StudentManagementSystem.Models
{
    public class Semester
    {
        public string SemesterID { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? RegistrationOpenDate { get; set; }
        public DateTime? RegistrationCloseDate { get; set; }

        public Semester() { }

        public override string ToString()
        {
            return Name;
        }
    }
}
