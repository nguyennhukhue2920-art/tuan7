using Lab05.BUS;
using Lab05.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmRegister : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                dgvStudent.AutoGenerateColumns = false;
                SetupDataGridView();

                var listFacultys = facultyService.GetAll();
                FillFacultyCombobox(listFacultys);

                var listStudents = studentService.GetAllHasNoMajor();
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Cấu hình DataGridView
        private void SetupDataGridView()
        {
            dgvStudent.Columns.Clear();

            // Cột checkbox chọn sinh viên
            var colSelect = new DataGridViewCheckBoxColumn
            {
                Name = "colSelect",
                HeaderText = "Chọn",
                FillWeight = 20
            };
            dgvStudent.Columns.Add(colSelect);

            // Các cột thông tin
            dgvStudent.Columns.Add("colStudentID", "MSSV");
            dgvStudent.Columns.Add("colFullName", "Họ Tên");
            dgvStudent.Columns.Add("colFaculty", "Khoa");
            dgvStudent.Columns.Add("colAverageScore", "Điểm TB");

            // Không cho người dùng chỉnh sửa các cột (trừ cột chọn)
            dgvStudent.ReadOnly = false;
            dgvStudent.Columns["colSelect"].ReadOnly = false;
            foreach (DataGridViewColumn col in dgvStudent.Columns)
            {
                if (col.Name != "colSelect")
                    col.ReadOnly = true;
            }

            // Thiết lập hiển thị
            dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudent.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvStudent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvStudent.AllowUserToAddRows = false;
            dgvStudent.AllowUserToResizeColumns = false;
            dgvStudent.EditMode = DataGridViewEditMode.EditOnEnter;

            // Cột Họ Tên căn trái để dễ đọc
            dgvStudent.Columns["colFullName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Màu nền xen kẽ cho đẹp
            dgvStudent.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvStudent.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        }

        private void FillFacultyCombobox(List<Faculty> listFacultys)
        {
            cmbFaculty.DataSource = listFacultys;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void FillMajorCombobox(List<Major> listMajor)
        {
            cmbMajor.DataSource = listMajor;
            cmbMajor.DisplayMember = "Name"; // ✅ Hiển thị tên chuyên ngành
            cmbMajor.ValueMember = "MajorID";
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Faculty selectedFaculty = cmbFaculty.SelectedItem as Faculty;
            if (selectedFaculty != null)
            {
                var listMajor = majorService.GetAllByFaculty(selectedFaculty.FacultyID);
                FillMajorCombobox(listMajor);

                var listStudents = studentService.GetAllHasNoMajor(selectedFaculty.FacultyID);
                BindGrid(listStudents);
            }
        }

        private void cmbMajor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Major selectedMajor = cmbMajor.SelectedItem as Major;
            if (selectedMajor != null)
            {
                var listStudents = studentService.GetAllHasNoMajor(selectedMajor.FacultyID);
                BindGrid(listStudents);
            }
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                dgvStudent.Rows.Add(false,
                    item.StudentID,
                    item.FullName,
                    item.Faculty?.FacultyName ?? "",
                    item.AverageScore);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cmbMajor.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int majorID = (int)cmbMajor.SelectedValue;
            List<string> selectedStudents = new List<string>();

            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                bool isChecked = Convert.ToBoolean(row.Cells["colSelect"].Value);
                if (isChecked)
                {
                    selectedStudents.Add(row.Cells["colStudentID"].Value.ToString());
                }
            }

            if (selectedStudents.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sinh viên để đăng ký.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                foreach (var id in selectedStudents)
                {
                    var student = studentService.FindById(id);
                    if (student != null)
                    {
                        student.MajorID = majorID;
                        studentService.InsertUpdate(student);
                    }
                }

                MessageBox.Show("Đăng ký chuyên ngành thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Faculty selectedFaculty = cmbFaculty.SelectedItem as Faculty;
                var listStudents = studentService.GetAllHasNoMajor(selectedFaculty.FacultyID);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Không cần xử lý thêm
        }
    }
}
