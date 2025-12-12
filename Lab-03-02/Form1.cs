using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_03_02
{
    public partial class Form1 : Form
    {
        private string duongDanHienTai = "";

        private MenuStrip menuStrip2;
        private ToolStripMenuItem hệThống;
        private ToolStripMenuItem tạoVănBảnMới;
        private ToolStripMenuItem mởTậpTin;
        private ToolStripMenuItem lưuNộiDungVănBản;
        private ToolStripMenuItem thoát;
        private ToolStripMenuItem địnhDạng;
        private RichTextBox richTextVANBAN;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripNEW;
        private ToolStripButton toolStripSAVE;
        private ToolStripComboBox toolStripFONT;
        private ToolStripComboBox toolStripFONTCOCHU;
        private ToolStripButton toolStripDAM;
        private ToolStripButton toolStripNGHIENG;
        private ToolStripButton toolStripTEXTCOLOR;
        private ToolStripButton toolStripCOLOR;
        private ToolStripButton toolStripGACH;

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // 1. Load danh sách Font
            foreach (FontFamily f in new InstalledFontCollection().Families)
            {
                toolStripFONT.Items.Add(f.Name);
            }
            toolStripFONT.SelectedItem = "Tahoma"; // Chọn mặc định

            // 2. Load danh sách Size
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
            {
                toolStripFONTCOCHU.Items.Add(s);
            }
            toolStripFONTCOCHU.SelectedItem = 14; // Chọn mặc định

            // 3. Set Font mặc định cho khung soạn thảo
            richTextVANBAN.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

        private void XuLyTaoMoi()
        {
            richTextVANBAN.Clear();
            duongDanHienTai = "";
            richTextVANBAN.Font = new Font("Tahoma", 14, FontStyle.Regular);
            toolStripFONT.SelectedItem = "Tahoma";
            toolStripFONTCOCHU.SelectedItem = 14;
        }

        private void XuLyLuuFile()
        {
            if (string.IsNullOrEmpty(duongDanHienTai))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "RichText Files|*.rtf|Text Files|*.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    duongDanHienTai = sfd.FileName;
                    richTextVANBAN.SaveFile(duongDanHienTai, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu thành công!");
                }
            }
            else
            {
                try
                {
                    richTextVANBAN.SaveFile(duongDanHienTai, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void XuLyMoFile()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "RichText Files|*.rtf|Text Files|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                duongDanHienTai = ofd.FileName;
                try
                {
                    if (Path.GetExtension(duongDanHienTai).ToLower() == ".txt")
                        richTextVANBAN.LoadFile(duongDanHienTai, RichTextBoxStreamType.PlainText);
                    else
                        richTextVANBAN.LoadFile(duongDanHienTai, RichTextBoxStreamType.RichText);

                    MessageBox.Show("Mở file thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        private void XuLyDinhDang(FontStyle styleCanDoi)
        {
            if (richTextVANBAN.SelectionFont != null)
            {
                FontStyle currentStyle = richTextVANBAN.SelectionFont.Style;
                // Dùng toán tử XOR (^) để bật/tắt style
                FontStyle newStyle = currentStyle ^ styleCanDoi;
                richTextVANBAN.SelectionFont = new Font(richTextVANBAN.SelectionFont, newStyle);
            }
        }
        private void InitializeComponent()
        {
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.hệThống = new System.Windows.Forms.ToolStripMenuItem();
            this.thoát = new System.Windows.Forms.ToolStripMenuItem();
            this.địnhDạng = new System.Windows.Forms.ToolStripMenuItem();
            this.richTextVANBAN = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripFONT = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripFONTCOCHU = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripNEW = new System.Windows.Forms.ToolStripButton();
            this.toolStripSAVE = new System.Windows.Forms.ToolStripButton();
            this.toolStripDAM = new System.Windows.Forms.ToolStripButton();
            this.toolStripNGHIENG = new System.Windows.Forms.ToolStripButton();
            this.toolStripGACH = new System.Windows.Forms.ToolStripButton();
            this.toolStripTEXTCOLOR = new System.Windows.Forms.ToolStripButton();
            this.toolStripCOLOR = new System.Windows.Forms.ToolStripButton();
            this.tạoVănBảnMới = new System.Windows.Forms.ToolStripMenuItem();
            this.mởTậpTin = new System.Windows.Forms.ToolStripMenuItem();
            this.lưuNộiDungVănBản = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThống,
            this.địnhDạng});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(783, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // hệThống
            // 
            this.hệThống.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tạoVănBảnMới,
            this.mởTậpTin,
            this.lưuNộiDungVănBản,
            this.thoát});
            this.hệThống.Name = "hệThống";
            this.hệThống.Size = new System.Drawing.Size(72, 20);
            this.hệThống.Text = "Hệ Thống";
            this.hệThống.Click += new System.EventHandler(this.hệThống_Click);
            // 
            // thoát
            // 
            this.thoát.Name = "thoát";
            this.thoát.Size = new System.Drawing.Size(193, 22);
            this.thoát.Text = "Thoát";
            this.thoát.Click += new System.EventHandler(this.thoát_Click);
            // 
            // địnhDạng
            // 
            this.địnhDạng.Name = "địnhDạng";
            this.địnhDạng.Size = new System.Drawing.Size(75, 20);
            this.địnhDạng.Text = "Định Dạng";
            this.địnhDạng.Click += new System.EventHandler(this.địnhDạng_Click);
            // 
            // richTextVANBAN
            // 
            this.richTextVANBAN.Location = new System.Drawing.Point(0, 52);
            this.richTextVANBAN.Name = "richTextVANBAN";
            this.richTextVANBAN.Size = new System.Drawing.Size(783, 390);
            this.richTextVANBAN.TabIndex = 2;
            this.richTextVANBAN.Text = "";
            this.richTextVANBAN.TextChanged += new System.EventHandler(this.richTextVANBAN_TextChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripNEW,
            this.toolStripSAVE,
            this.toolStripFONT,
            this.toolStripFONTCOCHU,
            this.toolStripDAM,
            this.toolStripNGHIENG,
            this.toolStripGACH,
            this.toolStripTEXTCOLOR,
            this.toolStripCOLOR});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(783, 25);
            this.toolStrip1.TabIndex = 3;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripFONT
            // 
            this.toolStripFONT.Name = "toolStripFONT";
            this.toolStripFONT.Size = new System.Drawing.Size(121, 25);
            this.toolStripFONT.SelectedIndexChanged += new System.EventHandler(this.toolStripFONT_SelectedIndexChanged);
            this.toolStripFONT.Click += new System.EventHandler(this.toolStripFONT_Click);
            // 
            // toolStripFONTCOCHU
            // 
            this.toolStripFONTCOCHU.Name = "toolStripFONTCOCHU";
            this.toolStripFONTCOCHU.Size = new System.Drawing.Size(121, 25);
            this.toolStripFONTCOCHU.SelectedIndexChanged += new System.EventHandler(this.toolStripFONTCOCHU_SelectedIndexChanged);
            this.toolStripFONTCOCHU.Click += new System.EventHandler(this.toolStripFONTCOCHU_Click);
            // 
            // toolStripNEW
            // 
            this.toolStripNEW.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripNEW.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_083936;
            this.toolStripNEW.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripNEW.Name = "toolStripNEW";
            this.toolStripNEW.Size = new System.Drawing.Size(23, 22);
            this.toolStripNEW.Text = "toolStripButton1";
            this.toolStripNEW.Click += new System.EventHandler(this.toolStripNEW_Click);
            // 
            // toolStripSAVE
            // 
            this.toolStripSAVE.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripSAVE.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090147;
            this.toolStripSAVE.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSAVE.Name = "toolStripSAVE";
            this.toolStripSAVE.Size = new System.Drawing.Size(23, 22);
            this.toolStripSAVE.Text = "toolStripButton2";
            this.toolStripSAVE.Click += new System.EventHandler(this.toolStripSAVE_Click);
            // 
            // toolStripDAM
            // 
            this.toolStripDAM.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDAM.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090249;
            this.toolStripDAM.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDAM.Name = "toolStripDAM";
            this.toolStripDAM.Size = new System.Drawing.Size(23, 22);
            this.toolStripDAM.Text = "toolStripButton3";
            this.toolStripDAM.Click += new System.EventHandler(this.toolStripDAM_Click);
            // 
            // toolStripNGHIENG
            // 
            this.toolStripNGHIENG.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripNGHIENG.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090326;
            this.toolStripNGHIENG.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripNGHIENG.Name = "toolStripNGHIENG";
            this.toolStripNGHIENG.Size = new System.Drawing.Size(23, 22);
            this.toolStripNGHIENG.Text = "toolStripButton4";
            this.toolStripNGHIENG.Click += new System.EventHandler(this.toolStripNGHIENG_Click);
            // 
            // toolStripGACH
            // 
            this.toolStripGACH.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripGACH.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090500;
            this.toolStripGACH.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripGACH.Name = "toolStripGACH";
            this.toolStripGACH.Size = new System.Drawing.Size(23, 22);
            this.toolStripGACH.Text = "toolStripButton5";
            this.toolStripGACH.Click += new System.EventHandler(this.toolStripGACH_Click);
            // 
            // toolStripTEXTCOLOR
            // 
            this.toolStripTEXTCOLOR.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripTEXTCOLOR.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_105255;
            this.toolStripTEXTCOLOR.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripTEXTCOLOR.Name = "toolStripTEXTCOLOR";
            this.toolStripTEXTCOLOR.Size = new System.Drawing.Size(23, 22);
            this.toolStripTEXTCOLOR.Text = "toolStripButton1";
            this.toolStripTEXTCOLOR.Click += new System.EventHandler(this.toolStripTEXTCOLOR_Click);
            // 
            // toolStripCOLOR
            // 
            this.toolStripCOLOR.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripCOLOR.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_105323;
            this.toolStripCOLOR.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripCOLOR.Name = "toolStripCOLOR";
            this.toolStripCOLOR.Size = new System.Drawing.Size(23, 22);
            this.toolStripCOLOR.Text = "toolStripButton2";
            this.toolStripCOLOR.Click += new System.EventHandler(this.toolStripCOLOR_Click);
            // 
            // tạoVănBảnMới
            // 
            this.tạoVănBảnMới.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090119;
            this.tạoVănBảnMới.Name = "tạoVănBảnMới";
            this.tạoVănBảnMới.Size = new System.Drawing.Size(193, 22);
            this.tạoVănBảnMới.Text = "Tạo Văn Bản Mới";
            this.tạoVănBảnMới.Click += new System.EventHandler(this.tạoVănBảnMới_Click);
            // 
            // mởTậpTin
            // 
            this.mởTậpTin.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_084242;
            this.mởTậpTin.Name = "mởTậpTin";
            this.mởTậpTin.Size = new System.Drawing.Size(193, 22);
            this.mởTậpTin.Text = "Mở Tập Tin";
            this.mởTậpTin.Click += new System.EventHandler(this.mởTậpTin_Click);
            // 
            // lưuNộiDungVănBản
            // 
            this.lưuNộiDungVănBản.Image = global::Lab_03_02.Properties.Resources.Screenshot_2025_12_12_090147;
            this.lưuNộiDungVănBản.Name = "lưuNộiDungVănBản";
            this.lưuNộiDungVănBản.Size = new System.Drawing.Size(193, 22);
            this.lưuNộiDungVănBản.Text = "Lưu Nội Dung Văn Bản";
            this.lưuNộiDungVănBản.Click += new System.EventHandler(this.lưuNộiDungVănBản_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(783, 439);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.richTextVANBAN);
            this.Controls.Add(this.menuStrip2);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void hệThống_Click(object sender, EventArgs e)
        {

        }

        private void tạoVănBảnMới_Click(object sender, EventArgs e)
        {
            XuLyTaoMoi();
        }

        private void mởTậpTin_Click(object sender, EventArgs e)
        {
            XuLyMoFile();
        }

        private void lưuNộiDungVănBản_Click(object sender, EventArgs e)
        {
            XuLyLuuFile();
        }

        private void thoát_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void địnhDạng_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            fd.ShowColor = true;
            if (fd.ShowDialog() != DialogResult.Cancel)
            {
                richTextVANBAN.SelectionFont = fd.Font;
                richTextVANBAN.SelectionColor = fd.Color;
            }
        }

        private void toolStripNEW_Click(object sender, EventArgs e)
        {
            XuLyTaoMoi();
        }

        private void toolStripSAVE_Click(object sender, EventArgs e)
        {
            XuLyLuuFile();
        }
        private void toolStripFONT_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (richTextVANBAN.SelectionFont != null)
                {
                    string fontName = toolStripFONT.SelectedItem.ToString();
                    float fontSize = richTextVANBAN.SelectionFont.Size;
                    richTextVANBAN.SelectionFont = new Font(fontName, fontSize, richTextVANBAN.SelectionFont.Style);
                }
            }
            catch { }
        }
        private void toolStripFONTCOCHU_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (richTextVANBAN.SelectionFont != null)
                {
                    string fontName = richTextVANBAN.SelectionFont.Name;
                    float fontSize = float.Parse(toolStripFONTCOCHU.SelectedItem.ToString());
                    richTextVANBAN.SelectionFont = new Font(fontName, fontSize, richTextVANBAN.SelectionFont.Style);
                }
            }
            catch { }
        }
        private void toolStripFONT_Click(object sender, EventArgs e)
        {

        }

        private void toolStripFONTCOCHU_Click(object sender, EventArgs e)
        {

        }

        private void toolStripDAM_Click(object sender, EventArgs e)
        {
            XuLyDinhDang(FontStyle.Bold);
        }

        private void toolStripNGHIENG_Click(object sender, EventArgs e)
        {
            XuLyDinhDang(FontStyle.Italic);
        }

        private void toolStripGACH_Click(object sender, EventArgs e)
        {
            XuLyDinhDang(FontStyle.Underline);
        }

        private void richTextVANBAN_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripTEXTCOLOR_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng ColorDialog để chọn màu
            ColorDialog colorDialog = new ColorDialog();

            // Hiển thị bảng màu và kiểm tra nếu người dùng nhấn OK
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                // Thay đổi màu của đoạn văn bản đang được chọn (bôi đen)
                richTextVANBAN.SelectionColor = colorDialog.Color;
            }
        }

        private void toolStripCOLOR_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng ColorDialog
            ColorDialog colorDialog = new ColorDialog();

            // Hiển thị bảng màu và kiểm tra nếu người dùng nhấn OK
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                // Thay đổi màu nền của toàn bộ khung soạn thảo (RichTextBox)
                richTextVANBAN.BackColor = colorDialog.Color;

                // MỞ RỘNG: Nếu bạn muốn đổi màu nền (Highlight) cho dòng chữ đang chọn thôi
                // thì dùng dòng lệnh dưới đây thay cho dòng ở trên:
                // richTextVANBAN.SelectionBackColor = colorDialog.Color; 
            }
        }
    }
}
