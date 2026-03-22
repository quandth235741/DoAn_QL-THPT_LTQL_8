namespace QuanLyDiemTHPT
{
    partial class frmDoiMatKhau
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
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            btnThoat = new System.Windows.Forms.Button();
            btnXacNhan = new System.Windows.Forms.Button();
            txtTenDangNhap = new System.Windows.Forms.TextBox();
            txtMKCu = new System.Windows.Forms.TextBox();
            txtMKMoi = new System.Windows.Forms.TextBox();
            txtNhapLaiMK = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label3.Location = new System.Drawing.Point(124, 196);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(124, 28);
            label3.TabIndex = 14;
            label3.Text = "Mật khẩu cũ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label2.Location = new System.Drawing.Point(124, 143);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(146, 28);
            label2.TabIndex = 13;
            label2.Text = "Tên đăng nhập";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.Location = new System.Drawing.Point(224, 26);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(308, 45);
            label1.TabIndex = 12;
            label1.Text = "🔒 ĐỔI MẬT KHẨU";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label4.Location = new System.Drawing.Point(124, 249);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(139, 28);
            label4.TabIndex = 20;
            label4.Text = "Mật khẩu mới";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label5.Location = new System.Drawing.Point(124, 302);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(222, 28);
            label5.TabIndex = 22;
            label5.Text = "Nhập lại mật khẩu mới";
            // 
            // btnThoat
            // 
            btnThoat.BackColor = System.Drawing.Color.Red;
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            btnThoat.Location = new System.Drawing.Point(406, 380);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(182, 47);
            btnThoat.TabIndex = 24;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = System.Drawing.SystemColors.Highlight;
            btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            btnXacNhan.ForeColor = System.Drawing.Color.White;
            btnXacNhan.Location = new System.Drawing.Point(168, 380);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new System.Drawing.Size(182, 47);
            btnXacNhan.TabIndex = 25;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.AccessibleRole = System.Windows.Forms.AccessibleRole.Clock;
            txtTenDangNhap.Location = new System.Drawing.Point(348, 153);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new System.Drawing.Size(285, 31);
            txtTenDangNhap.TabIndex = 26;
            // 
            // txtMKCu
            // 
            txtMKCu.AccessibleRole = System.Windows.Forms.AccessibleRole.Clock;
            txtMKCu.Location = new System.Drawing.Point(348, 196);
            txtMKCu.Name = "txtMKCu";
            txtMKCu.Size = new System.Drawing.Size(285, 31);
            txtMKCu.TabIndex = 27;
            // 
            // txtMKMoi
            // 
            txtMKMoi.AccessibleRole = System.Windows.Forms.AccessibleRole.Clock;
            txtMKMoi.Location = new System.Drawing.Point(348, 246);
            txtMKMoi.Name = "txtMKMoi";
            txtMKMoi.Size = new System.Drawing.Size(285, 31);
            txtMKMoi.TabIndex = 28;
            // 
            // txtNhapLaiMK
            // 
            txtNhapLaiMK.AccessibleRole = System.Windows.Forms.AccessibleRole.Clock;
            txtNhapLaiMK.Location = new System.Drawing.Point(348, 299);
            txtNhapLaiMK.Name = "txtNhapLaiMK";
            txtNhapLaiMK.Size = new System.Drawing.Size(285, 31);
            txtNhapLaiMK.TabIndex = 29;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(757, 513);
            Controls.Add(txtNhapLaiMK);
            Controls.Add(txtMKMoi);
            Controls.Add(txtMKCu);
            Controls.Add(txtTenDangNhap);
            Controls.Add(btnXacNhan);
            Controls.Add(btnThoat);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDoiMatKhau";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "frmDoiMatKhau";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.LinkLabel llDoiMK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMKCu;
        private System.Windows.Forms.TextBox txtMKMoi;
        private System.Windows.Forms.TextBox txtNhapLaiMK;
    }
}