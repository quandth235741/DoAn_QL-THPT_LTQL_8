using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyDiemTHPT.Data;

namespace QuanLyDiemTHPT
{
    public partial class frmBangDiemChiTiet : Form
    {
        // 1. KHAI BÁO BIẾN DÙNG CHUNG
        QLDiemContext db = new QLDiemContext();
        public int idHocSinhHienTai;
        public string HoTenHocSinh;
        bool isEditing = false;

        string chuyênMônGV = "";

        public frmBangDiemChiTiet()
        {
            InitializeComponent();
            txtDiemMieng.TextChanged += TinhDiemNhanh;
            txtKT15p.TextChanged += TinhDiemNhanh;
            txtKT45p.TextChanged += TinhDiemNhanh;
            txtCuoiKy.TextChanged += TinhDiemNhanh;
        }

        private void frmBangDiemChiTiet_Load(object sender, EventArgs e)
        {
            dgvBangDiem.AutoGenerateColumns = false;
            txtHoTen.Text = HoTenHocSinh;
            txtTBC.ReadOnly = true;

            // --- LẤY CHUYÊN MÔN CỦA GIÁO VIÊN ĐANG ĐĂNG NHẬP ---
            if (frmDangNhap.ThongTinDangNhap.Quyen == "GiaoVien")
            {
                int gvId = frmDangNhap.ThongTinDangNhap.OwnerID ?? 0;
                var gv = db.GiaoVien.FirstOrDefault(x => x.ID == gvId);
                if (gv != null)
                {
                    chuyênMônGV = gv.ChuyenMon;
                }
            }

            LoadComboBox();
            SetControlState(false);
            LoadDuLieu();
        }

        // --- HÀM LOAD DỮ LIỆU (Giữ nguyên logic lọc môn học của bạn) ---
        private void LoadDuLieu()
        {
            if (idHocSinhHienTai == 0 || cboHocKy.SelectedValue == null) return;
            int idHKChon = (int)cboHocKy.SelectedValue;

            db = new QLDiemContext();
            var queryMon = db.MonHoc.AsQueryable();

            if (frmDangNhap.ThongTinDangNhap.Quyen == "GiaoVien")
            {
                queryMon = queryMon.Where(m => m.TenMon == chuyênMônGV);
            }

            var tatCaMon = queryMon.ToList();
            var diemHS = db.Diem.Where(d => d.HocSinhID == idHocSinhHienTai && d.HocKyID == idHKChon).ToList();

            var result = tatCaMon.Select(mh =>
            {
                var dMon = diemHS.Where(d => d.MonHocID == mh.ID).ToList();
                double? m = dMon.FirstOrDefault(x => x.LoaiDiemID == 1)?.GiaTri;
                double? d15 = dMon.FirstOrDefault(x => x.LoaiDiemID == 2)?.GiaTri;
                double? d45 = dMon.FirstOrDefault(x => x.LoaiDiemID == 3)?.GiaTri;
                double? ck = dMon.FirstOrDefault(x => x.LoaiDiemID == 4)?.GiaTri;

                double? tbc = (m.HasValue && d15.HasValue && d45.HasValue && ck.HasValue)
                              ? Math.Round((m.Value + d15.Value + d45.Value * 2 + ck.Value * 3) / 7, 1)
                              : (double?)null;

                return new { MonHocID = mh.ID, TenMon = mh.TenMon, DiemMieng = m, Diem15p = d15, Diem45p = d45, DiemCuoiKy = ck, DiemTB = tbc };
            }).ToList();

            dgvBangDiem.DataSource = result;

            if (result.Count == 1) DoDuLieuVaoTextBox(0);
        }

        private void DoDuLieuVaoTextBox(int rowIndex)
        {
            if (dgvBangDiem.Rows.Count > rowIndex)
            {
                var row = dgvBangDiem.Rows[rowIndex];
                cboMonHoc.Text = row.Cells["TenMon"].Value?.ToString();
                txtDiemMieng.Text = row.Cells["DiemMieng"].Value?.ToString();
                txtKT15p.Text = row.Cells["Diem15p"].Value?.ToString();
                txtKT45p.Text = row.Cells["Diem45p"].Value?.ToString();
                txtCuoiKy.Text = row.Cells["DiemCuoiKy"].Value?.ToString();
                txtTBC.Text = row.Cells["DiemTB"].Value?.ToString();

                if (row.Cells["MonHocID"].Value != null)
                    cboMonHoc.SelectedValue = row.Cells["MonHocID"].Value;
            }
        }

        private void LoadComboBox()
        {
            cboHocKy.DisplayMember = "TenHocKy";
            cboHocKy.ValueMember = "ID";
            cboHocKy.DataSource = db.HocKy.ToList();

            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "ID";
            cboMonHoc.DataSource = db.MonHoc.ToList();
        }

        private void SetControlState(bool editing)
        {
            isEditing = editing;
            string quyen = frmDangNhap.ThongTinDangNhap.Quyen;

            if (quyen == "HocSinh")
            {
                btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
                editing = false;
            }
            else
            {
                btnLuu.Enabled = editing;
                btnHuy.Enabled = editing;
                btnThem.Enabled = !editing;
                btnSua.Enabled = !editing;
                btnXoa.Enabled = !editing;
            }

            cboMonHoc.Enabled = (quyen == "Admin" && editing);
            txtDiemMieng.ReadOnly = !editing;
            txtKT15p.ReadOnly = !editing;
            txtKT45p.ReadOnly = !editing;
            txtCuoiKy.ReadOnly = !editing;
        }

        private void dgvBangDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isEditing) DoDuLieuVaoTextBox(e.RowIndex);
        }

        private void TinhDiemNhanh(object sender, EventArgs e)
        {
            if (!isEditing) return;
            double.TryParse(txtDiemMieng.Text, out double m);
            double.TryParse(txtKT15p.Text, out double d15);
            double.TryParse(txtKT45p.Text, out double d45);
            double.TryParse(txtCuoiKy.Text, out double ck);

            if (!string.IsNullOrEmpty(txtDiemMieng.Text) && !string.IsNullOrEmpty(txtKT15p.Text) &&
                !string.IsNullOrEmpty(txtKT45p.Text) && !string.IsNullOrEmpty(txtCuoiKy.Text))
            {
                txtTBC.Text = Math.Round((m + d15 + d45 * 2 + ck * 3) / 7, 1).ToString();
            }
            else txtTBC.Text = "";
        }

        // --- CÁC NÚT CHỨC NĂNG ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            SetControlState(true);
            cboMonHoc.SelectedIndex = -1;
            txtDiemMieng.Clear(); txtKT15p.Clear(); txtKT45p.Clear(); txtCuoiKy.Clear(); txtTBC.Clear();
            cboMonHoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn môn học cần sửa!");
                return;
            }
            SetControlState(true);
            cboMonHoc.Enabled = false;
            txtDiemMieng.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string quyen = frmDangNhap.ThongTinDangNhap.Quyen;
                if (quyen == "HocSinh") return;

                int monId = (int)cboMonHoc.SelectedValue;
                string tenMonChon = cboMonHoc.Text;
                int hkId = (int)cboHocKy.SelectedValue;

                // KIỂM TRA CHUYÊN MÔN
                if (quyen == "GiaoVien" && tenMonChon != chuyênMônGV)
                {
                    MessageBox.Show($"Bạn chỉ có quyền nhập điểm cho môn {chuyênMônGV}!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDiemMieng.Text) || string.IsNullOrWhiteSpace(txtKT15p.Text) ||
                    string.IsNullOrWhiteSpace(txtKT45p.Text) || string.IsNullOrWhiteSpace(txtCuoiKy.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các cột điểm!");
                    return;
                }

                double[] giaTri = { double.Parse(txtDiemMieng.Text), double.Parse(txtKT15p.Text), double.Parse(txtKT45p.Text), double.Parse(txtCuoiKy.Text) };

                if (giaTri.Any(v => v < 0 || v > 10))
                {
                    MessageBox.Show("Điểm phải nằm trong khoảng từ 0 đến 10!");
                    return;
                }

                db = new QLDiemContext();
                for (int i = 1; i <= 4; i++)
                {
                    var d = db.Diem.FirstOrDefault(x => x.HocSinhID == idHocSinhHienTai && x.MonHocID == monId && x.HocKyID == hkId && x.LoaiDiemID == i);
                    if (d != null) d.GiaTri = giaTri[i - 1];
                    else
                    {
                        db.Diem.Add(new Diem { HocSinhID = idHocSinhHienTai, MonHocID = monId, HocKyID = hkId, LoaiDiemID = i, GiaTri = giaTri[i - 1], NamHocID = 2 });
                    }
                }

                Session.LuuLichSu(db, "Cập nhật điểm", "Bảng điểm", $"Cập nhật điểm môn {tenMonChon} cho HS {HoTenHocSinh}");
                db.SaveChanges();
                MessageBox.Show("Lưu bảng điểm thành công!");
                SetControlState(false);
                LoadDuLieu();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedValue == null) return;

            // THÊM PHÂN QUYỀN XÓA CHO GIÁO VIÊN
            string quyen = frmDangNhap.ThongTinDangNhap.Quyen;
            if (quyen == "GiaoVien" && cboMonHoc.Text != chuyênMônGV)
            {
                MessageBox.Show($"Bạn không có quyền xóa điểm môn {cboMonHoc.Text}!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa điểm môn này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                int monId = (int)cboMonHoc.SelectedValue;
                int hkId = (int)cboHocKy.SelectedValue;
                var diems = db.Diem.Where(x => x.HocSinhID == idHocSinhHienTai && x.MonHocID == monId && x.HocKyID == hkId).ToList();

                db.Diem.RemoveRange(diems);
                Session.LuuLichSu(db, "Xóa điểm", "Bảng điểm", $"Xóa điểm môn {cboMonHoc.Text} của HS {HoTenHocSinh}");
                db.SaveChanges();
                LoadDuLieu();
                MessageBox.Show("Đã xóa điểm!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) { SetControlState(false); LoadDuLieu(); }
        private void btnTaiLai_Click(object sender, EventArgs e) => LoadDuLieu();
        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e) => LoadDuLieu();
    }
}