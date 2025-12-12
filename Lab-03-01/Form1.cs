using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_03_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string s = "Hôm nay là ngày: " + DateTime.Now.ToString("dd/MM/yyyy");
            s = s + " - Bây giờ là: " + DateTime.Now.ToString("hh:mm:ss tt");
            toolStripStatusLabel1.Text = s;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void oPENToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại mở file
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Thiết lập bộ lọc các loại file theo yêu cầu đề bài
            // ( *.avi *.mpeg *.wav *.midi *.mp4 *.mp3 )
            openFileDialog.Filter = "Media Files|*.avi;*.mpeg;*.wav;*.midi;*.mp4;*.mp3|All Files|*.*";

            // Nếu người dùng chọn file và ấn OK
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Gán đường dẫn file vào Windows Media Player để phát
                axWindowsMediaPlayer1.URL = openFileDialog.FileName;
            }
        }

        private void cLOSEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void fILEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
