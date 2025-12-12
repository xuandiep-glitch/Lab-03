using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lab_03_03.frmAddStudent;

namespace Lab_03_03
{
    public partial class Form1 : Form
    {
        List<Student> listStudents = new List<Student>();


        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Tạo dữ liệu mẫu ban đầu
            listStudents = new List<Student>
            {
                new Student { StudentID = "SV001", FullName = "Nguyễn Văn A", Faculty = "Công nghệ thông tin", AverageScore = 8.5f },
                new Student { StudentID = "SV002", FullName = "Trần Thị B", Faculty = "Ngôn ngữ Anh", AverageScore = 9.0f },
                new Student { StudentID = "SV003", FullName = "Lê Văn C", Faculty = "Quản trị kinh doanh", AverageScore = 7.5f }
            };

            // 2. Hiển thị lên lưới
            BindGrid(listStudents);
        }
        private void BindGrid(List<Student> students)
        {
            // Sửa tên dgvStudent thành dataGridViewBANGSV cho khớp với giao diện của bạn
            dataGridViewBANGSV.Rows.Clear();

            foreach (var item in students)
            {
                int index = dataGridViewBANGSV.Rows.Add();
                dataGridViewBANGSV.Rows[index].Cells[0].Value = item.StudentID;
                dataGridViewBANGSV.Rows[index].Cells[1].Value = item.FullName;
                dataGridViewBANGSV.Rows[index].Cells[2].Value = item.Faculty;
                dataGridViewBANGSV.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }
        private void ReceiveDataFromChild(string id, string name, string faculty, float score)
        {
            // Tạo sinh viên mới
            Student newStudent = new Student
            {
                StudentID = id,
                FullName = name,
                Faculty = faculty,
                AverageScore = score
            };

            // Thêm vào danh sách gốc
            listStudents.Add(newStudent);

            // Cập nhật lại giao diện
            BindGrid(listStudents);

            MessageBox.Show("Thêm mới sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void OpenAddForm()
        {
            // Lấy danh sách ID hiện tại để truyền sang form con check trùng
            List<string> currentIDs = listStudents.Select(s => s.StudentID).ToList();

            // Khởi tạo Form con
            frmAddStudent frm = new frmAddStudent(currentIDs);

            // GÁN DELEGATE: Nối sự kiện
            frm.OnAddStudent += new AddStudentDelegate(ReceiveDataFromChild);

            // Hiển thị form con
            frm.ShowDialog();
        }
        private void chứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewBANGSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra xem người dùng có chọn dòng nào chưa
                // Sử dụng CurrentRow để lấy dòng hiện tại đang được focus
                if (dataGridViewBANGSV.CurrentRow == null || dataGridViewBANGSV.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Lấy Mã số sinh viên (MSSV) của dòng đang chọn
                // Giả sử Cột 0 là MSSV (Cells[0])
                string studentID = dataGridViewBANGSV.CurrentRow.Cells[0].Value.ToString();

                // 3. Tìm sinh viên đó trong danh sách gốc (listStudents)
                // Dùng hàm FirstOrDefault để tìm sinh viên có ID trùng với ID vừa lấy
                Student studentToDelete = listStudents.FirstOrDefault(s => s.StudentID == studentID);

                if (studentToDelete != null)
                {
                    // 4. Hiện hộp thoại hỏi xác nhận cho chắc chắn
                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa sinh viên có mã số {studentID} không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // 5. Xóa khỏi danh sách gốc
                        listStudents.Remove(studentToDelete);

                        // 6. Cập nhật lại giao diện (Load lại bảng)
                        BindGrid(listStudents);

                        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên trong danh sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu có sự cố bất ngờ (ví dụ dòng trống)
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripADD_Click(object sender, EventArgs e)
        {
            OpenAddForm();
        }

        private void thêmMới_Click(object sender, EventArgs e)
        {
            OpenAddForm();
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
            string keyword = toolStripTextBox1.Text.ToLower();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                BindGrid(listStudents); // Hiện tất cả nếu ô tìm kiếm rỗng
            }
            else
            {
                // Lọc danh sách theo tên
                var filteredList = listStudents.Where(s => s.FullName.ToLower().Contains(keyword)).ToList();
                BindGrid(filteredList);
            }
        }

        private void thoát_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            string keyword = toolStripTextBox1.Text.ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                BindGrid(listStudents); // Hiện tất cả nếu ô tìm kiếm rỗng
            }
            else
            {
                // Lọc danh sách theo tên
                var filteredList = listStudents.Where(s => s.FullName.ToLower().Contains(keyword)).ToList();
                BindGrid(filteredList);
            }
        }

        private void toolStripButton1_DoubleClick(object sender, EventArgs e)
        {

        }

        private void toolStripTIM_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
