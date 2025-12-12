using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_03_03
{
    public partial class frmAddStudent : Form
    {
        // 1. Khai báo Delegate (Khuôn mẫu hàm gửi dữ liệu)
        // Delegate này nhận vào 4 tham số string/float tương ứng thông tin SV
        public delegate void AddStudentDelegate(string id, string name, string faculty, float score);

        // 2. Khai báo biến Delegate
        public AddStudentDelegate OnAddStudent;

        // Danh sách ID đã tồn tại (để kiểm tra trùng)
        private List<string> existingIDs;

        // Constructor nhận vào danh sách ID cũ để check trùng
        public frmAddStudent(List<string> ids)
        {
            InitializeComponent();
            existingIDs = ids;
        }
        private void frmAddStudent_Load(object sender, EventArgs e)
        {
            // Thêm dữ liệu mẫu cho ComboBox Khoa
            cmbKhoa.Items.Add("Công nghệ thông tin");
            cmbKhoa.Items.Add("Ngôn ngữ Anh");
            cmbKhoa.Items.Add("Quản trị kinh doanh");
            cmbKhoa.SelectedIndex = 0;
        }

        private void txtMSV_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenSV_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDiemTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // --- VALIDATION (KIỂM TRA DỮ LIỆU) ---

            // 1. Kiểm tra nhập thiếu
            if (string.IsNullOrEmpty(txtMSV.Text) || string.IsNullOrEmpty(txtTenSV.Text) || string.IsNullOrEmpty(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra trùng Mã số sinh viên
            if (existingIDs.Contains(txtMSV.Text))
            {
                MessageBox.Show("Mã số sinh viên đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Kiểm tra Điểm (Phải là số và từ 0-10)
            float diem;
            bool isNumber = float.TryParse(txtDiemTB.Text, out diem);
            if (!isNumber || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- TRUYỀN DỮ LIỆU VỀ FORM CHA ---

            // Gọi Delegate để bắn dữ liệu về Form Main
            if (OnAddStudent != null)
            {
                OnAddStudent(txtMSV.Text, txtTenSV.Text, cmbKhoa.Text, diem);
            }

            // Đóng form sau khi thêm thành công
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
