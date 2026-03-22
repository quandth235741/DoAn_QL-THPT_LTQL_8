namespace QuanLyDiemTHPT
{
    partial class frmLSHD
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            cboDoiTuong = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            ThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TenTaiKhoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HanhDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NoiDungChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label1 = new System.Windows.Forms.Label();
            cboLoaiHanhDong = new System.Windows.Forms.ComboBox();
            label5 = new System.Windows.Forms.Label();
            btnTimKiem = new System.Windows.Forms.Button();
            txtTimKiem = new System.Windows.Forms.TextBox();
            cboTaiKhoan = new System.Windows.Forms.ComboBox();
            label6 = new System.Windows.Forms.Label();
            btnThoat = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnXuatExcel = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            pnbot = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnbot.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(287, 519);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(92, 25);
            label4.TabIndex = 232;
            label4.Text = "Đến ngày:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(56, 519);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(80, 25);
            label3.TabIndex = 231;
            label3.Text = "Từ ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new System.Drawing.Point(379, 516);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new System.Drawing.Size(126, 31);
            dtpDenNgay.TabIndex = 230;
            dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new System.Drawing.Point(136, 516);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new System.Drawing.Size(131, 31);
            dtpTuNgay.TabIndex = 229;
            dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            // 
            // cboDoiTuong
            // 
            cboDoiTuong.FormattingEnabled = true;
            cboDoiTuong.Location = new System.Drawing.Point(973, 515);
            cboDoiTuong.Name = "cboDoiTuong";
            cboDoiTuong.Size = new System.Drawing.Size(126, 33);
            cboDoiTuong.TabIndex = 225;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(871, 519);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(98, 25);
            label2.TabIndex = 224;
            label2.Text = "Đối tượng:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ThoiGian, TenTaiKhoan, HanhDong, DoiTuong, NoiDungChiTiet });
            dataGridView1.Location = new System.Drawing.Point(61, 119);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new System.Drawing.Size(1038, 386);
            dataGridView1.TabIndex = 223;
            // 
            // ThoiGian
            // 
            ThoiGian.DataPropertyName = "ThoiGian";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "G";
            dataGridViewCellStyle1.NullValue = null;
            ThoiGian.DefaultCellStyle = dataGridViewCellStyle1;
            ThoiGian.HeaderText = "Thời gian";
            ThoiGian.MinimumWidth = 8;
            ThoiGian.Name = "ThoiGian";
            ThoiGian.ReadOnly = true;
            // 
            // TenTaiKhoan
            // 
            TenTaiKhoan.DataPropertyName = "TenTaiKhoan";
            TenTaiKhoan.HeaderText = "Tài khoản";
            TenTaiKhoan.MinimumWidth = 8;
            TenTaiKhoan.Name = "TenTaiKhoan";
            TenTaiKhoan.ReadOnly = true;
            // 
            // HanhDong
            // 
            HanhDong.DataPropertyName = "HanhDong";
            HanhDong.HeaderText = "Hành động";
            HanhDong.MinimumWidth = 8;
            HanhDong.Name = "HanhDong";
            HanhDong.ReadOnly = true;
            // 
            // DoiTuong
            // 
            DoiTuong.DataPropertyName = "DoiTuong";
            DoiTuong.HeaderText = "Đối tượng";
            DoiTuong.MinimumWidth = 8;
            DoiTuong.Name = "DoiTuong";
            DoiTuong.ReadOnly = true;
            // 
            // NoiDungChiTiet
            // 
            NoiDungChiTiet.DataPropertyName = "NoiDungChiTiet";
            NoiDungChiTiet.HeaderText = "Nội dung chi tiết";
            NoiDungChiTiet.MinimumWidth = 8;
            NoiDungChiTiet.Name = "NoiDungChiTiet";
            NoiDungChiTiet.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(404, 19);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(348, 45);
            label1.TabIndex = 222;
            label1.Text = "LỊCH SỬ HOẠT ĐỘNG";
            // 
            // cboLoaiHanhDong
            // 
            cboLoaiHanhDong.FormattingEnabled = true;
            cboLoaiHanhDong.Location = new System.Drawing.Point(735, 515);
            cboLoaiHanhDong.Name = "cboLoaiHanhDong";
            cboLoaiHanhDong.Size = new System.Drawing.Size(126, 33);
            cboLoaiHanhDong.TabIndex = 234;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = System.Drawing.Color.Transparent;
            label5.Location = new System.Drawing.Point(592, 519);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(140, 25);
            label5.TabIndex = 233;
            label5.Text = "Loại hành động:";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(1003, 78);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(93, 35);
            btnTimKiem.TabIndex = 236;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(780, 80);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(223, 31);
            txtTimKiem.TabIndex = 235;
            // 
            // cboTaiKhoan
            // 
            cboTaiKhoan.FormattingEnabled = true;
            cboTaiKhoan.Location = new System.Drawing.Point(151, 80);
            cboTaiKhoan.Name = "cboTaiKhoan";
            cboTaiKhoan.Size = new System.Drawing.Size(159, 33);
            cboTaiKhoan.TabIndex = 243;
            cboTaiKhoan.SelectedIndexChanged += cboTaiKhoan_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = System.Drawing.Color.Transparent;
            label6.Location = new System.Drawing.Point(57, 84);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(90, 25);
            label6.TabIndex = 242;
            label6.Text = "Tài khoản:";
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(701, 12);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 46);
            btnThoat.TabIndex = 242;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnTaiLai.Location = new System.Drawing.Point(212, 12);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(126, 46);
            btnTaiLai.TabIndex = 243;
            btnTaiLai.Text = "Tải Lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXuatExcel.Location = new System.Drawing.Point(375, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new System.Drawing.Size(126, 46);
            btnXuatExcel.TabIndex = 244;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.Location = new System.Drawing.Point(538, 12);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(126, 46);
            btnXoa.TabIndex = 245;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // pnbot
            // 
            pnbot.Controls.Add(btnXoa);
            pnbot.Controls.Add(btnXuatExcel);
            pnbot.Controls.Add(btnTaiLai);
            pnbot.Controls.Add(btnThoat);
            pnbot.Location = new System.Drawing.Point(61, 558);
            pnbot.Name = "pnbot";
            pnbot.Size = new System.Drawing.Size(1038, 62);
            pnbot.TabIndex = 244;
            // 
            // frmLSHD
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Gainsboro;
            ClientSize = new System.Drawing.Size(1157, 621);
            Controls.Add(cboTaiKhoan);
            Controls.Add(label6);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(cboLoaiHanhDong);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(cboDoiTuong);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(pnbot);
            Name = "frmLSHD";
            Text = "frmLSHD";
            Load += frmLSHD_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnbot.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboLoaiHanhDong;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboTaiKhoan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenTaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn HanhDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoiDungChiTiet;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel pnbot;
    }
}