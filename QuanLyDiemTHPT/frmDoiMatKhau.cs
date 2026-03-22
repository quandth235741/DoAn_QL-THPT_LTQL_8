using QuanLyDiemTHPT.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmDoiMatKhau : Form
    {
        QLDiemContext db = new QLDiemContext();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhauCu = txtMKCu.Text.Trim();
            string matKhauMoi = txtMKMoi.Text.Trim();
            string xacNhanMatKhau = txtNhapLaiMK.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhauCu) ||
                string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Kiểm tra tài khoản
            var taiKhoan = db.TaiKhoan.FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhauCu);

            if (taiKhoan == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu cũ không chính xác!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    // 2. Cập nhật mật khẩu mới
                    taiKhoan.MatKhau = matKhauMoi;

                    // 3. GHI LOG HOẠT ĐỘNG (Đẩy dữ liệu qua bảng LichSuHoatDong)
                    // Sử dụng hàm LuuLichSu đã có trong lớp Session của bạn
                    Session.LuuLichSu(db, "Đổi mật khẩu", "Tài khoản", $"Người dùng {tenDangNhap} đã thay đổi mật khẩu hệ thống.");

                    // 4. Lưu thay đổi xuống Database
                    db.SaveChanges();

                    MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}