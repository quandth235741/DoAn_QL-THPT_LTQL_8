using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using static QuanLyDiemTHPT.frmDangNhap; // Truy cập ThongTinDangNhap

namespace QuanLyDiemTHPT
{
    public partial class frmLSHD : Form
    {
        QLDiemContext db = new QLDiemContext();

        public frmLSHD()
        {
            InitializeComponent();
        }

        private void frmLSHD_Load_1(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
         
            // Tải dữ liệu trước
            SetupFilters();
            LoadDuLieu();

            // CHỐT HẠ: Phân quyền phải nằm ở DÒNG CUỐI CÙNG của hàm Load
            string quyen = ThongTinDangNhap.Quyen;
            if (quyen != "Admin")
            {
                pnbot.Visible = false;
                // Thêm dòng này để chắc chắn các nút bên trong cũng biến mất
                foreach (Control c in pnbot.Controls) c.Visible = false;
            }
        }

        private void SetupFilters()
        {
            db = new QLDiemContext();
            
            // 1. Nạp ComboBox Tài khoản
            var dsTK = db.TaiKhoan.AsNoTracking().ToList();
            dsTK.Insert(0, new TaiKhoan { ID = 0, TenDangNhap = "--- Tất cả ---" });
            cboTaiKhoan.DataSource = dsTK;
            cboTaiKhoan.DisplayMember = "TenDangNhap";
            cboTaiKhoan.ValueMember = "ID";

            // 2. KHÓA LỌC TÀI KHOẢN: Nếu là GV/HS, chỉ cho phép xem chính mình
            if (ThongTinDangNhap.Quyen != "Admin")
            {
                cboTaiKhoan.SelectedValue = ThongTinDangNhap.TaiKhoanID;
                cboTaiKhoan.Enabled = false; // Khóa lại để không "soi" người khác
            }

            // 3. Nạp Loại hành động & Đối tượng (Distinct từ DB)
            var dsHanhDong = db.LichSuHoatDong.AsNoTracking().Select(x => x.HanhDong).Distinct().ToList();
            dsHanhDong.Insert(0, "--- Tất cả ---");
            cboLoaiHanhDong.DataSource = dsHanhDong;

            var dsDoiTuong = db.LichSuHoatDong.AsNoTracking().Select(x => x.DoiTuong).Distinct().ToList();
            dsDoiTuong.Insert(0, "--- Tất cả ---");
            cboDoiTuong.DataSource = dsDoiTuong;
        }

        private void LoadDuLieu()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);

            // Truy vấn gốc theo thời gian
            var qLog = db.LichSuHoatDong.AsNoTracking().Where(ls => ls.ThoiGian >= tuNgay && ls.ThoiGian < denNgay);

            // --- PHÂN QUYỀN DỮ LIỆU ---
            if (ThongTinDangNhap.Quyen != "Admin")
            {
                // Bắt buộc chỉ lấy log của người đang đăng nhập
                qLog = qLog.Where(ls => ls.TaiKhoanID == ThongTinDangNhap.TaiKhoanID);
            }
            else
            {
                // Admin thì lọc theo ComboBox tài khoản
                if (cboTaiKhoan.SelectedIndex > 0)
                {
                    int tkId = (int)cboTaiKhoan.SelectedValue;
                    qLog = qLog.Where(ls => ls.TaiKhoanID == tkId);
                }
            }

            // Bộ lọc phụ
            if (cboLoaiHanhDong.SelectedIndex > 0) qLog = qLog.Where(ls => ls.HanhDong == cboLoaiHanhDong.Text);
            if (cboDoiTuong.SelectedIndex > 0) qLog = qLog.Where(ls => ls.DoiTuong == cboDoiTuong.Text);

            // Kết hợp thông tin tên tài khoản
            var query = from ls in qLog
                        join tk in db.TaiKhoan on ls.TaiKhoanID equals tk.ID
                        select new ViewLichSu
                        {
                            ThoiGian = ls.ThoiGian,
                            TenTaiKhoan = tk.TenDangNhap,
                            HanhDong = ls.HanhDong,
                            DoiTuong = ls.DoiTuong,
                            NoiDungChiTiet = ls.NoiDungChiTiet
                        };

            // Tìm kiếm nhanh
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(x => x.NoiDungChiTiet.ToLower().Contains(tuKhoa) || x.TenTaiKhoan.ToLower().Contains(tuKhoa));

            dataGridView1.DataSource = query.OrderByDescending(x => x.ThoiGian).ToList();
        }

        // ====================================================================
        // PHẦN QUẢN TRỊ: XÓA VÀ SAO LƯU (DÀNH CHO ADMIN)
        // ====================================================================

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (ThongTinDangNhap.Quyen != "Admin") return;

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);

            var logsToDelete = db.LichSuHoatDong.Where(ls => ls.ThoiGian >= tuNgay && ls.ThoiGian < denNgay).ToList();

            if (!logsToDelete.Any()) {
                MessageBox.Show("Không có dữ liệu trong khoảng thời gian này!");
                return;
            }

            var confirm = MessageBox.Show($"Hệ thống yêu cầu SAO LƯU trước khi xóa {logsToDelete.Count} dòng dữ liệu.\nBạn có đồng ý xuất Excel và xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var viewData = logsToDelete.Select(l => new ViewLichSu {
                    ThoiGian = l.ThoiGian,
                    TenTaiKhoan = db.TaiKhoan.Find(l.TaiKhoanID)?.TenDangNhap ?? "N/A",
                    HanhDong = l.HanhDong, DoiTuong = l.DoiTuong, NoiDungChiTiet = l.NoiDungChiTiet
                }).ToList();

                if (ExportToExcel(viewData, "Backup_LSHD_" + DateTime.Now.ToString("yyyyMMdd")))
                {
                    db.LichSuHoatDong.RemoveRange(logsToDelete);
                    Session.LuuLichSu(db, "Xóa nhật ký", "Hệ thống", $"Đã xóa {logsToDelete.Count} dòng nhật ký.");
                    db.SaveChanges();
                    MessageBox.Show("Đã sao lưu và xóa thành công!");
                    LoadDuLieu();
                }
            }
        }

        private bool ExportToExcel(List<ViewLichSu> data, string defaultName)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = defaultName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("LichSu");
                    ws.Cell(1, 1).InsertTable(data);
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    return true;
                }
            }
            return false;
        }

        // --- CÁC SỰ KIỆN TỰ ĐỘNG LỌC ---
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e) => LoadDuLieu();
        private void dtpDenNgay_ValueChanged(object sender, EventArgs e) => LoadDuLieu();
        private void cboTaiKhoan_SelectedIndexChanged(object sender, EventArgs e) => LoadDuLieu();
        private void btnTaiLai_Click(object sender, EventArgs e) => LoadDuLieu();
        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        public class ViewLichSu
        {
            public DateTime ThoiGian { get; set; }
            public string TenTaiKhoan { get; set; }
            public string HanhDong { get; set; }
            public string DoiTuong { get; set; }
            public string NoiDungChiTiet { get; set; }
        }
    }
}