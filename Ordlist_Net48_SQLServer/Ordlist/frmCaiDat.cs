using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ordlist
{
    public partial class frmCaiDat : Form
    {
        private CaiDatQuan cd = new CaiDatQuan();

        public frmCaiDat()
        {
            InitializeComponent();
        }

        private void frmCaiDat_Load(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng này chỉ dành cho Admin!", "Phân quyền");
                Close();
                return;
            }
            try
            {
                DataRow r = cd.LayCaiDat();
                if (r != null)
                {
                    txtTenQuan.Text = r["TenQuan"].ToString();
                    txtDiaChi.Text = r["DiaChi"].ToString();
                    txtDienThoai.Text = r["DienThoai"].ToString();
                    txtEmail.Text = r["Email"].ToString();
                    txtMauDocx.Text = r["DuongDanMauDocx"].ToString();
                    nudVAT.Value = Convert.ToDecimal(r["VATMacDinh"]);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp cài đặt:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenQuan.Text))
            {
                MessageBox.Show("Tên quán không được để trống!", "Thông báo");
                return;
            }
            try
            {
                cd.CapNhatCaiDat(txtTenQuan.Text, txtDiaChi.Text, txtDienThoai.Text, txtEmail.Text, txtMauDocx.Text, nudVAT.Value);
                MessageBox.Show("Đã lưu cấu hình quán thành công!", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu cài đặt:\n" + ex.Message, "Lỗi SQL");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
