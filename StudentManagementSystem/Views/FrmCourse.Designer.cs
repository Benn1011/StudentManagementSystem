namespace StudentManagementSystem.Views
{
    partial class FrmCourse
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabManageCourses = new System.Windows.Forms.TabPage();
            this.tabCurriculum = new System.Windows.Forms.TabPage();

            // === Tab 1 Controls ===
            this.grpCourseInfo = new System.Windows.Forms.GroupBox();
            this.lblCourseCode = new System.Windows.Forms.Label();
            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.lblCourseName = new System.Windows.Forms.Label();
            this.txtCourseName = new System.Windows.Forms.TextBox();
            this.lblCredits = new System.Windows.Forms.Label();
            this.nudCredits = new System.Windows.Forms.NumericUpDown();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.cboFaculty = new System.Windows.Forms.ComboBox();
            this.lblMajor = new System.Windows.Forms.Label();
            this.cboMajor = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvCourses = new System.Windows.Forms.DataGridView();

            // === Tab 2 Controls ===
            this.pnlCurrFilter = new System.Windows.Forms.Panel();
            this.lblCurrFaculty = new System.Windows.Forms.Label();
            this.cboCurrFaculty = new System.Windows.Forms.ComboBox();
            this.lblCurrMajor = new System.Windows.Forms.Label();
            this.cboCurrMajor = new System.Windows.Forms.ComboBox();
            this.dgvCurriculum = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tabManageCourses.SuspendLayout();
            this.tabCurriculum.SuspendLayout();
            this.grpCourseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCredits)).BeginInit();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.pnlCurrFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurriculum)).BeginInit();
            this.SuspendLayout();

            // =============================================
            // tabControl1
            // =============================================
            this.tabControl1.Controls.Add(this.tabManageCourses);
            this.tabControl1.Controls.Add(this.tabCurriculum);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1084, 661);
            this.tabControl1.TabIndex = 0;

            // tabManageCourses
            this.tabManageCourses.Controls.Add(this.dgvCourses);
            this.tabManageCourses.Controls.Add(this.pnlSearch);
            this.tabManageCourses.Controls.Add(this.grpCourseInfo);
            this.tabManageCourses.Location = new System.Drawing.Point(4, 29);
            this.tabManageCourses.Name = "tabManageCourses";
            this.tabManageCourses.Padding = new System.Windows.Forms.Padding(8);
            this.tabManageCourses.Size = new System.Drawing.Size(1076, 628);
            this.tabManageCourses.TabIndex = 0;
            this.tabManageCourses.Text = "  Quản lý Môn học  ";
            this.tabManageCourses.UseVisualStyleBackColor = true;

            // tabCurriculum
            this.tabCurriculum.Controls.Add(this.dgvCurriculum);
            this.tabCurriculum.Controls.Add(this.pnlCurrFilter);
            this.tabCurriculum.Location = new System.Drawing.Point(4, 29);
            this.tabCurriculum.Name = "tabCurriculum";
            this.tabCurriculum.Padding = new System.Windows.Forms.Padding(8);
            this.tabCurriculum.Size = new System.Drawing.Size(1076, 628);
            this.tabCurriculum.TabIndex = 1;
            this.tabCurriculum.Text = "  Khung Chương trình  ";
            this.tabCurriculum.UseVisualStyleBackColor = true;

            // =============================================
            // TAB 1 — MANAGE COURSES
            // =============================================

            // grpCourseInfo
            this.grpCourseInfo.Controls.Add(this.btnClear);
            this.grpCourseInfo.Controls.Add(this.btnDelete);
            this.grpCourseInfo.Controls.Add(this.btnCreate);
            this.grpCourseInfo.Controls.Add(this.txtDescription);
            this.grpCourseInfo.Controls.Add(this.lblDescription);
            this.grpCourseInfo.Controls.Add(this.cboMajor);
            this.grpCourseInfo.Controls.Add(this.lblMajor);
            this.grpCourseInfo.Controls.Add(this.cboFaculty);
            this.grpCourseInfo.Controls.Add(this.lblFaculty);
            this.grpCourseInfo.Controls.Add(this.nudCredits);
            this.grpCourseInfo.Controls.Add(this.lblCredits);
            this.grpCourseInfo.Controls.Add(this.txtCourseName);
            this.grpCourseInfo.Controls.Add(this.lblCourseName);
            this.grpCourseInfo.Controls.Add(this.txtCourseCode);
            this.grpCourseInfo.Controls.Add(this.lblCourseCode);
            this.grpCourseInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCourseInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpCourseInfo.Location = new System.Drawing.Point(8, 8);
            this.grpCourseInfo.Name = "grpCourseInfo";
            this.grpCourseInfo.Size = new System.Drawing.Size(1060, 230);
            this.grpCourseInfo.TabIndex = 0;
            this.grpCourseInfo.TabStop = false;
            this.grpCourseInfo.Text = "Thông tin Môn học";

            // Labels & Inputs — Column 1
            // lblCourseCode
            this.lblCourseCode.AutoSize = true;
            this.lblCourseCode.Location = new System.Drawing.Point(20, 35);
            this.lblCourseCode.Name = "lblCourseCode";
            this.lblCourseCode.Size = new System.Drawing.Size(95, 19);
            this.lblCourseCode.Text = "Mã môn học:";

            // txtCourseCode
            this.txtCourseCode.Location = new System.Drawing.Point(140, 32);
            this.txtCourseCode.MaxLength = 11;
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(200, 25);

            // lblCourseName
            this.lblCourseName.AutoSize = true;
            this.lblCourseName.Location = new System.Drawing.Point(20, 72);
            this.lblCourseName.Name = "lblCourseName";
            this.lblCourseName.Size = new System.Drawing.Size(99, 19);
            this.lblCourseName.Text = "Tên môn học:";

            // txtCourseName
            this.txtCourseName.Location = new System.Drawing.Point(140, 69);
            this.txtCourseName.MaxLength = 100;
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new System.Drawing.Size(340, 25);

            // lblCredits
            this.lblCredits.AutoSize = true;
            this.lblCredits.Location = new System.Drawing.Point(20, 109);
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Size = new System.Drawing.Size(80, 19);
            this.lblCredits.Text = "Số tín chỉ:";

            // nudCredits
            this.nudCredits.Location = new System.Drawing.Point(140, 106);
            this.nudCredits.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCredits.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudCredits.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.nudCredits.Name = "nudCredits";
            this.nudCredits.Size = new System.Drawing.Size(80, 25);

            // Labels & Inputs — Column 2
            // lblFaculty
            this.lblFaculty.AutoSize = true;
            this.lblFaculty.Location = new System.Drawing.Point(520, 35);
            this.lblFaculty.Name = "lblFaculty";
            this.lblFaculty.Size = new System.Drawing.Size(45, 19);
            this.lblFaculty.Text = "Khoa:";

            // cboFaculty
            this.cboFaculty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFaculty.FormattingEnabled = true;
            this.cboFaculty.Location = new System.Drawing.Point(640, 32);
            this.cboFaculty.Name = "cboFaculty";
            this.cboFaculty.Size = new System.Drawing.Size(300, 25);
            this.cboFaculty.SelectedIndexChanged += new System.EventHandler(this.cboFaculty_SelectedIndexChanged);

            // lblMajor
            this.lblMajor.AutoSize = true;
            this.lblMajor.Location = new System.Drawing.Point(520, 72);
            this.lblMajor.Name = "lblMajor";
            this.lblMajor.Size = new System.Drawing.Size(100, 19);
            this.lblMajor.Text = "Chuyên ngành:";

            // cboMajor
            this.cboMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMajor.FormattingEnabled = true;
            this.cboMajor.Location = new System.Drawing.Point(640, 69);
            this.cboMajor.Name = "cboMajor";
            this.cboMajor.Size = new System.Drawing.Size(300, 25);

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(520, 109);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(55, 19);
            this.lblDescription.Text = "Mô tả:";

            // txtDescription
            this.txtDescription.Location = new System.Drawing.Point(640, 106);
            this.txtDescription.MaxLength = 200;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(300, 55);

            // Buttons
            // btnCreate
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(140, 180);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(120, 35);
            this.btnCreate.Text = "Tạo mới";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(280, 180);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 35);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(420, 180);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 35);
            this.btnClear.Text = "Xóa form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // =============================================
            // Search Panel
            // =============================================
            this.pnlSearch.Controls.Add(this.btnRefresh);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(8, 238);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1060, 45);

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.Location = new System.Drawing.Point(10, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Tìm kiếm:";

            // txtSearch
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(100, 8);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 25);

            // btnSearch
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSearch.Location = new System.Drawing.Point(415, 7);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.Text = "Tìm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnRefresh
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(515, 7);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // =============================================
            // dgvCourses
            // =============================================
            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AllowUserToDeleteRows = false;
            this.dgvCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCourses.Location = new System.Drawing.Point(8, 283);
            this.dgvCourses.MultiSelect = false;
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.RowHeadersWidth = 30;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(1060, 337);
            this.dgvCourses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourses_CellClick);

            // =============================================
            // TAB 2 — CURRICULUM
            // =============================================

            // pnlCurrFilter
            this.pnlCurrFilter.Controls.Add(this.cboCurrMajor);
            this.pnlCurrFilter.Controls.Add(this.lblCurrMajor);
            this.pnlCurrFilter.Controls.Add(this.cboCurrFaculty);
            this.pnlCurrFilter.Controls.Add(this.lblCurrFaculty);
            this.pnlCurrFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCurrFilter.Location = new System.Drawing.Point(8, 8);
            this.pnlCurrFilter.Name = "pnlCurrFilter";
            this.pnlCurrFilter.Size = new System.Drawing.Size(1060, 60);

            // lblCurrFaculty
            this.lblCurrFaculty.AutoSize = true;
            this.lblCurrFaculty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrFaculty.Location = new System.Drawing.Point(10, 18);
            this.lblCurrFaculty.Name = "lblCurrFaculty";
            this.lblCurrFaculty.Text = "Khoa:";

            // cboCurrFaculty
            this.cboCurrFaculty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCurrFaculty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCurrFaculty.FormattingEnabled = true;
            this.cboCurrFaculty.Location = new System.Drawing.Point(80, 15);
            this.cboCurrFaculty.Name = "cboCurrFaculty";
            this.cboCurrFaculty.Size = new System.Drawing.Size(300, 25);
            this.cboCurrFaculty.SelectedIndexChanged += new System.EventHandler(this.cboCurrFaculty_SelectedIndexChanged);

            // lblCurrMajor
            this.lblCurrMajor.AutoSize = true;
            this.lblCurrMajor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrMajor.Location = new System.Drawing.Point(420, 18);
            this.lblCurrMajor.Name = "lblCurrMajor";
            this.lblCurrMajor.Text = "Chuyên ngành:";

            // cboCurrMajor
            this.cboCurrMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCurrMajor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCurrMajor.FormattingEnabled = true;
            this.cboCurrMajor.Location = new System.Drawing.Point(540, 15);
            this.cboCurrMajor.Name = "cboCurrMajor";
            this.cboCurrMajor.Size = new System.Drawing.Size(300, 25);
            this.cboCurrMajor.SelectedIndexChanged += new System.EventHandler(this.cboCurrMajor_SelectedIndexChanged);

            // dgvCurriculum
            this.dgvCurriculum.AllowUserToAddRows = false;
            this.dgvCurriculum.AllowUserToDeleteRows = false;
            this.dgvCurriculum.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCurriculum.BackgroundColor = System.Drawing.Color.White;
            this.dgvCurriculum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurriculum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCurriculum.Location = new System.Drawing.Point(8, 68);
            this.dgvCurriculum.MultiSelect = false;
            this.dgvCurriculum.Name = "dgvCurriculum";
            this.dgvCurriculum.ReadOnly = true;
            this.dgvCurriculum.RowHeadersWidth = 30;
            this.dgvCurriculum.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCurriculum.Size = new System.Drawing.Size(1060, 552);

            // =============================================
            // FrmCourse
            // =============================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 661);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmCourse";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Môn học & Khung Chương trình";

            this.tabControl1.ResumeLayout(false);
            this.tabManageCourses.ResumeLayout(false);
            this.tabCurriculum.ResumeLayout(false);
            this.grpCourseInfo.ResumeLayout(false);
            this.grpCourseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCredits)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.pnlCurrFilter.ResumeLayout(false);
            this.pnlCurrFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurriculum)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // Tab Control
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabManageCourses;
        private System.Windows.Forms.TabPage tabCurriculum;

        // Tab 1 - Manage Courses
        private System.Windows.Forms.GroupBox grpCourseInfo;
        private System.Windows.Forms.Label lblCourseCode;
        private System.Windows.Forms.TextBox txtCourseCode;
        private System.Windows.Forms.Label lblCourseName;
        private System.Windows.Forms.TextBox txtCourseName;
        private System.Windows.Forms.Label lblCredits;
        private System.Windows.Forms.NumericUpDown nudCredits;
        private System.Windows.Forms.Label lblFaculty;
        private System.Windows.Forms.ComboBox cboFaculty;
        private System.Windows.Forms.Label lblMajor;
        private System.Windows.Forms.ComboBox cboMajor;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCourses;

        // Tab 2 - Curriculum
        private System.Windows.Forms.Panel pnlCurrFilter;
        private System.Windows.Forms.Label lblCurrFaculty;
        private System.Windows.Forms.ComboBox cboCurrFaculty;
        private System.Windows.Forms.Label lblCurrMajor;
        private System.Windows.Forms.ComboBox cboCurrMajor;
        private System.Windows.Forms.DataGridView dgvCurriculum;
    }
}
