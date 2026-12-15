using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Ordlist.Core.Entities;

namespace Ordlist.Business.Printing
{
    public class DocxExportService
    {
        /// <summary>
        /// Xuất phiếu đặt món / báo giá ra file .docx thuần .NET bằng OpenXML SDK.
        /// Nếu người dùng cấu hình file mẫu .docx có chứa placeholder {TenQuan}, {TenKhach}...,
        /// hệ thống sẽ sao chép file mẫu và điền dữ liệu; ngược lại sẽ sinh biểu mẫu chuẩn đẹp tự động.
        /// </summary>
        public string ExportOrderToDocx(Order order, StoreSettings settings, string outputPath)
        {
            string? outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir))
                Directory.CreateDirectory(outDir);

            if (!string.IsNullOrWhiteSpace(settings.DocxTemplatePath) && File.Exists(settings.DocxTemplatePath))
            {
                File.Copy(settings.DocxTemplatePath, outputPath, overwrite: true);
                FillFromTemplate(outputPath, order, settings);
                return outputPath;
            }

            CreateStandardOrderDocx(outputPath, order, settings);
            return outputPath;
        }

        private static void FillFromTemplate(string filePath, Order order, StoreSettings settings)
        {
            var replacements = new Dictionary<string, string>
            {
                ["{TenQuan}"] = settings.StoreName,
                ["{DiaChiQuan}"] = settings.Address,
                ["{SdtQuan}"] = settings.Phone,
                ["{MaDon}"] = order.OrderCode,
                ["{TenKhach}"] = order.CustomerName,
                ["{SdtKhach}"] = order.CustomerPhone,
                ["{Ban}"] = order.TableOrAddress,
                ["{NgayDat}"] = order.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                ["{NgayGiao}"] = string.IsNullOrWhiteSpace(order.DeliveryDate) ? "Theo yêu cầu" : order.DeliveryDate,
                ["{TamTinh}"] = $"{order.Subtotal:N0} đ",
                ["{GiamGia}"] = order.DiscountAmount > 0 ? $"-{order.DiscountAmount:N0} đ ({order.DiscountPercent:0.##}%)" : "0 đ",
                ["{PhuPhi}"] = $"{order.Surcharge:N0} đ",
                ["{VAT}"] = $"{order.VatAmount:N0} đ ({order.VatPercent:0.##}%)",
                ["{TongTien}"] = $"{order.GrandTotal:N0} đ",
                ["{GhiChu}"] = order.Note
            };

            using var doc = WordprocessingDocument.Open(filePath, true);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return;

            foreach (var text in body.Descendants<Text>())
            {
                foreach (var kv in replacements)
                {
                    if (text.Text.Contains(kv.Key))
                        text.Text = text.Text.Replace(kv.Key, kv.Value);
                }
            }

            // Nếu trong bảng mẫu có dòng chứa {TenMon}, nhân bản dòng cho từng món
            var templateRow = body.Descendants<TableRow>()
                .FirstOrDefault(r => r.InnerText.Contains("{TenMon}"));
            if (templateRow != null && templateRow.Parent is Table table)
            {
                int stt = 1;
                foreach (var item in order.Items)
                {
                    var row = (TableRow)templateRow.CloneNode(true);
                    var rowMap = new Dictionary<string, string>
                    {
                        ["{STT}"] = stt.ToString(),
                        ["{TenMon}"] = item.ItemNameSnapshot,
                        ["{DVT}"] = item.UnitSnapshot,
                        ["{SoLuong}"] = item.Quantity.ToString(),
                        ["{DonGia}"] = $"{item.UnitPriceSnapshot:N0}",
                        ["{ThanhTien}"] = $"{item.LineTotal:N0}",
                        ["{GhiChuMon}"] = item.ItemNote
                    };
                    foreach (var t in row.Descendants<Text>())
                    {
                        foreach (var kv in rowMap)
                        {
                            if (t.Text.Contains(kv.Key))
                                t.Text = t.Text.Replace(kv.Key, kv.Value);
                        }
                    }
                    table.InsertBefore(row, templateRow);
                    stt++;
                }
                templateRow.Remove();
            }

            doc.MainDocumentPart?.Document.Save();
        }

        public static void CreateStandardOrderDocx(string outputPath, Order order, StoreSettings settings)
        {
            using var doc = WordprocessingDocument.Create(outputPath, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            // Header thông tin quán
            body.Append(CreateParagraph(settings.StoreName.ToUpperInvariant(), bold: true, fontSizeHalfPts: "32", center: true, colorHex: "1F4E79"));
            body.Append(CreateParagraph($"Địa chỉ: {settings.Address}  |  Hotline: {settings.Phone}", bold: false, fontSizeHalfPts: "20", center: true, colorHex: "555555"));
            body.Append(CreateParagraph("PHIẾU ĐẶT MÓN / BÁO GIÁ ĐƠN HÀNG", bold: true, fontSizeHalfPts: "28", center: true, colorHex: "C0392B"));
            body.Append(CreateParagraph($"Mã đơn: {order.OrderCode}   •   Ngày lập: {order.OrderDate:dd/MM/yyyy HH:mm}", bold: false, fontSizeHalfPts: "20", center: true));

            // Thông tin khách hàng
            body.Append(CreateParagraph($"Khách hàng: {order.CustomerName}    |    SĐT: {order.CustomerPhone}", bold: true, fontSizeHalfPts: "22"));
            body.Append(CreateParagraph($"Bàn / Địa chỉ giao: {order.TableOrAddress}    |    Thời gian giao/phục vụ: {(string.IsNullOrWhiteSpace(order.DeliveryDate) ? "Ngay" : order.DeliveryDate)}", bold: false, fontSizeHalfPts: "22"));
            if (!string.IsNullOrWhiteSpace(order.TemplateName))
                body.Append(CreateParagraph($"Thực đơn mẫu áp dụng: {order.TemplateName}", bold: false, fontSizeHalfPts: "20", colorHex: "2C3E50"));

            // Bảng danh sách món
            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 6, Color = "444444" },
                    new BottomBorder { Val = BorderValues.Single, Size = 6, Color = "444444" },
                    new LeftBorder { Val = BorderValues.Single, Size = 6, Color = "444444" },
                    new RightBorder { Val = BorderValues.Single, Size = 6, Color = "444444" },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "CCCCCC" },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "CCCCCC" }
                ),
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }
            ));

            table.Append(CreateTableRow(new[] { "STT", "Tên món", "ĐVT", "SL", "Đơn giá", "Thành tiền", "Ghi chú" }, isHeader: true));

            int stt = 1;
            foreach (var item in order.Items)
            {
                table.Append(CreateTableRow(new[]
                {
                    stt.ToString(),
                    item.ItemNameSnapshot,
                    item.UnitSnapshot,
                    item.Quantity.ToString(),
                    $"{item.UnitPriceSnapshot:N0}",
                    $"{item.LineTotal:N0}",
                    item.ItemNote ?? ""
                }, isHeader: false));
                stt++;
            }
            body.Append(table);

            // Tổng kết chi phí
            body.Append(CreateParagraph("", bold: false, fontSizeHalfPts: "12"));
            body.Append(CreateParagraph($"Tạm tính: {order.Subtotal:N0} đ", bold: false, fontSizeHalfPts: "22", right: true));
            if (order.DiscountAmount > 0)
                body.Append(CreateParagraph($"Giảm giá ({order.DiscountCode} - {order.DiscountPercent:0.##}%): -{order.DiscountAmount:N0} đ", bold: false, fontSizeHalfPts: "22", right: true));
            if (order.Surcharge > 0)
                body.Append(CreateParagraph($"Phụ phí: +{order.Surcharge:N0} đ", bold: false, fontSizeHalfPts: "22", right: true));
            body.Append(CreateParagraph($"Thuế VAT ({order.VatPercent:0.##}%): {order.VatAmount:N0} đ", bold: false, fontSizeHalfPts: "22", right: true));
            body.Append(CreateParagraph($"TỔNG THANH TOÁN: {order.GrandTotal:N0} đ", bold: true, fontSizeHalfPts: "26", right: true, colorHex: "C0392B"));

            if (!string.IsNullOrWhiteSpace(order.Note))
                body.Append(CreateParagraph($"Ghi chú đơn hàng: {order.Note}", bold: false, fontSizeHalfPts: "20", colorHex: "333333"));

            body.Append(CreateParagraph("Cảm ơn quý khách đã tin tưởng sử dụng dịch vụ!", bold: false, fontSizeHalfPts: "20", center: true, colorHex: "555555"));
            mainPart.Document.Save();
        }

        private static Paragraph CreateParagraph(string text, bool bold, string fontSizeHalfPts, bool center = false, bool right = false, string? colorHex = null)
        {
            var p = new Paragraph();
            var pPr = new ParagraphProperties(new SpacingBetweenLines { After = "100" });
            if (center) pPr.Append(new Justification { Val = JustificationValues.Center });
            else if (right) pPr.Append(new Justification { Val = JustificationValues.Right });
            p.Append(pPr);

            var rPr = new RunProperties(
                new RunFonts { Ascii = "Segoe UI", HighAnsi = "Segoe UI", ComplexScript = "Segoe UI" },
                new FontSize { Val = fontSizeHalfPts }
            );
            if (bold) rPr.Append(new Bold());
            if (!string.IsNullOrEmpty(colorHex)) rPr.Append(new Color { Val = colorHex });

            var run = new Run(rPr, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            p.Append(run);
            return p;
        }

        private static TableRow CreateTableRow(string[] cells, bool isHeader)
        {
            var row = new TableRow();
            foreach (var cellText in cells)
            {
                var cell = new TableCell();
                if (isHeader)
                {
                    cell.Append(new TableCellProperties(
                        new Shading { Val = ShadingPatternValues.Clear, Fill = "1F4E79" }
                    ));
                }
                cell.Append(CreateParagraph(cellText, bold: isHeader, fontSizeHalfPts: "20", center: isHeader, colorHex: isHeader ? "FFFFFF" : "000000"));
                row.Append(cell);
            }
            return row;
        }
    }
}
