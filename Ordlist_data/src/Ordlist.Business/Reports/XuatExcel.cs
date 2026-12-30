using ClosedXML.Excel;

namespace Ordlist.Business.Reports;

/// <summary>Ghi một báo cáo ra file .xlsx. Số và ngày là kiểu thật của Excel nên lọc, cộng tiếp được.</summary>
public static class XuatExcel
{
    private const int DongTieuDe = 5;
    private const string DinhDangTien = "#,##0;[Red]-#,##0";

    public static void Ghi(BangBaoCao bang, string tenQuan, DateOnly tuNgay, DateOnly denNgay, DateTime luc, string duongDan)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet(bang.Ten);
        var soCot = bang.Cot.Count;

        sheet.Cell(1, 1).Value = tenQuan;
        sheet.Cell(2, 1).Value = bang.Ten.ToUpperInvariant();
        sheet.Cell(2, 1).Style.Font.SetBold().Font.SetFontSize(15);
        sheet.Cell(3, 1).Value = $"Từ {tuNgay:dd'/'MM'/'yyyy} đến {denNgay:dd'/'MM'/'yyyy}. Xuất lúc {luc:HH':'mm dd'/'MM'/'yyyy}.";

        for (var c = 0; c < soCot; c++)
        {
            sheet.Column(c + 1).Width = bang.Cot[c].Rong + 2;
            sheet.Cell(DongTieuDe, c + 1).Value = bang.Cot[c].Ten;
            if (bang.Cot[c].Kieu is KieuCot.So or KieuCot.Tien)
                sheet.Cell(DongTieuDe, c + 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
        }
        var tieuDe = sheet.Range(DongTieuDe, 1, DongTieuDe, soCot).Style;
        tieuDe.Font.SetBold().Font.SetFontColor(XLColor.White).Fill.SetBackgroundColor(XLColor.FromArgb(227, 38, 46));
        tieuDe.Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        var dong = DongTieuDe + 1;
        foreach (var giaTri in bang.Dong)
            GhiDong(sheet, dong++, bang.Cot, giaTri);
        // Bộ lọc chỉ gồm dữ liệu, để dòng tổng không bị sắp xếp lẫn vào.
        if (bang.Dong.Count > 0)
            sheet.Range(DongTieuDe, 1, dong - 1, soCot).SetAutoFilter();
        if (bang.Tong is not null)
        {
            GhiDong(sheet, dong, bang.Cot, bang.Tong);
            sheet.Range(dong, 1, dong, soCot).Style.Font.SetBold().Border.SetTopBorder(XLBorderStyleValues.Thin);
            dong++;
        }
        sheet.Cell(dong + 1, 1).Value = bang.GhiChu;
        sheet.Cell(dong + 1, 1).Style.Font.SetItalic();

        sheet.SheetView.FreezeRows(DongTieuDe);
        sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        sheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        sheet.PageSetup.FitToPages(1, 0);
        sheet.PageSetup.SetRowsToRepeatAtTop(DongTieuDe, DongTieuDe);
        workbook.SaveAs(duongDan);
    }

    private static void GhiDong(IXLWorksheet sheet, int dong, IReadOnlyList<CotBaoCao> cot, object?[] giaTri)
    {
        for (var c = 0; c < cot.Count; c++)
        {
            var o = sheet.Cell(dong, c + 1);
            o.Value = giaTri[c] switch
            {
                null => Blank.Value,
                DateOnly ngay => ngay.ToDateTime(TimeOnly.MinValue),
                DateTime luc => luc,
                int so => so,
                decimal tien => tien,
                var khac => khac.ToString() // Luôn là chữ, kể cả khi bắt đầu bằng dấu "=".
            };
            o.Style.NumberFormat.Format = cot[c].Kieu switch
            {
                KieuCot.So => "#,##0",
                KieuCot.Tien => DinhDangTien,
                KieuCot.Ngay => "dd/mm/yyyy",
                KieuCot.NgayGio => "dd/mm/yyyy hh:mm",
                _ => "@"
            };
            if (cot[c].Kieu is KieuCot.Ngay or KieuCot.NgayGio)
                o.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        }
    }
}
