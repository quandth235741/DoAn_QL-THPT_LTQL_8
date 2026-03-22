namespace QuanLyDiemTHPT
{
    partial class frmTrangChu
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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            mnuDangNhap = new System.Windows.Forms.ToolStripMenuItem();
            mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            mnuDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            mnuQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            mnuGiaoVien = new System.Windows.Forms.ToolStripMenuItem();
            mnuHocSinh = new System.Windows.Forms.ToolStripMenuItem();
            mnuQuanLyDiem = new System.Windows.Forms.ToolStripMenuItem();
            mnuTKB = new System.Windows.Forms.ToolStripMenuItem();
            mnuLSHD = new System.Windows.Forms.ToolStripMenuItem();
            mnuHoTro = new System.Windows.Forms.ToolStripMenuItem();
            mnuHDSD = new System.Windows.Forms.ToolStripMenuItem();
            label1 = new System.Windows.Forms.Label();
            pnContent = new System.Windows.Forms.Panel();
            menuStrip1.SuspendLayout();
            pnContent.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.Transparent;
            menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuHoTro });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1540, 40);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMK, mnuThoat });
            mnuHeThong.Font = new System.Drawing.Font("Segoe UI", 12F);
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new System.Drawing.Size(136, 36);
            mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new System.Drawing.Size(263, 40);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new System.Drawing.Size(263, 40);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMK
            // 
            mnuDoiMK.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuDoiMK.Name = "mnuDoiMK";
            mnuDoiMK.Size = new System.Drawing.Size(263, 40);
            mnuDoiMK.Text = "Đổi mật khẩu";
            mnuDoiMK.Click += mnuDoiMK_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
            mnuThoat.Size = new System.Drawing.Size(263, 40);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuGiaoVien, mnuHocSinh, mnuQuanLyDiem, mnuTKB, mnuLSHD });
            mnuQuanLy.Font = new System.Drawing.Font("Segoe UI", 12F);
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new System.Drawing.Size(117, 36);
            mnuQuanLy.Text = "Quản Lý";
            // 
            // mnuGiaoVien
            // 
            mnuGiaoVien.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuGiaoVien.Name = "mnuGiaoVien";
            mnuGiaoVien.Size = new System.Drawing.Size(309, 40);
            mnuGiaoVien.Text = "Giáo viên";
            mnuGiaoVien.Click += mnuGiaoVien_Click;
            // 
            // mnuHocSinh
            // 
            mnuHocSinh.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuHocSinh.Name = "mnuHocSinh";
            mnuHocSinh.Size = new System.Drawing.Size(309, 40);
            mnuHocSinh.Text = "Học sinh";
            mnuHocSinh.Click += mnuHocSinh_Click;
            // 
            // mnuQuanLyDiem
            // 
            mnuQuanLyDiem.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuQuanLyDiem.Name = "mnuQuanLyDiem";
            mnuQuanLyDiem.Size = new System.Drawing.Size(309, 40);
            mnuQuanLyDiem.Text = "Điểm";
            mnuQuanLyDiem.Click += mnuQuanLyDiem_Click;
            // 
            // mnuTKB
            // 
            mnuTKB.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuTKB.Name = "mnuTKB";
            mnuTKB.Size = new System.Drawing.Size(309, 40);
            mnuTKB.Text = "Thời khóa biểu";
            mnuTKB.Click += mnuTKB_Click;
            // 
            // mnuLSHD
            // 
            mnuLSHD.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuLSHD.Name = "mnuLSHD";
            mnuLSHD.Size = new System.Drawing.Size(309, 40);
            mnuLSHD.Text = "Lịch sử hoạt động";
            mnuLSHD.Click += mnuLSHD_Click;
            // 
            // mnuHoTro
            // 
            mnuHoTro.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuHDSD });
            mnuHoTro.Font = new System.Drawing.Font("Segoe UI", 12F);
            mnuHoTro.Name = "mnuHoTro";
            mnuHoTro.Size = new System.Drawing.Size(98, 36);
            mnuHoTro.Text = "Hỗ trợ";
            // 
            // mnuHDSD
            // 
            mnuHDSD.BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            mnuHDSD.Name = "mnuHDSD";
            mnuHDSD.Size = new System.Drawing.Size(332, 40);
            mnuHDSD.Text = "Hướng dẫn sử dụng";
            // 
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.Color.Yellow;
            label1.Location = new System.Drawing.Point(0, 36);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(1540, 60);
            label1.TabIndex = 2;
            label1.Text = "HỆ THỐNG QUẢN LÝ HỌC SINH";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnContent
            // 
            pnContent.BackColor = System.Drawing.Color.Transparent;
            pnContent.Controls.Add(label1);
            pnContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnContent.Location = new System.Drawing.Point(0, 0);
            pnContent.Name = "pnContent";
            pnContent.Size = new System.Drawing.Size(1540, 990);
            pnContent.TabIndex = 3;
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackgroundImage = Properties.Resources.Screenshot_2026_03_15_213721;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(1540, 990);
            Controls.Add(menuStrip1);
            Controls.Add(pnContent);
            DoubleBuffered = true;
            MainMenuStrip = menuStrip1;
            Name = "frmTrangChu";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "TrangChu";
            Load += frmTrangChu_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnContent.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDangNhap;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMK;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLy;
        private System.Windows.Forms.ToolStripMenuItem mnuGiaoVien;
        private System.Windows.Forms.ToolStripMenuItem mnuHocSinh;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuHoTro;
        private System.Windows.Forms.ToolStripMenuItem mnuHDSD;
        private System.Windows.Forms.ToolStripMenuItem mnuTKB;
        private System.Windows.Forms.ToolStripMenuItem mnuLSHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnContent;
        
    }
}