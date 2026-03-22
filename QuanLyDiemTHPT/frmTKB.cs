using ClosedXML.Excel;
using QuanLyDiemTHPT.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyDiemTHPT
{
    public partial class frmTKB : Form
    {
        // Khởi tạo DB Context
        QLDiemContext db = new QLDiemContext();
        bool isThemMoi = false;
        bool isFormLoaded = false;

        // Biến nhận dữ liệu từ các Form khác (nếu có)
        public int idGiaoVienLoc = 0;
        public string tenGiaoVienLoc = "";

        public frmTKB()
        {
            InitializeComponent();
        }

        private void frmTKB_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;

            // 1. Tải các danh mục lên ComboBox
            LoadComboBoxData();

            // 2. PHÂN QUYỀN GIAO DIỆN (Sử dụng Panel của Quân)
            PhanQuyenGiaoDien();

            isFormLoaded = true;

            // 3. Tải dữ liệu TKB lần đầu
            LoadDuLieu();

            // 4. Thiết lập trạng thái ban đầu cho các nút bấm (Admin)
            SetControlState(false);
        }

        // ====================================================================
        // PHẦN 1: LOGIC PHÂN QUYỀN (Giao diện & Dữ liệu)
        // ====================================================================

        private void PhanQuyenGiaoDien()
        {
            string quyen = frmDangNhap.ThongTinDangNhap.Quyen;

            if (quyen != "Admin")
            {
                // Ẩn toàn bộ các Panel chức năng nhập liệu và nút bấm quản lý
                pnbot1.Visible = false; // Panel chứa TextBox/ComboBox nhập liệu
                pnbot2.Visible = false; // Panel chứa Thêm, Sửa, Xóa, Lưu, Hủy...

                if (quyen == "HocSinh")
                {
                    this.Text = "Thời khóa biểu lớp của tôi";
                    cboDSLop.Enabled = false; // Học sinh không được lọc lớp khác
                }
                else if (quyen == "GiaoVien")
                {
                    this.Text = "Lịch giảng dạy cá nhân";
                }
            }
            else if (idGiaoVienLoc > 0) // Trường hợp Admin xem lịch của 1 GV từ Form khác
            {
                this.Text = "Lịch dạy giáo viên: " + tenGiaoVienLoc;
                cboDSLop.Enabled = false;
            }
        }

        private void LoadDuLieu()
        {
            if (!isFormLoaded || cboHocKy.SelectedValue == null) return;

            db = new QLDiemContext(); // Làm mới Context để tránh cache dữ liệu cũ
            int idHKChon = (int)cboHocKy.SelectedValue;
            string quyen = frmDangNhap.ThongTinDangNhap.Quyen;
            int ownerId = frmDangNhap.ThongTinDangNhap.OwnerID ?? 0;

            var query = db.ThoiKhoaBieu
                .Include(t => t.LopHoc)
                .Include(t => t.MonHoc)
                .Include(t => t.GiaoVien)
                .Where(t => t.HocKyID == idHKChon)
                .AsQueryable();

            // LỌC DỮ LIỆU THEO QUYỀN
            if (quyen == "GiaoVien")
            {
                query = query.Where(t => t.GiaoVienID == ownerId);
            }
            else if (quyen == "HocSinh")
            {
                var hs = db.HocSinh.AsNoTracking().FirstOrDefault(h => h.ID == ownerId);
                if (hs != null) query = query.Where(t => t.LopHocID == hs.LopHocID);
                else { dataGridView1.DataSource = null; return; }
            }
            else // Admin
            {
                if (idGiaoVienLoc > 0) query = query.Where(t => t.GiaoVienID == idGiaoVienLoc);
                else if (cboDSLop.SelectedValue != null && int.TryParse(cboDSLop.SelectedValue.ToString(), out int lopId))
                {
                    if (lopId > 0) query = query.Where(t => t.LopHocID == lopId);
                }
            }

            var result = query.Select(t => new
            {
                t.ID,
                ThuSo = t.Thu,
                Lop = t.LopHoc.TenLop,
                Thu = "Thứ " + t.Thu,
                MonHoc = t.MonHoc.TenMon,
                GiaoVien = t.GiaoVien.HoTen,
                t.Tiet
            })
            .OrderBy(t => t.ThuSo).ThenBy(t => t.Tiet).ToList();

            dataGridView1.DataSource = result;
            if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].Visible = false;
            if (dataGridView1.Columns["ThuSo"] != null) dataGridView1.Columns["ThuSo"].Visible = false;
        }

        // ====================================================================
        // PHẦN 2: QUẢN TRỊ DỮ LIỆU (Dành cho Admin)
        // ====================================================================

        private void SetControlState(bool editing)
        {
            if (frmDangNhap.ThongTinDangNhap.Quyen != "Admin") return;

            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = !editing;
            btnLuu.Enabled = btnHuy.Enabled = editing;

            // Khóa/Mở toàn bộ Panel nhập liệu
            pnbot1.Enabled = editing;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtThu.Text) || cboLop.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (isThemMoi)
                {
                    db.ThoiKhoaBieu.Add(new ThoiKhoaBieu
                    {
                        LopHocID = (int)cboLop.SelectedValue,
                        MonHocID = (int)cboMonHoc.SelectedValue,
                        GiaoVienID = (int)cboGiaoVien.SelectedValue,
                        HocKyID = (int)cboHocKy.SelectedValue,
                        Thu = int.Parse(txtThu.Text),
                        Tiet = int.Parse(txtTiet.Text),
                        NamHocID = 1 // Giả định năm học hiện tại
                    });
                }
                else
                {
                    if (dataGridView1.CurrentRow == null) return;
                    int id = (int)dataGridView1.CurrentRow.Cells["ID"].Value;
                    var item = db.ThoiKhoaBieu.Find(id);
                    if (item != null)
                    {
                        item.LopHocID = (int)cboLop.SelectedValue;
                        item.MonHocID = (int)cboMonHoc.SelectedValue;
                        item.GiaoVienID = (int)cboGiaoVien.SelectedValue;
                        item.Thu = int.Parse(txtThu.Text);
                        item.Tiet = int.Parse(txtTiet.Text);
                    }
                }
                db.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                LoadDuLieu();
                SetControlState(false);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && frmDangNhap.ThongTinDangNhap.Quyen == "Admin" && !btnLuu.Enabled)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                txtThu.Text = row.Cells["Thu"].Value?.ToString().Replace("Thứ ", "");
                cboLop.Text = row.Cells["Lop"].Value?.ToString();
                cboMonHoc.Text = row.Cells["MonHoc"].Value?.ToString();
                txtTiet.Text = row.Cells["Tiet"].Value?.ToString();
                cboGiaoVien.Text = row.Cells["GiaoVien"].Value?.ToString();
            }
        }

        // ====================================================================
        // PHẦN 3: EXCEL (Xuất/Nhập)
        // ====================================================================

        private void btnXuatExcel_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "ThoiKhoaBieu.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("TKB");
                    string[] headers = { "Thứ", "Lớp", "Môn học", "Tiết", "Giáo viên" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cell(1, i + 1).Value = headers[i];
                        ws.Cell(1, i + 1).Style.Font.Bold = true;
                    }

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        ws.Cell(i + 2, 1).Value = dataGridView1.Rows[i].Cells["Thu"].Value?.ToString();
                        ws.Cell(i + 2, 2).Value = dataGridView1.Rows[i].Cells["Lop"].Value?.ToString();
                        ws.Cell(i + 2, 3).Value = dataGridView1.Rows[i].Cells["MonHoc"].Value?.ToString();
                        ws.Cell(i + 2, 4).Value = dataGridView1.Rows[i].Cells["Tiet"].Value?.ToString();
                        ws.Cell(i + 2, 5).Value = dataGridView1.Rows[i].Cells["GiaoVien"].Value?.ToString();
                    }
                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất file thành công!");
                }
            }
        }

        // ====================================================================
        // PHẦN CUỐI: CÁC TIỆN ÍCH
        // ====================================================================

        private void LoadComboBoxData()
        {
            var dsLop = db.LopHoc.AsNoTracking().ToList();
            cboHocKy.DataSource = db.HocKy.AsNoTracking().ToList();
            cboHocKy.DisplayMember = "TenHocKy"; cboHocKy.ValueMember = "ID";

            var dsLopLoc = dsLop.ToList();
            dsLopLoc.Insert(0, new LopHoc { ID = 0, TenLop = "--- Tất cả ---" });
            cboDSLop.DataSource = dsLopLoc;
            cboDSLop.DisplayMember = "TenLop"; cboDSLop.ValueMember = "ID";

            cboLop.DataSource = dsLop;
            cboLop.DisplayMember = "TenLop"; cboLop.ValueMember = "ID";

            cboMonHoc.DataSource = db.MonHoc.AsNoTracking().ToList();
            cboMonHoc.DisplayMember = "TenMon"; cboMonHoc.ValueMember = "ID";
        }

        private void btnThem_Click(object sender, EventArgs e) { isThemMoi = true; SetControlState(true); txtThu.Clear(); txtTiet.Clear(); }
        private void btnSua_Click(object sender, EventArgs e) { isThemMoi = false; SetControlState(true); }
        private void btnHuy_Click(object sender, EventArgs e) => SetControlState(false);
        private void btnThoat_Click_1(object sender, EventArgs e) => this.Close();
        private void btnTaiLai_Click(object sender, EventArgs e) => LoadDuLieu();

        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e) { if (isFormLoaded) LoadDuLieu(); }
        private void cboDSLop_SelectedIndexChanged(object sender, EventArgs e) { if (isFormLoaded && cboDSLop.Enabled) LoadDuLieu(); }

        
    }
}