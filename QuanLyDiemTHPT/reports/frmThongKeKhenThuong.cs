using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTHPT.reports
{
    public partial class frmThongKeKhenThuong : Form
    {
        public frmThongKeKhenThuong()
        {
            InitializeComponent();
            this.reportViewer1.Dock = DockStyle.Fill;
            this.Controls.Add(this.reportViewer1);
            this.reportViewer1.BringToFront(); // Đưa nó lên lớp trên cùng
        }

        private void frmThongKeKhenThuong_Load(object sender, EventArgs e)
        {

        }
    }
}
