using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StudentManagementSystem.Common;
using StudentManagementSystem.Controllers;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Views
{
    public partial class FrmCourse : Form
    {
        private readonly CourseController _controller;

        public FrmCourse()
        {
            InitializeComponent();
            _controller = new CourseController();
            this.Load += FrmCourse_Load;
        }

        #region Form Load

        private void FrmCourse_Load(object sender, EventArgs e)
        {
            LoadFacultyComboBoxes();
            LoadCourses();
        }

        #endregion

        #region Data Loading

        private void LoadCourses()
        {
            try
            {
                List<Course> courses = _controller.GetAllCourses();
                BindCoursesGrid(dgvCourses, courses);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi tải danh sách môn học: " + ex.Message);
            }
        }

        private void LoadFacultyComboBoxes()
        {
            try
            {
                List<Faculty> faculties = _controller.GetAllFaculties();

                // Tab 1 - Faculty ComboBox
                cboFaculty.DataSource = new List<Faculty>(faculties);
                cboFaculty.DisplayMember = "FacultyName";
                cboFaculty.ValueMember = "FacultyID";
                cboFaculty.SelectedIndex = -1;

                // Tab 2 - Curriculum Faculty ComboBox
                cboCurrFaculty.DataSource = new List<Faculty>(faculties);
                cboCurrFaculty.DisplayMember = "FacultyName";
                cboCurrFaculty.ValueMember = "FacultyID";
                cboCurrFaculty.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi tải danh sách khoa: " + ex.Message);
            }
        }

        private void LoadMajorsByFaculty(ComboBox cboTarget, string facultyId)
        {
            try
            {
                List<Major> majors = _controller.GetMajorsByFaculty(facultyId);
                cboTarget.DataSource = majors;
                cboTarget.DisplayMember = "MajorName";
                cboTarget.ValueMember = "MajorID";
                cboTarget.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi tải danh sách chuyên ngành: " + ex.Message);
            }
        }

        private void BindCoursesGrid(DataGridView dgv, List<Course> courses)
        {
            dgv.DataSource = null;
            dgv.DataSource = courses;

            if (dgv.Columns.Count > 0)
            {
                // Hide internal fields
                if (dgv.Columns["MajorID"] != null)
                    dgv.Columns["MajorID"].Visible = false;

                // Set display headers
                if (dgv.Columns["CourseID"] != null)
                    dgv.Columns["CourseID"].HeaderText = "Mã môn học";

                if (dgv.Columns["CourseName"] != null)
                    dgv.Columns["CourseName"].HeaderText = "Tên môn học";

                if (dgv.Columns["Credits"] != null)
                    dgv.Columns["Credits"].HeaderText = "Tín chỉ";

                if (dgv.Columns["Description"] != null)
                    dgv.Columns["Description"].HeaderText = "Mô tả";

                if (dgv.Columns["MajorName"] != null)
                    dgv.Columns["MajorName"].HeaderText = "Chuyên ngành";

                if (dgv.Columns["FacultyName"] != null)
                    dgv.Columns["FacultyName"].HeaderText = "Khoa";
            }
        }

        #endregion

        #region Tab 1 — Manage Courses Events

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                string courseId = txtCourseCode.Text.Trim();
                string courseName = txtCourseName.Text.Trim();
                int credits = (int)nudCredits.Value;
                string description = txtDescription.Text.Trim();
                string majorId = cboMajor.SelectedValue != null ? cboMajor.SelectedValue.ToString() : null;

                var result = _controller.CreateCourse(courseId, majorId, courseName, credits, description);

                if (result.Success)
                {
                    MessageHelper.ShowInfo(result.Message);
                    ClearForm();
                    LoadCourses();
                }
                else
                {
                    MessageHelper.ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi tạo môn học: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string courseId = txtCourseCode.Text.Trim();

                if (string.IsNullOrEmpty(courseId))
                {
                    MessageHelper.ShowWarning("Vui lòng chọn môn học cần xóa từ danh sách.");
                    return;
                }

                if (!MessageHelper.Confirm(string.Format("Bạn có chắc chắn muốn xóa môn học '{0}' không?", courseId)))
                    return;

                var result = _controller.DeleteCourse(courseId);

                if (result.Success)
                {
                    MessageHelper.ShowInfo(result.Message);
                    ClearForm();
                    LoadCourses();
                }
                else
                {
                    MessageHelper.ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi xóa môn học: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                List<Course> courses = _controller.SearchCourses(keyword);
                BindCoursesGrid(dgvCourses, courses);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCourses();
        }

        private void cboFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFaculty.SelectedValue != null && cboFaculty.SelectedIndex >= 0)
            {
                string facultyId = cboFaculty.SelectedValue.ToString();
                LoadMajorsByFaculty(cboMajor, facultyId);
            }
            else
            {
                cboMajor.DataSource = null;
            }
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvCourses.Rows.Count)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                txtCourseCode.Text = row.Cells["CourseID"].Value != null ? row.Cells["CourseID"].Value.ToString() : "";
                txtCourseName.Text = row.Cells["CourseName"].Value != null ? row.Cells["CourseName"].Value.ToString() : "";
                nudCredits.Value = Convert.ToInt32(row.Cells["Credits"].Value != null ? row.Cells["Credits"].Value : 1);
                txtDescription.Text = row.Cells["Description"].Value != null ? row.Cells["Description"].Value.ToString() : "";

                // Set Faculty and Major ComboBoxes
                string facultyName = row.Cells["FacultyName"].Value != null ? row.Cells["FacultyName"].Value.ToString() : "";
                string majorId = row.Cells["MajorID"].Value != null ? row.Cells["MajorID"].Value.ToString() : "";

                // Find and select the faculty
                for (int i = 0; i < cboFaculty.Items.Count; i++)
                {
                    Faculty f = cboFaculty.Items[i] as Faculty;
                    if (f != null && f.FacultyName == facultyName)
                    {
                        cboFaculty.SelectedIndex = i;
                        break;
                    }
                }

                // After faculty loads majors, select the correct major
                this.BeginInvoke(new Action(() =>
                {
                    for (int i = 0; i < cboMajor.Items.Count; i++)
                    {
                        Major m = cboMajor.Items[i] as Major;
                        if (m != null && m.MajorID.Trim() == majorId.Trim())
                        {
                            cboMajor.SelectedIndex = i;
                            break;
                        }
                    }
                }));

                // Disable CourseCode editing when selecting existing course
                txtCourseCode.ReadOnly = true;
            }
        }

        #endregion

        #region Tab 2 — Curriculum Events

        private void cboCurrFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCurrFaculty.SelectedValue != null && cboCurrFaculty.SelectedIndex >= 0)
            {
                string facultyId = cboCurrFaculty.SelectedValue.ToString();
                LoadMajorsByFaculty(cboCurrMajor, facultyId);
            }
            else
            {
                cboCurrMajor.DataSource = null;
                dgvCurriculum.DataSource = null;
            }
        }

        private void cboCurrMajor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCurrMajor.SelectedValue != null && cboCurrMajor.SelectedIndex >= 0)
            {
                try
                {
                    string majorId = cboCurrMajor.SelectedValue.ToString();
                    List<Course> curriculum = _controller.GetCurriculumByMajor(majorId);
                    BindCoursesGrid(dgvCurriculum, curriculum);
                }
                catch (Exception ex)
                {
                    MessageHelper.ShowError("Lỗi khi tải khung chương trình: " + ex.Message);
                }
            }
            else
            {
                dgvCurriculum.DataSource = null;
            }
        }

        #endregion

        #region Helper Methods

        private void ClearForm()
        {
            txtCourseCode.Clear();
            txtCourseCode.ReadOnly = false;
            txtCourseName.Clear();
            nudCredits.Value = 3;
            txtDescription.Clear();
            cboFaculty.SelectedIndex = -1;
            cboMajor.DataSource = null;
            dgvCourses.ClearSelection();
        }

        #endregion
    }
}
