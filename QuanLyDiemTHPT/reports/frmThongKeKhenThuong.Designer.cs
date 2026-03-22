namespace QuanLyDiemTHPT.reports
{
    partial class frmThongKeKhenThuong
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
            cboDSLop = new System.Windows.Forms.ComboBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            cboHocKy = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            cboNamHoc = new System.Windows.Forms.ComboBox();
            btnLocKetQua = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // cboDSLop
            // 
            cboDSLop.FormattingEnabled = true;
            cboDSLop.Location = new System.Drawing.Point(145, 23);
            cboDSLop.Name = "cboDSLop";
            cboDSLop.Size = new System.Drawing.Size(107, 33);
            cboDSLop.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(46, 26);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(93, 25);
            label1.TabIndex = 1;
            label1.Text = "Chọn Lớp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(289, 29);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(71, 25);
            label2.TabIndex = 3;
            label2.Text = "Học kỳ:";
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new System.Drawing.Point(366, 26);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new System.Drawing.Size(107, 33);
            cboHocKy.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(510, 29);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(88, 25);
            label3.TabIndex = 5;
            label3.Text = "Năm học:";
            // 
            // cboNamHoc
            // 
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new System.Drawing.Point(604, 26);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new System.Drawing.Size(107, 33);
            cboNamHoc.TabIndex = 4;
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.Location = new System.Drawing.Point(785, 23);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new System.Drawing.Size(114, 38);
            btnLocKetQua.TabIndex = 6;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = true;
            // 
            // frmThongKeKhenThuong
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1294, 413);
            Controls.Add(btnLocKetQua);
            Controls.Add(label3);
            Controls.Add(cboNamHoc);
            Controls.Add(label2);
            Controls.Add(cboHocKy);
            Controls.Add(label1);
            Controls.Add(cboDSLop);
            Name = "frmThongKeKhenThuong";
            Text = "frmThongKeKhenThuong";
            Load += frmThongKeKhenThuong_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cboDSLop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboNamHoc;
        private System.Windows.Forms.Button btnLocKetQua;
    }
}