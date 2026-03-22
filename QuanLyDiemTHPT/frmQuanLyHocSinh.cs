using Microsoft.EntityFrameworkCore;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmQuanLyHocSinh : Form
    {
        int flag = 0; // 0-Chờ, 1-Thêm, 2-Sửa
        bool isFormLoaded = false; // Cờ kiểm soát để tránh lỗi khi nạp danh mục

        public class HocSinhHienThi
        {
            public int ID { get; set; }
            public string MaHS { get; set; } // Hiển thị MaHocSinh từ DB
            public string HoTen { get; set; }
            public string TenLop { get; set; }
            public bool? GioiTinh { get; set; }
            public string GioiTinhStr => GioiTinh == true ? "Nam" : "Nữ";
            public string DiaChi { get; set; }
            public DateTime NgaySinh { get; set; }
            public string NgaySinhStr => NgaySinh.ToString("dd/MM/yyyy");
        }

        public frmQuanLyHocSinh()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
        }

        private async void frmQuanLyHocSinh_Load(object sender, EventArgs e)
        {
            try
            {
                cboGioiTinh.Items.Clear();
                cboGioiTinh.Items.Add("Nam");
                cboGioiTinh.Items.Add("Nữ");

                using (var db = new QLDiemContext())
                {
                    // Lấy danh sách lớp từ DB
                    var queryLop = db.LopHoc.AsNoTracking().AsQueryable();

                    // --- PHÂN QUYỀN NẠP COMBOBOX ---
                    if (frmDangNhap.ThongTinDangNhap.Quyen == "GiaoVien")
                    {
                        int gvId = frmDangNhap.ThongTinDangNhap.OwnerID ?? 0;
                        queryLop = queryLop.Where(l => l.GiaoVienCN_ID == gvId);
                    }

                    var dsLop = await queryLop.ToListAsync();

                    // Nạp cho ComboBox nhập liệu (cboLop)
                    cboLop.DataSource = dsLop.ToList();
                    cboLop.DisplayMember = "TenLop";
                    cboLop.ValueMember = "ID";

                    // Nạp cho ComboBox lọc (cboDSLop)
                    var dsLopLoc = dsLop.ToList();
                    // Chỉ Admin mới có quyền xem "Tất cả" các lớp
                    if (frmDangNhap.ThongTinDangNhap.Quyen == "Admin")
                    {
                        dsLopLoc.Insert(0, new LopHoc { ID = 0, TenLop = "Tất cả" });
                    }

                    cboDSLop.DataSource = dsLopLoc;
                    cboDSLop.DisplayMember = "TenLop";
                    cboDSLop.ValueMember = "ID";
                }

                // Nếu là GV và chỉ có 1 lớp chủ nhiệm, khóa luôn ComboBox lọc để họ không chọn nhầm
                if (frmDangNhap.ThongTinDangNhap.Quyen == "GiaoVien")
                {
                    cboDSLop.Enabled = false;
                }

                isFormLoaded = true;
                await TaiDuLieuHocSinh();
                ChoPhepNhap(false);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khởi tạo: " + ex.Message); }
        }

        // --- HÀM TỰ ĐỘNG SINH MÃ TĂNG DẦN (HS01, HS02...) ---
        private async Task<string> SinhMaTuDong()
        {
            using (var db = new QLDiemContext())
            {
                var danhSachMa = await db.HocSinh.Select(h => h.MaHocSinh).ToListAsync();
                int maxNumber = 0;
                foreach (var ma in danhSachMa)
                {
                    if (!string.IsNullOrEmpty(ma) && ma.StartsWith("HS"))
                    {
                        if (int.TryParse(ma.Substring(2), out int number))
                            if (number > maxNumber) maxNumber = number;
                    }
                }
                return $"HS{(maxNumber + 1):D2}";
            }
        }

        private async Task TaiDuLieuHocSinh()
        {
            if (!isFormLoaded) return;

            try
            {
                using (var db = new QLDiemContext())
                {
                    var query = db.HocSinh.Include(h => h.LopHoc).AsNoTracking().AsQueryable();

                    // --- PHÂN QUYỀN TRUY VẤN DỮ LIỆU ---
                    if (frmDangNhap.ThongTinDangNhap.Quyen == "GiaoVien")
                    {
                        int gvId = frmDangNhap.ThongTinDangNhap.OwnerID ?? 0;
                        // Chỉ lấy học sinh thuộc lớp mà giáo viên này đang chủ nhiệm
                        query = query.Where(h => h.LopHoc.GiaoVienCN_ID == gvId);
                    }
                    else // Quyền Admin
                    {
                        if (cboDSLop.SelectedValue != null)
                        {
                            int idLopChon = Convert.ToInt32(cboDSLop.SelectedValue);
                            if (idLopChon > 0) query = query.Where(h => h.LopHocID == idLopChon);
                        }
                    }

                    // Lọc theo từ khóa tìm kiếm (họ tên hoặc mã HS)
                    string tuKhoa = txtTimKiem.Text.Trim();
                    if (!string.IsNullOrEmpty(tuKhoa))
                        query = query.Where(h => h.HoTen.Contains(tuKhoa) || h.MaHocSinh.Contains(tuKhoa));

                    var dsHocSinh = await query.Select(h => new HocSinhHienThi
                    {
                        ID = h.ID,
                        MaHS = h.MaHocSinh,
                        HoTen = h.HoTen,
                        TenLop = h.LopHoc.TenLop,
                        GioiTinh = h.GioiTinh,
                        DiaChi = h.DiaChi,
                        NgaySinh = h.NgaySinh
                    }).ToListAsync();

                    dataGridView1.DataSource = dsHocSinh;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private async void HienThiDuLieuDongDangChon()
        {
            if (dataGridView1.CurrentRow != null)
            {
                var hsView = dataGridView1.CurrentRow.DataBoundItem as HocSinhHienThi;
                if (hsView != null)
                {
                    using (var db = new QLDiemContext())
                    {
                        var hs = await db.HocSinh
                            .Include(x => x.PhuHuynh)
                            .Include(x => x.LopHoc)
                            .FirstOrDefaultAsync(x => x.ID == hsView.ID);

                        if (hs != null)
                        {
                            txtMAHS.Text = hs.MaHocSinh;
                            txtHoTenHS.Text = hs.HoTen;
                            txtDiaChi.Text = hs.DiaChi;
                            txtNgaySinh.Text = hs.NgaySinh.ToString("dd/MM/yyyy");

                            // Gán giá trị cho ComboBox Giới tính và Lớp
                            cboGioiTinh.Text = hs.GioiTinh == true ? "Nam" : "Nữ";
                            cboLop.SelectedValue = hs.LopHocID;

                            if (hs.PhuHuynh != null)
                            {
                                txtTenCha.Text = hs.PhuHuynh.HoTenCha;
                                txtSDTCha.Text = hs.PhuHuynh.SDTCha;
                                txtNgheNghiepCha.Text = hs.PhuHuynh.NgheNghiepCha;
                                txtTenMe.Text = hs.PhuHuynh.HoTenMe;
                                txtSDTMe.Text = hs.PhuHuynh.SDTMe;
                                txtNgheNghiepMe.Text = hs.PhuHuynh.NgheNghiepMe;
                            }
                            else { XoaTrangPhuHuynh(); }
                        }
                    }
                }
            }
        }

        private void ChoPhepNhap(bool allow)
        {
            // HIỆU ỨNG MỜ/SÁNG: Đổi màu nền cho ô Mã HS
            Color mauNen = allow ? Color.White : Color.FromArgb(240, 240, 240);
            txtMAHS.BackColor = mauNen;

            // Bật/tắt các ô nhập liệu khác
            txtHoTenHS.Enabled = txtDiaChi.Enabled = txtNgaySinh.Enabled = allow;

            // Các ComboBox khi Enabled = false sẽ tự động chuyển sang màu xám mờ
            cboLop.Enabled = allow;
            cboGioiTinh.Enabled = allow;

            txtTenCha.Enabled = txtSDTCha.Enabled = txtNgheNghiepCha.Enabled =
            txtTenMe.Enabled = txtSDTMe.Enabled = txtNgheNghiepMe.Enabled = allow;

            btnLuu.Enabled = btnHuy.Enabled = allow;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = !allow;
        }

        private void XoaTrangCacO()
        {
            txtMAHS.Clear();
            txtHoTenHS.Clear();
            txtDiaChi.Clear();
            txtNgaySinh.Clear();

            // Đưa ComboBox về trạng thái trống
            cboLop.SelectedIndex = -1;
            cboGioiTinh.SelectedIndex = -1;

            XoaTrangPhuHuynh();
        }

        private void XoaTrangPhuHuynh()
        {
            txtTenCha.Clear(); txtSDTCha.Clear(); txtNgheNghiepCha.Clear();
            txtTenMe.Clear(); txtSDTMe.Clear(); txtNgheNghiepMe.Clear();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            flag = 1;
            ChoPhepNhap(true);
            XoaTrangCacO();
            // Tự động điền mã mới
            txtMAHS.Text = await SinhMaTuDong();
            txtHoTenHS.Focus();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn Lớp và Giới tính chưa
                if (cboLop.SelectedValue == null || string.IsNullOrEmpty(cboGioiTinh.Text))
                {
                    MessageBox.Show("Vui lòng chọn Lớp và Giới tính hợp lệ!", "Cảnh báo");
                    return;
                }

                using (var db = new QLDiemContext())
                {
                    HocSinh hs;
                    if (flag == 1)
                    {
                        hs = new HocSinh();
                        db.HocSinh.Add(hs);
                    }
                    else
                    {
                        var hsView = dataGridView1.CurrentRow.DataBoundItem as HocSinhHienThi;
                        hs = await db.HocSinh.Include(x => x.PhuHuynh).FirstOrDefaultAsync(x => x.ID == hsView.ID);
                    }

                    hs.MaHocSinh = txtMAHS.Text.Trim();
                    hs.HoTen = txtHoTenHS.Text.Trim();
                    hs.DiaChi = txtDiaChi.Text.Trim();
                    hs.NgaySinh = DateTime.ParseExact(txtNgaySinh.Text, "dd/MM/yyyy", null);

                    // Lấy giá trị từ ComboBox nhập liệu
                    hs.GioiTinh = (cboGioiTinh.Text.Trim() == "Nam");
                    hs.LopHocID = (int)cboLop.SelectedValue;

                    if (hs.PhuHuynh == null) hs.PhuHuynh = new PhuHuynh();
                    hs.PhuHuynh.HoTenCha = txtTenCha.Text; hs.PhuHuynh.SDTCha = txtSDTCha.Text;
                    hs.PhuHuynh.HoTenMe = txtTenMe.Text; hs.PhuHuynh.SDTMe = txtSDTMe.Text;
                    hs.PhuHuynh.NgheNghiepCha = txtNgheNghiepCha.Text;
                    hs.PhuHuynh.NgheNghiepMe = txtNgheNghiepMe.Text;

                    await db.SaveChangesAsync();
                    MessageBox.Show("Lưu thành công!");
                    flag = 0;
                    ChoPhepNhap(false);
                    await TaiDuLieuHocSinh();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                HienThiDuLieuDongDangChon();
                if (flag == 0) ChoPhepNhap(false);
            }
        }

        private async void cboDSLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            await TaiDuLieuHocSinh();
        }

        private async void btnTimKiem_Click(object sender, EventArgs e) => await TaiDuLieuHocSinh();
        private void btnSua_Click(object sender, EventArgs e) { if (dataGridView1.CurrentRow == null) return; flag = 2; ChoPhepNhap(true); }
        private void btnHuy_Click(object sender, EventArgs e) { flag = 0; ChoPhepNhap(false); HienThiDuLieuDongDangChon(); }
        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
        private async void btnTaiLai_Click(object sender, EventArgs e) => await TaiDuLieuHocSinh();

        private void btnThongTinChiTiet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var hsView = dataGridView1.CurrentRow.DataBoundItem as HocSinhHienThi;
                frmThongTinChiTiet frm = new frmThongTinChiTiet(hsView.ID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một học sinh từ danh sách để xem chi tiết!", "Thông báo");
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn học sinh cần xóa!", "Thông báo");
                return;
            }

            var hsView = dataGridView1.CurrentRow.DataBoundItem as HocSinhHienThi;
            var result = MessageBox.Show($"Xác nhận xóa học sinh {hsView.HoTen} ({hsView.MaHS})?\nDữ liệu này không thể khôi phục!", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new QLDiemContext())
                    {
                        var item = await db.HocSinh.FindAsync(hsView.ID);
                        if (item != null)
                        {
                            db.HocSinh.Remove(item);
                            await db.SaveChangesAsync();
                            MessageBox.Show("Đã xóa học sinh thành công!", "Thông báo");
                            await TaiDuLieuHocSinh();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không thể xóa: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

      
    }
}