using Microsoft.EntityFrameworkCore;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTHPT
{
    public partial class frmThongTinChiTiet : Form
    {
        private int _maHS;
        private bool isLoaded = false;

        // Lớp này dùng để ánh xạ dữ liệu lên DataGridView theo hàng ngang
        public class ChiTietDiem
        {
            public double? Toan { get; set; }
            public double? VatLy { get; set; }
            public double? Hoa { get; set; }
            public double? SinhHoc { get; set; }
            public double? LichSu { get; set; }
            public double? DiaLy { get; set; }
            public double? TiengAnh { get; set; }
            public double? GDCD { get; set; }
            public double? TinHoc { get; set; }
            public double? NguVan { get; set; }
            public double? TheDuc { get; set; }
            public double? ANQP { get; set; }
            public double? DiemTrungBinh { get; set; }
        }

        public frmThongTinChiTiet(int maHS)
        {
            InitializeComponent();
            this._maHS = maHS;
        }

        private async void frmThongTinChiTiet_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.AutoGenerateColumns = false;
                KhoaCacOTextBox();

                // Chạy song song để tiết kiệm thời gian
                await Task.WhenAll(TaiThongTinCaNhan(), NapDanhSachHocKy());

                isLoaded = true;
                // Mặc định tải điểm Cả năm (ID = 0)
                await TaiBangDiem(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khởi tạo form thất bại: " + ex.Message);
            }
        }

        private void KhoaCacOTextBox()
        {
            // Tự động tìm tất cả TextBox trong Form để khóa lại, tránh học sinh tự sửa thông tin
            foreach (Control c in this.Controls)
            {
                if (c is Panel || c is GroupBox)
                {
                    foreach (Control child in c.Controls)
                        if (child is TextBox txt) txt.ReadOnly = true;
                }
                else if (c is TextBox txt) txt.ReadOnly = true;
            }
        }

        private async Task TaiThongTinCaNhan()
        {
            using (var db = new QLDiemContext())
            {
                var hs = await db.HocSinh
                    .Include(x => x.LopHoc)
                    .Include(x => x.PhuHuynh)
                    .FirstOrDefaultAsync(x => x.ID == _maHS);

                if (hs != null)
                {
                    txtLop.Text = hs.LopHoc?.TenLop ?? "N/A";
                    txtMAHS.Text = hs.MaHocSinh;
                    txtHoTenHS.Text = hs.HoTen;
                    txtGioiTinh.Text = hs.GioiTinh == true ? "Nam" : "Nữ";
                    txtDiaChi.Text = hs.DiaChi;
                    txtNgaySinh.Text = hs.NgaySinh.ToString("dd/MM/yyyy");

                    if (hs.PhuHuynh != null)
                    {
                        txtTenCha.Text = hs.PhuHuynh.HoTenCha;
                        txtSDTCha.Text = hs.PhuHuynh.SDTCha;
                        txtNgheNghiepCha.Text = hs.PhuHuynh.NgheNghiepCha;
                        txtTenMe.Text = hs.PhuHuynh.HoTenMe;
                        txtSDTMe.Text = hs.PhuHuynh.SDTMe;
                        txtNgheNghiepMe.Text = hs.PhuHuynh.NgheNghiepMe;
                    }
                }
            }
        }

        private async Task NapDanhSachHocKy()
        {
            using (var db = new QLDiemContext())
            {
                var dsHK = await db.HocKy.AsNoTracking().ToListAsync();
                // Chèn thêm mục "Cả năm" vào đầu danh sách
                dsHK.Insert(0, new HocKy { ID = 0, TenHocKy = "Cả năm" });

                cboHocKy.DataSource = dsHK;
                cboHocKy.DisplayMember = "TenHocKy";
                cboHocKy.ValueMember = "ID";
            }
        }

        private async void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cboHocKy.SelectedValue != null && int.TryParse(cboHocKy.SelectedValue.ToString(), out int idHocKy))
            {
                await TaiBangDiem(idHocKy);
            }
        }

        private async Task TaiBangDiem(int idHKChon)
        {
            try
            {
                using (var db = new QLDiemContext())
                {
                    // Lấy dữ liệu từ View đã tính toán sẵn trong SQL
                    var dsDiemRaw = await db.vw_DiemTrungBinhMons.AsNoTracking()
                        .Where(d => d.HocSinhID == _maHS)
                        .ToListAsync();

                    // Nhóm dữ liệu theo tên môn để dễ truy xuất
                    var diemTheoMon = dsDiemRaw.ToLookup(x => x.TenMon);

                    double? LayDiemMon(string tenMon)
                    {
                        var diemCacKy = diemTheoMon[tenMon];
                        if (idHKChon == 0) // Tính điểm Cả năm
                        {
                            var hk1 = diemCacKy.FirstOrDefault(x => x.HocKyID == 1)?.DiemTrungBinh;
                            var hk2 = diemCacKy.FirstOrDefault(x => x.HocKyID == 2)?.DiemTrungBinh;

                            if (hk1.HasValue && hk2.HasValue)
                                return Math.Round((hk1.Value + hk2.Value * 2) / 3, 1); // Công thức HK2 hệ số 2

                            return hk1 ?? hk2; // Nếu thiếu 1 kỳ thì lấy kỳ còn lại
                        }
                        return diemCacKy.FirstOrDefault(x => x.HocKyID == idHKChon)?.DiemTrungBinh;
                    }

                    var ketQua = new ChiTietDiem
                    {
                        Toan = LayDiemMon("Toán học"),
                        VatLy = LayDiemMon("Vật lý"),
                        Hoa = LayDiemMon("Hóa học"),
                        SinhHoc = LayDiemMon("Sinh học"),
                        LichSu = LayDiemMon("Lịch sử"),
                        DiaLy = LayDiemMon("Địa lý"),
                        TiengAnh = LayDiemMon("Tiếng Anh"),
                        GDCD = LayDiemMon("Giáo dục công dân"),
                        TinHoc = LayDiemMon("Tin học"),
                        NguVan = LayDiemMon("Ngữ văn"),
                        TheDuc = LayDiemMon("Giáo dục thể chất"),
                        ANQP = LayDiemMon("Giáo dục QP-AN")
                    };

                    // Tính trung bình cộng tất cả các môn có điểm
                    var listDiem = new List<double?> {
                        ketQua.Toan, ketQua.VatLy, ketQua.Hoa, ketQua.SinhHoc, ketQua.LichSu,
                        ketQua.DiaLy, ketQua.TiengAnh, ketQua.GDCD, ketQua.TinHoc, ketQua.NguVan
                    }.Where(d => d.HasValue).Select(d => d.Value).ToList();

                    ketQua.DiemTrungBinh = listDiem.Any() ? Math.Round(listDiem.Average(), 1) : (double?)null;

                    dataGridView1.DataSource = new List<ChiTietDiem> { ketQua };

                    // Cập nhật các ô tổng kết
                    if (ketQua.DiemTrungBinh.HasValue)
                    {
                        txtTBCN.Text = ketQua.DiemTrungBinh.Value.ToString("0.0");
                        txtHocLuc.Text = XepLoaiHocLuc(ketQua.DiemTrungBinh.Value);
                    }
                    else
                    {
                        txtTBCN.Text = "N/A";
                        txtHocLuc.Text = "---";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hiển thị bảng điểm: " + ex.Message); }
        }

        private string XepLoaiHocLuc(double dtb)
        {
            if (dtb >= 8.0) return "Giỏi";
            if (dtb >= 6.5) return "Khá";
            if (dtb >= 5.0) return "Trung bình";
            if (dtb >= 3.5) return "Yếu";
            return "Kém";
        }

        private void btnQuaylai_Click(object sender, EventArgs e) => this.Close();
    }
}