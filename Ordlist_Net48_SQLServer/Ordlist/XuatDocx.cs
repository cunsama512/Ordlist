using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace Ordlist
{
    /// <summary>
    /// Xuất phiếu đặt món / báo giá định dạng .docx thuần .NET (OpenXML WordprocessingML)
    /// Không cần cài Microsoft Word, không phụ thuộc gói NuGet ngoài.
    /// </summary>
    public class XuatDocx
    {
        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return SecurityElement.Escape(s);
        }

        private static string MakePara(string text, bool bold, int fontSizeHalfPt, string align)
        {
            string jc = string.IsNullOrEmpty(align) ? "" : "<w:jc w:val=\"" + align + "\"/>";
            string b = bold ? "<w:b/>" : "";
            return "<w:p><w:pPr>" + jc + "</w:pPr><w:r><w:rPr><w:rFonts w:ascii=\"Segoe UI\" w:hAnsi=\"Segoe UI\"/>" +
                   b + "<w:sz w:val=\"" + fontSizeHalfPt + "\"/></w:rPr><w:t xml:space=\"preserve\">" +
                   Esc(text) + "</w:t></w:r></w:p>";
        }

        private static string MakeCell(string text, bool bold, bool header)
        {
            string shd = header ? "<w:shd w:val=\"clear\" w:fill=\"0066CC\"/>" : "";
            string color = header ? "<w:color w:val=\"FFFFFF\"/>" : "";
            string b = bold ? "<w:b/>" : "";
            return "<w:tc><w:tcPr>" + shd + "</w:tcPr><w:p><w:r><w:rPr><w:rFonts w:ascii=\"Segoe UI\" w:hAnsi=\"Segoe UI\"/>" +
                   b + color + "<w:sz w:val=\"20\"/></w:rPr><w:t xml:space=\"preserve\">" + Esc(text) +
                   "</w:t></w:r></w:p></w:tc>";
        }

        public static void XuatPhieuDatMon(
            string outputPath, string tenQuan, string diaChiQuan, string sdtQuan,
            string maDon, string tenKhach, string sdtKhach, string banDiaChi, DateTime ngayLap,
            decimal tamTinh, decimal tienGiamGia, decimal phuPhi, decimal phanTramVAT, decimal tienVAT, decimal tongThanhToan,
            string ghiChu, DataTable dtChiTiet)
        {
            StringBuilder body = new StringBuilder();
            body.Append(MakePara(tenQuan.ToUpper(), true, 32, "center"));
            body.Append(MakePara("Địa chỉ: " + diaChiQuan + "  |  SĐT: " + sdtQuan, false, 20, "center"));
            body.Append(MakePara("PHIẾU ĐẶT MÓN / BÁO GIÁ ĐƠN HÀNG", true, 28, "center"));
            body.Append(MakePara("Mã đơn: " + maDon + "  -  Ngày lập: " + ngayLap.ToString("dd/MM/yyyy HH:mm"), false, 20, "center"));
            body.Append(MakePara("Khách hàng: " + tenKhach + "  |  SĐT: " + sdtKhach, true, 22, "left"));
            body.Append(MakePara("Bàn / Địa chỉ: " + banDiaChi, false, 22, "left"));

            body.Append("<w:tbl><w:tblPr><w:tblW w:w=\"5000\" w:type=\"pct\"/><w:tblBorders>" +
                        "<w:top w:val=\"single\" w:sz=\"6\" w:color=\"444444\"/>" +
                        "<w:bottom w:val=\"single\" w:sz=\"6\" w:color=\"444444\"/>" +
                        "<w:left w:val=\"single\" w:sz=\"6\" w:color=\"444444\"/>" +
                        "<w:right w:val=\"single\" w:sz=\"6\" w:color=\"444444\"/>" +
                        "<w:insideH w:val=\"single\" w:sz=\"4\" w:color=\"CCCCCC\"/>" +
                        "<w:insideV w:val=\"single\" w:sz=\"4\" w:color=\"CCCCCC\"/>" +
                        "</w:tblBorders></w:tblPr>");

            body.Append("<w:tr>");
            body.Append(MakeCell("STT", true, true));
            body.Append(MakeCell("Tên món", true, true));
            body.Append(MakeCell("ĐVT", true, true));
            body.Append(MakeCell("SL", true, true));
            body.Append(MakeCell("Đơn giá", true, true));
            body.Append(MakeCell("Thành tiền", true, true));
            body.Append(MakeCell("Ghi chú", true, true));
            body.Append("</w:tr>");

            for (int i = 0; i < dtChiTiet.Rows.Count; i++)
            {
                DataRow r = dtChiTiet.Rows[i];
                decimal gia = Convert.ToDecimal(r["DonGiaLuu"]);
                decimal tt = Convert.ToDecimal(r["ThanhTien"]);
                body.Append("<w:tr>");
                body.Append(MakeCell((i + 1).ToString(), false, false));
                body.Append(MakeCell(r["TenMonLuu"].ToString(), false, false));
                body.Append(MakeCell(r["DonViTinhLuu"].ToString(), false, false));
                body.Append(MakeCell(r["SoLuong"].ToString(), false, false));
                body.Append(MakeCell(string.Format("{0:N0}", gia), false, false));
                body.Append(MakeCell(string.Format("{0:N0}", tt), false, false));
                body.Append(MakeCell(r["GhiChuMon"].ToString(), false, false));
                body.Append("</w:tr>");
            }
            body.Append("</w:tbl>");

            body.Append(MakePara("", false, 12, "left"));
            body.Append(MakePara("Tạm tính: " + string.Format("{0:N0} đ", tamTinh), false, 22, "right"));
            if (tienGiamGia > 0)
                body.Append(MakePara("Giảm giá: -" + string.Format("{0:N0} đ", tienGiamGia), false, 22, "right"));
            if (phuPhi > 0)
                body.Append(MakePara("Phụ phí: +" + string.Format("{0:N0} đ", phuPhi), false, 22, "right"));
            body.Append(MakePara("Thuế VAT (" + phanTramVAT.ToString("0.##") + "%): " + string.Format("{0:N0} đ", tienVAT), false, 22, "right"));
            body.Append(MakePara("TỔNG THANH TOÁN: " + string.Format("{0:N0} đ", tongThanhToan), true, 26, "right"));
            if (!string.IsNullOrEmpty(ghiChu))
                body.Append(MakePara("Ghi chú: " + ghiChu, false, 20, "left"));

            string documentXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:body>" + body.ToString() + "</w:body></w:document>";

            string contentTypesXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
                "</Types>";

            string relsXml =
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
                "</Relationships>";

            if (File.Exists(outputPath)) File.Delete(outputPath);
            using (ZipArchive zip = ZipFile.Open(outputPath, ZipArchiveMode.Create))
            {
                WriteEntry(zip, "[Content_Types].xml", contentTypesXml);
                WriteEntry(zip, "_rels/.rels", relsXml);
                WriteEntry(zip, "word/document.xml", documentXml);
            }
        }

        private static void WriteEntry(ZipArchive zip, string entryName, string content)
        {
            ZipArchiveEntry entry = zip.CreateEntry(entryName);
            using (StreamWriter sw = new StreamWriter(entry.Open(), new UTF8Encoding(false)))
            {
                sw.Write(content);
            }
        }
    }
}
