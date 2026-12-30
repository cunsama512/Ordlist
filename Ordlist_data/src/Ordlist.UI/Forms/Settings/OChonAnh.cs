using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Settings;

/// <summary>Xem trước một ảnh và nút chọn ảnh khác. Ảnh mới chỉ được lưu khi trang bấm Lưu.</summary>
public class OChonAnh : UserControl
{
    private readonly Label _lblTen = new();
    private readonly PictureBox _anh = new();
    private readonly Label _lblTrong = new();
    private readonly Button _btnChon = new();

    private const int CanhToiDa = 800;

    /// <summary>Ảnh đang hiện, gồm cả ảnh vừa chọn mà chưa lưu. Null nếu chưa có ảnh.</summary>
    public byte[]? DuLieu { get; private set; }

    public OChonAnh(string ten)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(210, 236);

        _lblTen.SetBounds(0, 0, 210, 22);
        _lblTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTen.Text = ten;
        _anh.SetBounds(0, 26, 210, 166);
        _anh.BorderStyle = BorderStyle.FixedSingle;
        _anh.SizeMode = PictureBoxSizeMode.Zoom;
        _lblTrong.Dock = DockStyle.Fill;
        _lblTrong.Font = new Font("Segoe UI", 9.5F);
        _lblTrong.Text = "Chưa có ảnh";
        _lblTrong.TextAlign = ContentAlignment.MiddleCenter;
        _anh.Controls.Add(_lblTrong);
        _btnChon.SetBounds(0, 200, 210, 34);
        _btnChon.FlatStyle = FlatStyle.Flat;
        _btnChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnChon.Text = "Chọn ảnh...";
        _btnChon.Click += (_, _) => Chon();

        Controls.AddRange([_lblTen, _anh, _btnChon]);
        ResumeLayout(false);
    }

    public void Hien(byte[]? duLieu)
    {
        DuLieu = duLieu;
        DatAnh(MoAnh(duLieu));
    }

    public void ApDungMau(BangMau mau)
    {
        _lblTen.ForeColor = mau.Chu;
        _lblTrong.ForeColor = mau.ChuPhu;
        _anh.BackColor = mau.NenThe;
        ToMau.NutPhu(_btnChon, mau);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _anh.Image?.Dispose();
        base.Dispose(disposing);
    }

    private void Chon()
    {
        using var hopThoai = new OpenFileDialog { Title = _lblTen.Text, Filter = "Ảnh PNG, JPG|*.png;*.jpg;*.jpeg" };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;
        if (DocVaThuNho(hopThoai.FileName) is not { } duLieu)
        {
            MessageBox.Show(this, "Không mở được ảnh này. Hãy chọn tệp PNG hoặc JPG khác.", "Ordlist",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Hien(duLieu);
    }

    private void DatAnh(Image? anh)
    {
        var cu = _anh.Image;
        _anh.Image = anh;
        _lblTrong.Visible = anh is null;
        cu?.Dispose();
    }

    private static Image? MoAnh(byte[]? duLieu)
    {
        if (duLieu is null)
            return null;
        try
        {
            using var luong = new MemoryStream(duLieu);
            using var goc = Image.FromStream(luong);
            return new Bitmap(goc); // Bản sao không phụ thuộc luồng, nên đóng luồng được.
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or ExternalException)
        {
            return null;
        }
    }

    /// <summary>Thu nhỏ để CSDL gọn và các máy tải nhanh. Lưu PNG vì mã QR cần nét, không bị nhòe như JPG.</summary>
    private static byte[]? DocVaThuNho(string tep)
    {
        try
        {
            using var goc = MoAnh(File.ReadAllBytes(tep));
            if (goc is null)
                return null;
            var tyLe = Math.Min(1.0, (double)CanhToiDa / Math.Max(goc.Width, goc.Height));
            using var nho = new Bitmap(Math.Max(1, (int)(goc.Width * tyLe)), Math.Max(1, (int)(goc.Height * tyLe)));
            using (var ve = Graphics.FromImage(nho))
            {
                ve.InterpolationMode = InterpolationMode.HighQualityBicubic;
                ve.PixelOffsetMode = PixelOffsetMode.HighQuality;
                ve.DrawImage(goc, new Rectangle(Point.Empty, nho.Size));
            }
            using var luong = new MemoryStream();
            nho.Save(luong, ImageFormat.Png);
            return luong.ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or ExternalException)
        {
            return null;
        }
    }
}
