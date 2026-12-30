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
            GoCaiDat();
            return;
        }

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

    private static void GoCaiDat()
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
            Application.Run(new frmGoCaiDat(giuDuLieu
                ? new GoCaiDatService(new AuthService(new NguoiDungRepository(new DbHelper(chuoi))),
                    new SaoLuuRepository(new DbHelper(chuoi)), new QuanLyCsdl(chuoi))
                : null));
        }
        catch (LoiCsdlException ex)
        {
            MessageBox.Show(ex.Message, "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
