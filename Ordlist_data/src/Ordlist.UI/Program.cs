using Ordlist.Business.Services;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Forms.Setup;
using Ordlist.UI.Printing;
using Ordlist.UI.Settings;

namespace Ordlist.UI;

static class Program
{
#if BAN_DEMO
    private const string TenKhoaDangChay = "Ordlist.DangChay.Demo";
#else
    private const string TenKhoaDangChay = "Ordlist.DangChay.NhaHang";
#endif

    [STAThread]
    static void Main(string[] thamSo)
    {
#if BAN_DEMO
        if (thamSo.FirstOrDefault() == Demo.SqlServerDemo.ThamSoGiuSql)
        {
            Environment.ExitCode = Demo.SqlServerDemo.GiuSql(thamSo);
            return;
        }
        var vai = Demo.CuaSoDemo.DocVai(thamSo);
        if (vai is not null)
            CaiDatNguoiDung.DungRieng(vai);
#endif
        ApplicationConfiguration.Initialize();

        if (thamSo.Contains("--go-cai-dat"))
        {
            // Trình gỡ của Setup.exe đọc mã thoát: 0 là đã gỡ xong, 1 là người dùng đóng lại hoặc có lỗi.
            Environment.ExitCode = GoCaiDat(tuBoCai: thamSo.Contains("--tu-bo-cai")) ? 0 : 1;
            return;
        }

        // Setup.exe tìm khóa này để nhắc đóng app trước khi cập nhật hoặc gỡ. Tên phải khớp AppMutex trong dong-goi/Ordlist.iss.
        using var dangChay = new Mutex(false, TenKhoaDangChay);

        using var khoiDong = new frmKhoiDong();
        if (khoiDong.ShowDialog() != DialogResult.OK)
            return;

        var dichVu = new DichVu(new DbHelper(khoiDong.ChuoiKetNoi), khoiDong.LaMayGiuDuLieu);
        PhieuNhiet.BanDemo = khoiDong.LaBanDemo;
#if BAN_DEMO
        if (khoiDong.LaBanDemo)
        {
            Demo.CuaSoDemo.Chay(vai, thamSo.Contains(Demo.CuaSoDemo.ThamSoDangNhap), dichVu, khoiDong.ChuoiKetNoi);
            Demo.SqlServerDemo.DongLocalDb(khoiDong.ChuoiKetNoi);
            return;
        }
#endif
        // frmLogin sống suốt ứng dụng; khi nó đóng thì ứng dụng kết thúc.
        Application.Run(new frmLogin(dichVu));
    }

    private static bool GoCaiDat(bool tuBoCai)
    {
        try
        {
            var cauHinh = CauHinhUngDung.Doc();
            var ketNoiMay = cauHinh.Ban == BanCaiDat.Demo ? null : KetNoiMay.Doc();
            // Bản nhà hàng chưa chọn nơi lưu thì chưa có dữ liệu nào để hỏi.
            var giuDuLieu = cauHinh.Ban == BanCaiDat.Demo || ketNoiMay is { GiuDuLieu: true };
            var chuoi = ketNoiMay?.TaoChuoiKetNoi() ?? cauHinh.ChuoiKetNoi;
#if BAN_DEMO
            if (cauHinh.Ban == BanCaiDat.Demo)
                Demo.SqlServerDemo.BaoDamDangChayAsync(null, chuoi, _ => { }).GetAwaiter().GetResult();
#endif
            var form = new frmGoCaiDat(giuDuLieu
                ? new GoCaiDatService(new AuthService(new NguoiDungRepository(new DbHelper(chuoi))),
                    new SaoLuuRepository(new DbHelper(chuoi)), new QuanLyCsdl(chuoi))
                : null, tuBoCai);
            Application.Run(form);
            return form.DaGoXong;
        }
        catch (LoiCsdlException ex)
        {
            MessageBox.Show(ex.Message, "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
