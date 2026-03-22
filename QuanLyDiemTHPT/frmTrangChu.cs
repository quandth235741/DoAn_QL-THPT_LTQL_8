using System;
using System.Drawing;
using System.Windows.Forms;
using static QuanLyDiemTHPT.frmDangNhap;

namespace QuanLyDiemTHPT
{
    public partial class frmTrangChu : Form
    {
        private Form activeForm = null;
        private Size originalSize;
        private Point originalLocation;
        private bool isChildMaximized = false;

        public frmTrangChu()
        {
            InitializeComponent();
        }

        // ====================================================================
        // PHẦN 1: QUẢN LÝ GIAO DIỆN (PHÂN QUYỀN)
        // ====================================================================

        private void PhanQuyenUI()
        {
            string quyen = ThongTinDangNhap.Quyen;

            // 1. Mặc định hiện tất cả (Reset trạng thái)
            mnuGiaoVien.Visible = true;
            mnuHocSinh.Visible = true;
            mnuQuanLyDiem.Visible = true;
            mnuTKB.Visible = true;
            mnuLSHD.Visible = true;
            mnuHocSinh.Text = "Quản lý học sinh";

            // 2. Ẩn/Hiện dựa trên vai trò
            if (quyen == "GiaoVien")
            {
                mnuGiaoVien.Visible = false;
               
            }
            else if (quyen == "HocSinh")
            {
                mnuGiaoVien.Visible = false;
    
                mnuQuanLyDiem.Visible = false;

                // Đổi tên để phù hợp với học sinh
                mnuHocSinh.Text = "Thông tin cá nhân";
            }
        }

        private bool KiemTraDangNhap()
        {
            if (string.IsNullOrEmpty(ThongTinDangNhap.TenDangNhap))
            {
                MessageBox.Show("Vui lòng đăng nhập để sử dụng chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ====================================================================
        // PHẦN 2: LOGIC HIỂN THỊ FORM CON (Giữ nguyên cấu trúc của bạn)
        // ====================================================================
        public void OpenChildForm(Form childForm)
        {
            if (activeForm != null) activeForm.Close();

            activeForm = childForm;
            isChildMaximized = false;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.Sizable; 
            childForm.MinimizeBox = true;
            childForm.MaximizeBox = true;
            childForm.StartPosition = FormStartPosition.Manual;
            childForm.Anchor = AnchorStyles.None;

            pnContent.Controls.Clear();
            pnContent.Controls.Add(childForm);
            CenterChildForm(childForm);

            originalSize = childForm.Size;
            originalLocation = childForm.Location;
            childForm.BringToFront();
            childForm.Show();
        }

        private void CenterChildForm(Form frm)
        {
            if (frm == null || frm.IsDisposed) return;
            int x = (pnContent.ClientSize.Width - frm.Width) / 2;
            int y = (pnContent.ClientSize.Height - frm.Height) / 2;
            frm.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        // ====================================================================
        // SỰ KIỆN HỆ THỐNG (Đăng nhập, Đăng xuất, Thoát)
        // ====================================================================
        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ThongTinDangNhap.TenDangNhap)) return;

            frmDangNhap frmDN = new frmDangNhap();
            frmDN.StartPosition = FormStartPosition.CenterScreen;

            if (frmDN.ShowDialog(this) == DialogResult.OK)
            {
                string tenVaiTro = ThongTinDangNhap.Quyen;
                if (tenVaiTro == "Admin") tenVaiTro = "Quản trị viên";
                else if (tenVaiTro == "GiaoVien") tenVaiTro = "Giáo viên";
                else if (tenVaiTro == "HocSinh") tenVaiTro = "Học sinh";

                string tenHienThi = string.IsNullOrEmpty(ThongTinDangNhap.TenHienThi) ? ThongTinDangNhap.TenDangNhap : ThongTinDangNhap.TenHienThi;
                this.Text = $"Trang chủ (chào mừng {tenVaiTro} : {tenHienThi})";

                // Gọi hàm phân quyền ngay sau khi đăng nhập thành công
                PhanQuyenUI();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ThongTinDangNhap.TenDangNhap)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (activeForm != null) activeForm.Close();

                // Reset dữ liệu phiên làm việc
                ThongTinDangNhap.TaiKhoanID = 0;
                ThongTinDangNhap.TenDangNhap = null;
                ThongTinDangNhap.Quyen = null;
                ThongTinDangNhap.TenHienThi = null;

                this.Text = "Hệ thống Quản lý Điểm THPT (Chưa đăng nhập)";

                // Reset lại Menu về trạng thái ban đầu
                PhanQuyenUI();
                MessageBox.Show("Đã đăng xuất thành công!", "Thông báo");
            }
        }

        // ====================================================================
        // SỰ KIỆN QUẢN LÝ (Chỗ này có logic thay đổi Form con)
        // ====================================================================

        private void mnuHocSinh_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;

            if (ThongTinDangNhap.Quyen == "Admin" || ThongTinDangNhap.Quyen == "GiaoVien")
            {
                OpenChildForm(new frmQuanLyHocSinh());
            }
            else if (ThongTinDangNhap.Quyen == "HocSinh")
            {
                // SỬA TẠI ĐÂY: Dùng OwnerID thay vì TaiKhoanID
                // Ép kiểu về int (vì OwnerID là int?)
                int idThucTe = ThongTinDangNhap.OwnerID ?? 0;
                OpenChildForm(new frmThongTinChiTiet(idThucTe));
            }
        }

        private void mnuGiaoVien_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;
            // Nút này đã bị ẩn với GV và HS ở hàm PhanQuyenUI nên chỉ Admin mới vào đây
            OpenChildForm(new frmQuanLyGiaoVien());
        }

        private void mnuQuanLyDiem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;
            OpenChildForm(new FrmQuanLyDiem());
        }

        private void mnuTKB_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;
            OpenChildForm(new frmTKB());
        }

        private void mnuLSHD_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;
            OpenChildForm(new frmLSHD());
        }

        private void mnuDoiMK_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap()) return;
            frmDoiMatKhau frmDMK = new frmDoiMatKhau();
            frmDMK.StartPosition = FormStartPosition.CenterScreen;
            frmDMK.ShowDialog(this);
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Application.Exit();
        }

        private void frmTrangChu_Load_1(object sender, EventArgs e)
        {
            pnContent.AutoScroll = false;
            // Ban đầu chưa đăng nhập thì ẩn các menu nhạy cảm
            ThongTinDangNhap.Quyen = "Guest";
            PhanQuyenUI();
        }
    }
}