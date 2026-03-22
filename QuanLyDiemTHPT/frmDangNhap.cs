using QuanLyDiemTHPT.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmDangNhap : Form
    {
        QLDiemContext db = new QLDiemContext();

        // 1. LỚP LƯU TRỮ THÔNG TIN ĐĂNG NHẬP (Dùng xuyên suốt ứng dụng)
        public static class ThongTinDangNhap
        {
            public static int TaiKhoanID { get; set; }
            public static string TenDangNhap { get; set; }
            public static string Quyen { get; set; }        // Admin, GiaoVien, HocSinh
            public static string TenHienThi { get; set; }
            public static int? OwnerID { get; set; }        // ID thực tế của GV hoặc HS trong DB
        }

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Truy vấn tài khoản
            var taiKhoanDB = db.TaiKhoan.FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhau);

            if (taiKhoanDB != null)
            {
                // A. LƯU THÔNG TIN VÀO CLASS STATIC
                ThongTinDangNhap.TaiKhoanID = taiKhoanDB.ID;
                ThongTinDangNhap.TenDangNhap = taiKhoanDB.TenDangNhap;
                ThongTinDangNhap.Quyen = taiKhoanDB.LoaiTaiKhoan?.Trim();
                ThongTinDangNhap.OwnerID = taiKhoanDB.OwnerID; // Rất quan trọng để lọc dữ liệu

                // B. XỬ LÝ TÊN HIỂN THỊ VÀ KIỂM TRA QUYỀN
                string tenThat = taiKhoanDB.TenDangNhap;

                if (taiKhoanDB.OwnerID != null)
                {
                    if (ThongTinDangNhap.Quyen == "HocSinh")
                    {
                        var hs = db.HocSinh.FirstOrDefault(h => h.ID == taiKhoanDB.OwnerID);
                        if (hs != null) tenThat = hs.HoTen;
                    }
                    else if (ThongTinDangNhap.Quyen == "GiaoVien")
                    {
                        var gv = db.GiaoVien.FirstOrDefault(g => g.ID == taiKhoanDB.OwnerID);
                        if (gv != null) tenThat = gv.HoTen;
                    }
                }
                ThongTinDangNhap.TenHienThi = tenThat;

                // C. GHI LOG VÀ QUẢN LÝ SESSION
                Session.TaiKhoanHienTai = taiKhoanDB;
                Session.LuuLichSu(db, "Đăng nhập", "Hệ thống", $"Người dùng {tenThat} ({tenDangNhap}) đã vào hệ thống.");

                // D. THÔNG BÁO THÀNH CÔNG
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llDoiMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau();
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}