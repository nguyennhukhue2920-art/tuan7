using Lab05.BUS;
using Lab05.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmsinhvien : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        public frmsinhvien()
        {
            InitializeComponent();
        }

        private void ClearData()
        {
            txtStudentID.Text = String.Empty;
            txtFullName.Text = String.Empty;
            txtAverageScore.Text = String.Empty;
            cmbFaculty.SelectedIndex = 0;
            picAvatar.Image = null;
            avatarFilePath = String.Empty;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle(dgvStudent);
                var listFacultys = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            listFacultys.Insert(0, new Faculty() { FacultyID = 0, FacultyName = "" });
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }
        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value =
                    item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.MajorID != null)
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name + "";
            }
            picAvatar.Image = null;
        }
        public void setGridViewStyle(DataGridView dgview)
        {
            dgview.BorderStyle = BorderStyle.None;
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgview.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;
            dgview.BackgroundColor = Color.White;
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private string avatarFilePath = string.Empty;

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    picAvatar.Image = Image.FromFile(avatarFilePath);
                }
            }
        }

        private void LoadAvatar(string studentID)
        {
            picAvatar.Image = null;

            string folderPath = Path.Combine(Application.StartupPath, "Images");
            var student = studentService.FindById(studentID);

            if (student != null && !string.IsNullOrEmpty(student.Avatar))
            {
                string avatarFilePathDB = Path.Combine(folderPath, student.Avatar);
                if (File.Exists(avatarFilePathDB))
                {
                    try
                    {
                        // Sửa lỗi: Tạo Bitmap mới từ file để giải phóng khóa file
                        using (var tempImage = Image.FromFile(avatarFilePathDB))
                        {
                            picAvatar.Image = new Bitmap(tempImage);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi tải ảnh đại diện: {ex.Message}", "Lỗi Tải Ảnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        picAvatar.Image = null;
                    }
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFilePath = Path.Combine(folderPath, $"{studentID}{fileExtension}");
                if (!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Không tìm thấy file: {sourceFilePath}");
                }

                File.Copy(sourceFilePath, targetFilePath, true);
                return $"{studentID}{fileExtension}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private bool ValidateInput()
        {
            // Kiểm tra MSSV
            string studentID = txtStudentID.Text.Trim();
            if (string.IsNullOrWhiteSpace(studentID))
            {
                MessageBox.Show("Vui lòng nhập MSSV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }

            // MSSV phải đủ 10 chữ số, không có chữ cái
            if (!System.Text.RegularExpressions.Regex.IsMatch(studentID, @"^\d{10}$"))
            {
                MessageBox.Show("MSSV phải gồm đúng 10 chữ số và không chứa chữ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }

            // Kiểm tra họ tên
            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Họ tên phải có ít nhất 3 ký tự và không chứa số
            if (fullName.Length < 3 || System.Text.RegularExpressions.Regex.IsMatch(fullName, @"\d"))
            {
                MessageBox.Show("Họ tên phải từ 3 ký tự trở lên và không chứa số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Kiểm tra điểm trung bình
            if (string.IsNullOrWhiteSpace(txtAverageScore.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm trung bình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAverageScore.Focus();
                return false;
            }

            if (!double.TryParse(txtAverageScore.Text, out double gpa) || gpa < 0 || gpa > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAverageScore.Focus();
                return false;
            }

            // Kiểm tra khoa
            if (cmbFaculty.SelectedValue == null || (int)cmbFaculty.SelectedValue == 0)
            {
                MessageBox.Show("Vui lòng chọn khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFaculty.Focus();
                return false;
            }

            return true;
        }


        private void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                string studentID = txtStudentID.Text.Trim();
                var existingStudent = studentService.FindById(studentID);
                bool isUpdate = existingStudent != null;

                // Hỏi xác nhận
                var confirmResult = MessageBox.Show(
                    isUpdate ? "Bạn có chắc muốn cập nhật thông tin sinh viên này không?"
                             : "Bạn có chắc muốn thêm sinh viên mới không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmResult == DialogResult.No)
                    return;

                // Tạo hoặc cập nhật thông tin sinh viên
                var student = existingStudent ?? new Student();
                student.StudentID = txtStudentID.Text;
                student.FullName = txtFullName.Text;
                student.AverageScore = double.Parse(txtAverageScore.Text);
                student.FacultyID = int.Parse(cmbFaculty.SelectedValue.ToString());
                student.MajorID = existingStudent?.MajorID;

                // Xử lý Avatar
                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtStudentID.Text);
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        student.Avatar = avatarFileName;
                    }
                }
                else if (!isUpdate)
                {
                    student.Avatar = null;
                }

                // Lưu vào cơ sở dữ liệu
                studentService.InsertUpdate(student);

                // Cập nhật lại danh sách
                BindGrid(studentService.GetAll());
                ClearData();
                avatarFilePath = string.Empty;

                // Thông báo thành công
                MessageBox.Show(
                    isUpdate ? "Cập nhật thông tin sinh viên thành công!"
                             : "Thêm sinh viên mới thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void chkUnRegister_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = new List<Student>();
            if (this.chkUnRegister.Checked)
                listStudents = studentService.GetAllHasNoMajor();
            else
                listStudents = studentService.GetAll();
            BindGrid(listStudents);
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;


            DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

            txtStudentID.Text = row.Cells[0].Value?.ToString();
            txtFullName.Text = row.Cells[1].Value?.ToString();

            // Tìm và set ComboBox dựa trên tên khoa
            string facultyName = row.Cells[2].Value?.ToString();
            if (!string.IsNullOrEmpty(facultyName))
            {
                cmbFaculty.Text = facultyName;
            }
            else
            {
                cmbFaculty.SelectedIndex = 0;
            }

            txtAverageScore.Text = row.Cells[3].Value?.ToString();

            string studentID = txtStudentID.Text;
            LoadAvatar(studentID);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentID = txtStudentID.Text;

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {studentID} không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Xóa trực tiếp từ DbContext (GIỮ NGUYÊN CODE CỦA BẠN)
                    using (var context = new StudentContextDB()) // hoặc QuanLySinhVienContext
                    {
                        var student = context.Students.FirstOrDefault(s => s.StudentID == studentID);
                        if (student != null)
                        {
                            context.Students.Remove(student);
                            context.SaveChanges();

                            // Xóa luôn file avatar nếu có
                            if (!string.IsNullOrEmpty(student.Avatar))
                            {
                                string folderPath = Path.Combine(Application.StartupPath, "Images");
                                string avatarPath = Path.Combine(folderPath, student.Avatar);
                                if (File.Exists(avatarPath))
                                {
                                    File.Delete(avatarPath);
                                }
                            }

                            MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo");
                            BindGrid(studentService.GetAll());
                            ClearData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy sinh viên cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister frm = new frmRegister();
            frm.ShowDialog();

            // Sau khi đóng form đăng ký, load lại danh sách sinh viên
            BindGrid(studentService.GetAll());
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {

        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}