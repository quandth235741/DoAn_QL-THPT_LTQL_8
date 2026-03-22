using Microsoft.EntityFrameworkCore;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
// Đảm bảo sử dụng đúng namespace của Form Đăng nhập để gọi ThongTinDangNhap
using static QuanLyDiemTHPT.frmDangNhap;

namespace QuanLyDiemTHPT
{
    public partial class FrmQuanLyDiem : Form
    {
        private bool isFormLoaded = false;

        public FrmQuanLyDiem() { InitializeComponent(); }

        public class BangDiemTongHop
        {
            public int IDHocSinh { get; set; }
            public string HoTen { get; set; }
            public string TenLop { get; set; }
            public double? Toan { get; set; }
            public double? NguVan { get; set; }
            public double? TiengAnh { get; set; }
            public double? VatLy { get; set; }
            public double? Hoa { get; set; }
            public double? SinhHoc { get; set; }
            public double? LichSu { get; set; }
            public double? DiaLy { get; set; }
            public double? GDCD { get; set; }
            public double? TinHoc { get; set; }
            public double? TheDuc { get; set; }
            public double? ANQP { get; set; }
            public double? DiemTBChung { get; set; }
        }

        private async void FrmQuanLyDiem_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.AutoGenerateColumns = false;
                txtThongKe.ReadOnly = true;

                // Cấu hình DataPropertyName cho các cột (giữ nguyên từ code gốc của bạn)
                SetupDataGridViewColumns();

                using (var db = new QLDiemContext())
                {
                    // --- PHÂN QUYỀN NẠP DANH SÁCH LỚP ---
                    var queryLop = db.LopHoc.AsNoTracking().AsQueryable();

                    if (ThongTinDangNhap.Quyen == "GiaoVien")
                    {
                        // Lấy danh sách ID các lớp mà GV này dạy dựa trên bảng TKB
                        int gvId = ThongTinDangNhap.OwnerID ?? 0;
                        var dsIdLopCuaGV = await db.ThoiKhoaBieu
                                                   .Where(t => t.GiaoVienID == gvId)
                                                   .Select(t => t.LopHocID)
                                                   .Distinct()
                                                   .ToListAsync();

                        queryLop = queryLop.Where(l => dsIdLopCuaGV.Contains(l.ID));
                    }

                    var dsLop = await queryLop.ToListAsync();

                    // Admin thì mới có tùy chọn xem "Tất cả"
                    if (ThongTinDangNhap.Quyen == "Admin")
                    {
                        dsLop.Insert(0, new LopHoc { ID = 0, TenLop = "Tất cả" });
                    }

                    cboDSLop.DataSource = dsLop;
                    cboDSLop.DisplayMember = "TenLop";
                    cboDSLop.ValueMember = "ID";

                    var dsHK = await db.HocKy.AsNoTracking().ToListAsync();
                    dsHK.Insert(0, new HocKy { ID = 0, TenHocKy = "Cả năm" });
                    cboHocKy.DataSource = dsHK;
                    cboHocKy.DisplayMember = "TenHocKy";
                    cboHocKy.ValueMember = "ID";
                }

                isFormLoaded = true;
                await LoadDuLieuDiemAsync();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khởi tạo: " + ex.Message); }
        }

        private async Task LoadDuLieuDiemAsync()
        {
            if (!isFormLoaded) return;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                int idLopChon = Convert.ToInt32(cboDSLop.SelectedValue);
                int idHKChon = Convert.ToInt32(cboHocKy.SelectedValue);
                string tuKhoa = txtTimKiem.Text.Trim().ToLower();

                using (var db = new QLDiemContext())
                {
                    db.Database.SetCommandTimeout(60);
                    var queryHS = db.HocSinh.AsNoTracking().AsQueryable();

                    // --- PHÂN QUYỀN DỮ LIỆU HỌC SINH ---
                    if (ThongTinDangNhap.Quyen == "GiaoVien")
                    {
                        int gvId = ThongTinDangNhap.OwnerID ?? 0;
                        // Chỉ lấy học sinh thuộc các lớp GV này phụ trách
                        var listLopPhuTrach = db.ThoiKhoaBieu
                                                .Where(t => t.GiaoVienID == gvId)
                                                .Select(t => t.LopHocID)
                                                .Distinct();

                        queryHS = queryHS.Where(hs => listLopPhuTrach.Contains(hs.LopHocID));
                    }

                    // Tiếp tục các bộ lọc thông thường
                    if (idLopChon != 0)
                        queryHS = queryHS.Where(x => x.LopHocID == idLopChon);

                    if (!string.IsNullOrEmpty(tuKhoa))
                        queryHS = queryHS.Where(x => x.HoTen.ToLower().Contains(tuKhoa));

                    var dsHS = await queryHS.Select(hs => new { hs.ID, hs.HoTen, hs.LopHoc.TenLop }).ToListAsync();
                    var listID = dsHS.Select(x => x.ID).ToList();

                    // Truy vấn điểm từ View (vw_DiemTrungBinhMons)
                    var dsDiemRaw = await db.vw_DiemTrungBinhMons.AsNoTracking()
                                           .Where(d => listID.Contains(d.HocSinhID))
                                           .Where(d => idHKChon == 0 || d.HocKyID == idHKChon)
                                           .ToListAsync();

                    var lookupDiem = dsDiemRaw.ToLookup(d => d.HocSinhID);

                    var result = await Task.Run(() => dsHS.Select(hs =>
                    {
                        var dHS = lookupDiem[hs.ID].ToLookup(x => x.TenMon);

                        double? GetD(string m)
                        {
                            var d = dHS[m];
                            if (idHKChon == 0) // Tính điểm cả năm
                            {
                                var h1 = d.FirstOrDefault(x => x.HocKyID == 1)?.DiemTrungBinh;
                                var h2 = d.FirstOrDefault(x => x.HocKyID == 2)?.DiemTrungBinh;
                                return (h1.HasValue && h2.HasValue) ? Math.Round((h1.Value + h2.Value * 2) / 3, 1) : (h1 ?? h2);
                            }
                            return d.FirstOrDefault()?.DiemTrungBinh;
                        }

                        return new BangDiemTongHop
                        {
                            IDHocSinh = hs.ID,
                            HoTen = hs.HoTen,
                            TenLop = hs.TenLop,
                            Toan = GetD("Toán học"),
                            NguVan = GetD("Ngữ văn"),
                            TiengAnh = GetD("Tiếng Anh"),
                            VatLy = GetD("Vật lý"),
                            Hoa = GetD("Hóa học"),
                            SinhHoc = GetD("Sinh học"),
                            LichSu = GetD("Lịch sử"),
                            DiaLy = GetD("Địa lý"),
                            GDCD = GetD("Giáo dục công dân"),
                            TinHoc = GetD("Tin học"),
                            TheDuc = GetD("Giáo dục thể chất"),
                            ANQP = GetD("Giáo dục QP-AN")
                        };
                    }).ToList());

                    // Tính điểm TB Chung (giữ nguyên logic gốc)
                    foreach (var item in result)
                    {
                        var list = new List<double?> { item.Toan, item.NguVan, item.TiengAnh, item.VatLy, item.Hoa, item.SinhHoc, item.LichSu, item.DiaLy, item.GDCD, item.TinHoc, item.TheDuc, item.ANQP };
                        var valid = list.Where(v => v.HasValue).Select(v => v.Value).ToList();
                        item.DiemTBChung = valid.Any() ? Math.Round(valid.Average(), 1) : (double?)null;
                    }

                    dataGridView1.DataSource = result;
                    ThucHienThongKe(result);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            finally { this.Cursor = Cursors.Default; }
        }

        // --- CÁC HÀM PHỤ TRỢ (GIỮ NGUYÊN TỪ CODE GỐC) ---
        private void SetupDataGridViewColumns()
        {
            try
            {
                dataGridView1.Columns["HoTen"].DataPropertyName = "HoTen";
                dataGridView1.Columns["TenLop"].DataPropertyName = "TenLop";
                dataGridView1.Columns["Toan"].DataPropertyName = "Toan";
                dataGridView1.Columns["VatLy"].DataPropertyName = "VatLy";
                dataGridView1.Columns["Hoa"].DataPropertyName = "Hoa";
                dataGridView1.Columns["SinhHoc"].DataPropertyName = "SinhHoc";
                dataGridView1.Columns["LichSu"].DataPropertyName = "LichSu";
                dataGridView1.Columns["DiaLy"].DataPropertyName = "DiaLy";
                dataGridView1.Columns["TiengAnh"].DataPropertyName = "TiengAnh";
                dataGridView1.Columns["GDCD"].DataPropertyName = "GDCD";
                dataGridView1.Columns["TinHoc"].DataPropertyName = "TinHoc";
                dataGridView1.Columns["NguVan"].DataPropertyName = "NguVan";
                dataGridView1.Columns["TheDuc"].DataPropertyName = "TheDuc";
                dataGridView1.Columns["ANQP"].DataPropertyName = "ANQP";
                dataGridView1.Columns["DiemTBChung"].DataPropertyName = "DiemTBChung";
            }
            catch { }
        }

        private void ThucHienThongKe(List<BangDiemTongHop> ds)
        {
            if (ds == null || !ds.Any()) { txtThongKe.Text = "Không có dữ liệu."; return; }
            int tongSo = ds.Count;
            int gioi = ds.Count(s => s.DiemTBChung >= 8.0);
            int kha = ds.Count(s => s.DiemTBChung >= 6.5 && s.DiemTBChung < 8.0);
            int tb = ds.Count(s => s.DiemTBChung >= 5.0 && s.DiemTBChung < 6.5);
            int yeu = ds.Count(s => s.DiemTBChung < 5.0);
            string P(int sl) => Math.Round((double)sl / tongSo * 100, 1) + "%";
            txtThongKe.Text = $"Tổng: {tongSo} | Giỏi: {gioi}({P(gioi)}) | Khá: {kha}({P(kha)}) | TB: {tb}({P(tb)}) | Yếu: {yeu}({P(yeu)})";
        }

        private async void cboDSLop_SelectedIndexChanged(object sender, EventArgs e) => await LoadDuLieuDiemAsync();
        private async void cboHocKy_SelectedIndexChanged(object sender, EventArgs e) => await LoadDuLieuDiemAsync();
        private async void txtTimKiem_TextChanged(object sender, EventArgs e) => await LoadDuLieuDiemAsync();
        private void btnBackHome_Click(object sender, EventArgs e) => this.Close();

        private async void btnBangDiemChiTiet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var selected = (BangDiemTongHop)dataGridView1.CurrentRow.DataBoundItem;
                frmBangDiemChiTiet frm = new frmBangDiemChiTiet();
                frm.idHocSinhHienTai = selected.IDHocSinh;
                frm.HoTenHocSinh = selected.HoTen;
                frm.ShowDialog();
                await LoadDuLieuDiemAsync();
            }
            else MessageBox.Show("Vui lòng chọn một học sinh!", "Thông báo");
        }
    }
}