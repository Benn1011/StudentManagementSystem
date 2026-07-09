using System.Collections.Generic;
using StudentManagementSystem.Common;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    internal class CourseService
    {
        private readonly CourseRepository _courseRepository;
        private readonly FacultyRepository _facultyRepository;
        private readonly MajorRepository _majorRepository;

        public CourseService()
        {
            _courseRepository = new CourseRepository();
            _facultyRepository = new FacultyRepository();
            _majorRepository = new MajorRepository();
        }

        #region Course Operations

        /// <summary>
        /// Gets all courses.
        /// </summary>
        public List<Course> GetAllCourses()
        {
            return _courseRepository.GetAllCourses();
        }

        /// <summary>
        /// Creates a new course with validation.
        /// Returns OperationResult.
        /// </summary>
        public OperationResult CreateCourse(Course course)
        {
            // Validate Course ID
            if (Validation.IsNullOrEmpty(course.CourseID))
                return new OperationResult(false, "Mã môn học không được để trống.");

            if (!Validation.IsValidLength(course.CourseID, 11))
                return new OperationResult(false, "Mã môn học không được vượt quá 11 ký tự.");

            // Validate Course Name
            if (Validation.IsNullOrEmpty(course.CourseName))
                return new OperationResult(false, "Tên môn học không được để trống.");

            if (!Validation.IsValidLength(course.CourseName, 100))
                return new OperationResult(false, "Tên môn học không được vượt quá 100 ký tự.");

            // Validate Credits
            if (!Validation.IsPositiveInt(course.Credits))
                return new OperationResult(false, "Số tín chỉ phải lớn hơn 0.");

            // Validate Major
            if (Validation.IsNullOrEmpty(course.MajorID))
                return new OperationResult(false, "Vui lòng chọn chuyên ngành.");

            // Check duplicate course ID
            if (_courseRepository.CourseExists(course.CourseID))
                return new OperationResult(false, string.Format("Mã môn học '{0}' đã tồn tại trong hệ thống.", course.CourseID));

            // Insert course
            bool result = _courseRepository.InsertCourse(course);
            if (result)
                return new OperationResult(true, "Tạo môn học thành công!");
            else
                return new OperationResult(false, "Có lỗi xảy ra khi tạo môn học. Vui lòng thử lại.");
        }

        /// <summary>
        /// Deletes a course with validation.
        /// Returns OperationResult.
        /// </summary>
        public OperationResult DeleteCourse(string courseId)
        {
            if (Validation.IsNullOrEmpty(courseId))
                return new OperationResult(false, "Vui lòng chọn môn học cần xóa.");

            // Check if course exists
            if (!_courseRepository.CourseExists(courseId))
                return new OperationResult(false, string.Format("Môn học '{0}' không tồn tại.", courseId));

            // Check if course is being used in CourseSection
            if (_courseRepository.IsCourseInUse(courseId))
                return new OperationResult(false, string.Format("Không thể xóa môn học '{0}' vì đang được sử dụng trong lớp học phần.", courseId));

            bool result = _courseRepository.DeleteCourse(courseId);
            if (result)
                return new OperationResult(true, "Xóa môn học thành công!");
            else
                return new OperationResult(false, "Có lỗi xảy ra khi xóa môn học. Vui lòng thử lại.");
        }

        /// <summary>
        /// Searches courses by keyword.
        /// </summary>
        public List<Course> SearchCourses(string keyword)
        {
            if (Validation.IsNullOrEmpty(keyword))
                return GetAllCourses();

            return _courseRepository.SearchCourses(keyword);
        }

        #endregion

        #region Curriculum Operations (Courses by Major)

        /// <summary>
        /// Gets all courses in a major's curriculum.
        /// </summary>
        public List<Course> GetCurriculumByMajor(string majorId)
        {
            if (Validation.IsNullOrEmpty(majorId))
                return new List<Course>();

            return _courseRepository.GetCoursesByMajor(majorId);
        }

        #endregion

        #region Lookup Data

        /// <summary>
        /// Gets all faculties for ComboBox binding.
        /// </summary>
        public List<Faculty> GetAllFaculties()
        {
            return _facultyRepository.GetAllFaculties();
        }

        /// <summary>
        /// Gets majors filtered by faculty.
        /// </summary>
        public List<Major> GetMajorsByFaculty(string facultyId)
        {
            if (Validation.IsNullOrEmpty(facultyId))
                return _majorRepository.GetAllMajors();

            return _majorRepository.GetMajorsByFaculty(facultyId);
        }

        /// <summary>
        /// Gets all majors.
        /// </summary>
        public List<Major> GetAllMajors()
        {
            return _majorRepository.GetAllMajors();
        }

        #endregion
    }
}
