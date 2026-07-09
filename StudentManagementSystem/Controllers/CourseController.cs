using System.Collections.Generic;
using StudentManagementSystem.Common;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    internal class CourseController
    {
        private readonly CourseService _courseService;

        public CourseController()
        {
            _courseService = new CourseService();
        }

        #region Course Actions

        /// <summary>
        /// Gets all courses for display in DataGridView.
        /// </summary>
        public List<Course> GetAllCourses()
        {
            return _courseService.GetAllCourses();
        }

        /// <summary>
        /// Creates a new course. Returns OperationResult.
        /// </summary>
        public OperationResult CreateCourse(string courseId, string majorId,
            string courseName, int credits, string description)
        {
            Course course = new Course
            {
                CourseID = courseId.Trim(),
                MajorID = majorId,
                CourseName = courseName.Trim(),
                Credits = credits,
                Description = description != null ? description.Trim() : null
            };

            return _courseService.CreateCourse(course);
        }

        /// <summary>
        /// Deletes a course. Returns OperationResult.
        /// </summary>
        public OperationResult DeleteCourse(string courseId)
        {
            return _courseService.DeleteCourse(courseId);
        }

        /// <summary>
        /// Searches courses by keyword.
        /// </summary>
        public List<Course> SearchCourses(string keyword)
        {
            return _courseService.SearchCourses(keyword);
        }

        #endregion

        #region Curriculum Actions

        /// <summary>
        /// Gets the curriculum (courses) for a specific major.
        /// </summary>
        public List<Course> GetCurriculumByMajor(string majorId)
        {
            return _courseService.GetCurriculumByMajor(majorId);
        }

        #endregion

        #region Lookup Data

        /// <summary>
        /// Gets all faculties for ComboBox.
        /// </summary>
        public List<Faculty> GetAllFaculties()
        {
            return _courseService.GetAllFaculties();
        }

        /// <summary>
        /// Gets majors by faculty for cascading ComboBox.
        /// </summary>
        public List<Major> GetMajorsByFaculty(string facultyId)
        {
            return _courseService.GetMajorsByFaculty(facultyId);
        }

        /// <summary>
        /// Gets all majors.
        /// </summary>
        public List<Major> GetAllMajors()
        {
            return _courseService.GetAllMajors();
        }

        #endregion
    }
}
