namespace QuanLyDiemTHPT
{
    partial class frmDangNhap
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
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            llDoiMK = new System.Windows.Forms.LinkLabel();
            btnDangNhap = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            txtTenDangNhap = new System.Windows.Forms.TextBox();
            txtMatKhau = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.Location = new System.Drawing.Point(152, 32);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(440, 45);
            label1.TabIndex = 0;
            label1.Text = "🔒 ĐĂNG NHẬP HỆ THỐNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            label2.Location = new System.Drawing.Point(144, 143);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(166, 30);
            label2.TabIndex = 1;
            label2.Text = "Tên đăng nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            label3.Location = new System.Drawing.Point(144, 210);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(111, 30);
            label3.TabIndex = 2;
            label3.Text = "Mật khẩu";
            // 
            // llDoiMK
            // 
            llDoiMK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            llDoiMK.AutoSize = true;
            llDoiMK.Location = new System.Drawing.Point(476, 255);
            llDoiMK.Name = "llDoiMK";
            llDoiMK.Size = new System.Drawing.Size(119, 25);
            llDoiMK.TabIndex = 11;
            llDoiMK.TabStop = true;
            llDoiMK.Text = "Đổi mật khẩu";
            llDoiMK.LinkClicked += llDoiMK_LinkClicked;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnDangNhap.BackColor = System.Drawing.Color.DodgerBlue;
            btnDangNhap.ForeColor = System.Drawing.Color.White;
            btnDangNhap.Location = new System.Drawing.Point(166, 307);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new System.Drawing.Size(182, 47);
            btnDangNhap.TabIndex = 12;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnThoat.Location = new System.Drawing.Point(424, 307);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(182, 47);
            btnThoat.TabIndex = 13;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtTenDangNhap.Location = new System.Drawing.Point(316, 144);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new System.Drawing.Size(276, 31);
            txtTenDangNhap.TabIndex = 14;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMatKhau.Location = new System.Drawing.Point(316, 209);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new System.Drawing.Size(276, 31);
            txtMatKhau.TabIndex = 15;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.GhostWhite;
            ClientSize = new System.Drawing.Size(744, 470);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(llDoiMK);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDangNhap";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "frmDangNhap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel llDoiMK;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
    }
}