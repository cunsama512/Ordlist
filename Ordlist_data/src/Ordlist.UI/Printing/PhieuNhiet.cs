using System.Drawing.Printing;
using System.Drawing.Text;

namespace Ordlist.UI.Printing;

/// <summary>
/// Phiếu khổ giấy nhiệt 80 mm. Dùng chung cho in và xem trước.
/// Phiếu là danh sách khối xếp từ trên xuống, nên sang trang không cắt ngang dòng chữ.
/// </summary>
public abstract class PhieuNhiet : IDisposable
{
    /// <summary>Bề ngang in được của máy in nhiệt 80 mm (576 điểm).</summary>
    protected const float RongMm = 72;

    private sealed record Khoi(float Cao, Action<Graphics, float> Ve);

    private readonly List<Khoi> _khoi = [];
    private readonly Graphics _doChu;
    protected readonly StringFormat _trai = new();
    protected readonly StringFormat _giua = new() { Alignment = StringAlignment.Center };
    protected readonly StringFormat _phai = new() { Alignment = StringAlignment.Far };

    /// <param name="doChu">Phải cùng độ phân giải với nơi sẽ vẽ, nếu không chữ xuống dòng khác lúc đo và đè lên nhau.</param>
    protected PhieuNhiet(Graphics doChu)
    {
        _doChu = doChu;
        _doChu.PageUnit = GraphicsUnit.Millimeter;
    }

    private float CaoMm => _khoi.Sum(k => k.Cao);

    /// <summary>Bản demo: không gửi ra máy in mà báo đã in và hiện hình. Đặt một lần lúc mở ứng dụng.</summary>
    public static bool BanDemo { get; set; }

    /// <exception cref="InvalidPrinterException">Không tìm thấy máy in.</exception>
    public static void In(string tenMayIn, string tenTaiLieu, Func<Graphics, PhieuNhiet> taoPhieu)
    {
        if (BanDemo)
        {
            frmBanInDemo.Hien(tenTaiLieu, taoPhieu);
            return;
        }
        using var taiLieu = new PrintDocument { DocumentName = tenTaiLieu, PrintController = new StandardPrintController() };
        taiLieu.PrinterSettings.PrinterName = tenMayIn;
        if (!taiLieu.PrinterSettings.IsValid)
            throw new InvalidPrinterException(taiLieu.PrinterSettings);
        using var doChu = taiLieu.PrinterSettings.CreateMeasurementGraphics();
        using var phieu = taoPhieu(doChu);
        var khoi = phieu._khoi;
        // Giấy cuộn: chiều cao trang bằng đúng phiếu, thêm khoảng trống để cắt giấy. Đơn vị 1/100 inch.
        taiLieu.DefaultPageSettings.PaperSize = new PaperSize("Phieu 80 mm", DoiMm(80), DoiMm(phieu.CaoMm + 8));
        taiLieu.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

        var tiep = 0;
        taiLieu.PrintPage += (_, e) =>
        {
            var g = e.Graphics!;
            // Máy in có thể bỏ qua khổ giấy yêu cầu, nên lấy chiều cao thật rồi chia trang theo khối.
            var caoTrang = e.PageSettings.PrintableArea.Height / 100F * 25.4F;
            g.PageUnit = GraphicsUnit.Millimeter;
            var y = 0F;
            do
            {
                khoi[tiep].Ve(g, y);
                y += khoi[tiep++].Cao;
            } while (tiep < khoi.Count && y + khoi[tiep].Cao <= caoTrang);
            e.HasMorePages = tiep < khoi.Count;
        };
        taiLieu.Print();

        static int DoiMm(float mm) => (int)Math.Ceiling(mm / 25.4F * 100);
    }

    /// <summary>Ảnh xem trước, rộng đúng <paramref name="rong"/> điểm ảnh.</summary>
    public static Bitmap VeAnh(int rong, Func<Graphics, PhieuNhiet> taoPhieu)
    {
        const float leMm = 3;
        var diemMoiMm = rong / (RongMm + 2 * leMm);
        using var anhDo = new Bitmap(1, 1);
        using var doChu = TaoBut(anhDo);
        using var phieu = taoPhieu(doChu);
        var anh = new Bitmap(rong, (int)((phieu.CaoMm + 2 * leMm) * diemMoiMm));
        using var g = TaoBut(anh);
        g.Clear(Color.White);
        g.TranslateTransform(leMm, leMm);
        var y = 0F;
        foreach (var khoi in phieu._khoi)
        {
            khoi.Ve(g, y);
            y += khoi.Cao;
        }
        return anh;

        Graphics TaoBut(Bitmap nen)
        {
            // 25,4 mm một inch: đặt độ phân giải này thì chữ và khung dùng chung một tỉ lệ.
            nen.SetResolution(diemMoiMm * 25.4F, diemMoiMm * 25.4F);
            var but = Graphics.FromImage(nen);
            but.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            but.PageUnit = GraphicsUnit.Millimeter;
            return but;
        }
    }

    public virtual void Dispose()
    {
        _trai.Dispose();
        _giua.Dispose();
        _phai.Dispose();
        GC.SuppressFinalize(this);
    }

    protected void ThemKhoi(float cao, Action<Graphics, float> ve) => _khoi.Add(new Khoi(cao, ve));

    protected float DoCao(string chu, Font font, float rong) => _doChu.MeasureString(chu, font, new SizeF(rong, 1000)).Height;

    protected void ThemTrong(float cao) => ThemKhoi(cao, (_, _) => { });

    protected void ThemKe(bool gachDut = false) => ThemKhoi(1.6F, (g, y) =>
    {
        using var but = new Pen(Color.Black, 0.25F);
        if (gachDut)
            but.DashPattern = [8, 4];
        g.DrawLine(but, 0, y + 0.8F, RongMm, y + 0.8F);
    });

    protected void ThemDong(string? chu, Font font, StringFormat can)
    {
        if (string.IsNullOrEmpty(chu))
            return;
        var cao = DoCao(chu, font, RongMm);
        ThemKhoi(cao + 0.3F, (g, y) => g.DrawString(chu, font, Brushes.Black, new RectangleF(0, y, RongMm, cao + 1), can));
    }

    protected void ThemHaiCot(string trai, string phai, Font font)
    {
        var rongPhai = Math.Min(_doChu.MeasureString(phai, font).Width + 1, RongMm * 0.6F);
        var cao = Math.Max(DoCao(trai, font, RongMm - rongPhai), DoCao(phai, font, rongPhai));
        ThemKhoi(cao + 0.3F, (g, y) =>
        {
            g.DrawString(trai, font, Brushes.Black, new RectangleF(0, y, RongMm - rongPhai, cao + 1));
            g.DrawString(phai, font, Brushes.Black, new RectangleF(RongMm - rongPhai, y, rongPhai, cao + 1), _phai);
        });
    }

    protected void ThemCot(Font font, params (string Chu, float X, float Rong, StringFormat Can)[] cot)
    {
        var cao = cot.Max(c => DoCao(c.Chu, font, c.Rong));
        ThemKhoi(cao + 0.3F, (g, y) =>
        {
            foreach (var (chu, x, rong, can) in cot)
                g.DrawString(chu, font, Brushes.Black, new RectangleF(x, y, rong, cao + 1), can);
        });
    }

    /// <summary>Số quá dài so với cột thì thu nhỏ chữ, không để xuống dòng hay mất chữ số.</summary>
    protected void VeSo(Graphics g, string so, Font font, float x, float rong, float y)
    {
        var can = _doChu.MeasureString(so, font).Width;
        using var nho = can > rong ? new Font(font.FontFamily, font.Size * rong / can * 0.98F, font.Style) : null;
        var that = nho ?? font;
        g.DrawString(so, that, Brushes.Black, x + rong - _doChu.MeasureString(so, that).Width, y);
    }
}
