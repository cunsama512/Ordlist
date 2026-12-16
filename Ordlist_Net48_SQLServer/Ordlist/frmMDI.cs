using System;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmMDI : Form
    {
        public static int MaNhanVien = 0;
        public static string HoTenNhanVien = "";
        public static string VaiTro = "";

        public frmMDI()
        {
            InitializeComponent();
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {
            tslNguoiDung.Text = "Nhân viên: " + HoTenNhanVien + "  |  Vai trò: " + VaiTro + "  |  CSDL: OrdlistDB (SQL Server)";
            if (VaiTro != "Admin")
            {
                mnuCaiDat.Visible = false;
                mnuNhanVien.Visible = false;
                mnuThongKe.Visible = false;
            }
            MoFormCon(typeof(frmLenDon));
        }

        private void MoFormCon(Type formType)
        {
            for (int i = 0; i < this.MdiChildren.Length; i++)
            {
                if (this.MdiChildren[i].GetType() == formType)
                {
                    this.MdiChildren[i].Activate();
                    return;
                }
            }
            Form f = (Form)Activator.CreateInstance(formType);
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void mnuMonAn_Click(object sender, EventArgs e) { MoFormCon(typeof(frmMonAn)); }
        private void mnuNhomMon_Click(object sender, EventArgs e) { MoFormCon(typeof(frmNhomMon)); }
        private void mnuThucDonMau_Click(object sender, EventArgs e) { MoFormCon(typeof(frmThucDonMau)); }
        private void mnuNhanVien_Click(object sender, EventArgs e) { MoFormCon(typeof(frmNhanVien)); }
        private void mnuLenDon_Click(object sender, EventArgs e) { MoFormCon(typeof(frmLenDon)); }
        private void mnuLichSuDon_Click(object sender, EventArgs e) { MoFormCon(typeof(frmLichSuDon)); }
        private void mnuCaiDat_Click(object sender, EventArgs e) { MoFormCon(typeof(frmCaiDat)); }
        private void mnuBaoCaoDoanhThu_Click(object sender, EventArgs e) { MoFormCon(typeof(frmThongKe)); }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();
            f.ShowDialog(this);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangNhap f = new frmDangNhap();
            f.FormClosed += new FormClosedEventHandler(fLogin_FormClosed);
            f.Show();
        }

        private void fLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
