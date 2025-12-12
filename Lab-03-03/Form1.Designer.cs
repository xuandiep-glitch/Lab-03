namespace Lab_03_03
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăng = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmMới = new System.Windows.Forms.ToolStripMenuItem();
            this.thoát = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTIM = new System.Windows.Forms.ToolStrip();
            this.toolStripADD = new System.Windows.Forms.ToolStripButton();
            this.toolStripTHEM = new System.Windows.Forms.ToolStripLabel();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripXOA = new System.Windows.Forms.ToolStripLabel();
            this.toolStripTIMKIEM = new System.Windows.Forms.ToolStripLabel();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.dataGridViewBANGSV = new System.Windows.Forms.DataGridView();
            this.ColumnSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnMSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.toolStripTIM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBANGSV)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăng});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(822, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            this.menuStrip1.TextChanged += new System.EventHandler(this.toolStripTextBox1_TextChanged);
            // 
            // chứcNăng
            // 
            this.chứcNăng.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmMới,
            this.thoát});
            this.chứcNăng.Name = "chứcNăng";
            this.chứcNăng.Size = new System.Drawing.Size(79, 20);
            this.chứcNăng.Text = "Chức Năng";
            this.chứcNăng.Click += new System.EventHandler(this.chứcNăngToolStripMenuItem_Click);
            // 
            // thêmMới
            // 
            this.thêmMới.Name = "thêmMới";
            this.thêmMới.Size = new System.Drawing.Size(129, 22);
            this.thêmMới.Text = "Thêm Mới";
            this.thêmMới.Click += new System.EventHandler(this.thêmMới_Click);
            // 
            // thoát
            // 
            this.thoát.Name = "thoát";
            this.thoát.Size = new System.Drawing.Size(129, 22);
            this.thoát.Text = "Thoát";
            this.thoát.Click += new System.EventHandler(this.thoát_Click);
            // 
            // toolStripTIM
            // 
            this.toolStripTIM.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripADD,
            this.toolStripTHEM,
            this.toolStripButton1,
            this.toolStripXOA,
            this.toolStripTIMKIEM,
            this.toolStripTextBox1});
            this.toolStripTIM.Location = new System.Drawing.Point(0, 24);
            this.toolStripTIM.Name = "toolStripTIM";
            this.toolStripTIM.Size = new System.Drawing.Size(822, 25);
            this.toolStripTIM.TabIndex = 1;
            this.toolStripTIM.Text = "toolStrip1";
            this.toolStripTIM.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStripTIM_ItemClicked);
            // 
            // toolStripADD
            // 
            this.toolStripADD.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripADD.Image = global::Lab_03_03.Properties.Resources.Screenshot_2025_12_12_101825;
            this.toolStripADD.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripADD.Name = "toolStripADD";
            this.toolStripADD.Size = new System.Drawing.Size(23, 22);
            this.toolStripADD.Text = "toolStripButton1";
            this.toolStripADD.Click += new System.EventHandler(this.toolStripADD_Click);
            // 
            // toolStripTHEM
            // 
            this.toolStripTHEM.Name = "toolStripTHEM";
            this.toolStripTHEM.Size = new System.Drawing.Size(62, 22);
            this.toolStripTHEM.Text = "Thêm Mới";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::Lab_03_03.Properties.Resources.Screenshot_2025_12_12_102631;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            this.toolStripButton1.DoubleClick += new System.EventHandler(this.toolStripButton1_DoubleClick);
            // 
            // toolStripXOA
            // 
            this.toolStripXOA.Name = "toolStripXOA";
            this.toolStripXOA.Size = new System.Drawing.Size(27, 22);
            this.toolStripXOA.Text = "Xoá";
            // 
            // toolStripTIMKIEM
            // 
            this.toolStripTIMKIEM.Name = "toolStripTIMKIEM";
            this.toolStripTIMKIEM.Size = new System.Drawing.Size(110, 22);
            this.toolStripTIMKIEM.Text = "Tìm Kiếm Theo Tên";
            this.toolStripTIMKIEM.Click += new System.EventHandler(this.toolStripLabel2_Click);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 25);
            this.toolStripTextBox1.Click += new System.EventHandler(this.toolStripTextBox1_Click);
            this.toolStripTextBox1.TextChanged += new System.EventHandler(this.toolStripTextBox1_TextChanged);
            // 
            // dataGridViewBANGSV
            // 
            this.dataGridViewBANGSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBANGSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnSTT,
            this.ColumnMSSV,
            this.ColumnHoTen,
            this.ColumnKhoa,
            this.ColumnDiem});
            this.dataGridViewBANGSV.Location = new System.Drawing.Point(0, 52);
            this.dataGridViewBANGSV.Name = "dataGridViewBANGSV";
            this.dataGridViewBANGSV.Size = new System.Drawing.Size(822, 400);
            this.dataGridViewBANGSV.TabIndex = 2;
            this.dataGridViewBANGSV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBANGSV_CellContentClick);
            // 
            // ColumnSTT
            // 
            this.ColumnSTT.HeaderText = "STT";
            this.ColumnSTT.Name = "ColumnSTT";
            this.ColumnSTT.Width = 75;
            // 
            // ColumnMSSV
            // 
            this.ColumnMSSV.HeaderText = "Mã Số SV";
            this.ColumnMSSV.Name = "ColumnMSSV";
            // 
            // ColumnHoTen
            // 
            this.ColumnHoTen.HeaderText = "Họ Tên";
            this.ColumnHoTen.Name = "ColumnHoTen";
            this.ColumnHoTen.Width = 250;
            // 
            // ColumnKhoa
            // 
            this.ColumnKhoa.HeaderText = "Khoa";
            this.ColumnKhoa.Name = "ColumnKhoa";
            this.ColumnKhoa.Width = 250;
            // 
            // ColumnDiem
            // 
            this.ColumnDiem.HeaderText = "Điểm TB";
            this.ColumnDiem.Name = "ColumnDiem";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 450);
            this.Controls.Add(this.dataGridViewBANGSV);
            this.Controls.Add(this.toolStripTIM);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStripTIM.ResumeLayout(false);
            this.toolStripTIM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBANGSV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăng;
        private System.Windows.Forms.ToolStrip toolStripTIM;
        private System.Windows.Forms.ToolStripButton toolStripADD;
        private System.Windows.Forms.ToolStripMenuItem thêmMới;
        private System.Windows.Forms.ToolStripMenuItem thoát;
        private System.Windows.Forms.ToolStripLabel toolStripTHEM;
        private System.Windows.Forms.ToolStripLabel toolStripTIMKIEM;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.DataGridView dataGridViewBANGSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnMSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDiem;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripLabel toolStripXOA;
    }
}

