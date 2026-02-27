using _3_VitourProject.Services.ReservationService;
using _3_VitourProject.Services.TourServices;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Xml.Linq;

namespace _3_VitourProject.Controllers
{
    public class AdminReportController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITourService _tourService;

        public AdminReportController(IReservationService reservationService, ITourService tourService)
        {
            _reservationService = reservationService;
            _tourService = tourService;
        }
        private Font GetFont(int style = Font.NORMAL, float size = 9f, BaseColor color = null)
        {
            color ??= BaseColor.DarkGray;

            // Windows'ta Arial, Linux'ta DejaVu kullan
            string[] fontPaths = {
        @"C:\Windows\Fonts\arial.ttf",
        @"C:\Windows\Fonts\Arial.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf"
    };

            foreach (var path in fontPaths)
            {
                if (System.IO.File.Exists(path))
                {
                    var baseFont = BaseFont.CreateFont(path, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    return new Font(baseFont, size, style, color);
                }
            }

            // Hiçbiri bulunamazsa fallback
            return FontFactory.GetFont(FontFactory.HELVETICA, size, style, color);
        }
        public IActionResult Index() => View();

        // ══════════════════════════════════════
        // REZERVASYON — EXCEL
        // ══════════════════════════════════════
        public async Task<IActionResult> ReservationExcel()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tours = await _tourService.GetAllTourAsync();
            foreach (var r in reservations)
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Rezervasyonlar");

            // Başlık stili
            var headerStyle = ws.Range("A1:G1").Style;
            headerStyle.Fill.BackgroundColor = XLColor.FromHtml("#3a9c3f");
            headerStyle.Font.FontColor = XLColor.White;
            headerStyle.Font.Bold = true;
            headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Başlıklar
            string[] headers = { "Ad Soyad", "E-posta", "Telefon", "Şehir/Ülke", "Tur", "Kişi Sayısı", "Toplam Fiyat", "Rezervasyon Kodu", "Tarih" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            // Veri
            int row = 2;
            foreach (var r in reservations)
            {
                ws.Cell(row, 1).Value = r.NameSurname;
                ws.Cell(row, 2).Value = r.Email;
                ws.Cell(row, 3).Value = r.Phone;
                ws.Cell(row, 4).Value = $"{r.City}, {r.Country}";
                ws.Cell(row, 5).Value = r.TourName;
                ws.Cell(row, 6).Value = r.PersonCount;
                ws.Cell(row, 7).Value = (double)r.TotalPrice;
                ws.Cell(row, 7).Style.NumberFormat.Format = "$#,##0.00";
                ws.Cell(row, 8).Value = r.ReservationCode;
                ws.Cell(row, 9).Value = r.ReservationDate.ToString("dd.MM.yyyy");

                if (row % 2 == 0)
                    ws.Range(row, 1, row, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8fafc");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Rezervasyonlar_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        // ══════════════════════════════════════
        // REZERVASYON — PDF
        // ══════════════════════════════════════
        public async Task<IActionResult> ReservationPdf()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tours = await _tourService.GetAllTourAsync();
            foreach (var r in reservations)
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 30f, 20f);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            // Font
            var titleFont = GetFont(Font.BOLD, 16f, new BaseColor(58, 156, 63));
            var headerFont = GetFont(Font.BOLD, 9f, BaseColor.White);
            var cellFont = GetFont(Font.NORMAL, 8f, BaseColor.DarkGray);
            var subFont = GetFont(Font.NORMAL, 10f, BaseColor.Gray);

            // Başlık
            doc.Add(new Paragraph("Rezervasyon Listesi", titleFont) { SpacingAfter = 4f });
            doc.Add(new Paragraph($"Oluşturulma: {DateTime.Now:dd MMMM yyyy HH:mm}", subFont) { SpacingAfter = 16f });

            // Tablo
            var table = new PdfPTable(7) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 18f, 18f, 12f, 14f, 12f, 14f, 12f });

            var headerBg = new BaseColor(58, 156, 63);
            string[] cols = { "Ad Soyad", "E-posta", "Telefon", "Tur", "Kişi", "Toplam", "Kod" };
            foreach (var col in cols)
            {
                var cell = new PdfPCell(new Phrase(col, headerFont))
                {
                    BackgroundColor = headerBg,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 7f,
                    BorderColor = BaseColor.White
                };
                table.AddCell(cell);
            }

            bool alt = false;
            var altBg = new BaseColor(248, 250, 252);
            foreach (var r in reservations)
            {
                var bg = alt ? altBg : BaseColor.White;
                void AddCell(string text)
                {
                    table.AddCell(new PdfPCell(new Phrase(text, cellFont))
                    {
                        BackgroundColor = bg,
                        Padding = 6f,
                        BorderColor = new BaseColor(226, 232, 240)
                    });
                }
                AddCell(r.NameSurname ?? "");
                AddCell(r.Email ?? "");
                AddCell(r.Phone ?? "");
                AddCell(r.TourName ?? "");
                AddCell(r.PersonCount.ToString());
                AddCell($"${r.TotalPrice:N0}");
                AddCell(r.ReservationCode ?? "");
                alt = !alt;
            }

            doc.Add(table);
            doc.Close();

            return File(ms.ToArray(), "application/pdf",
                $"Rezervasyonlar_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // ══════════════════════════════════════
        // TUR LİSTESİ — EXCEL
        // ══════════════════════════════════════
        public async Task<IActionResult> TourExcel()
        {
            var tours = await _tourService.GetAllTourAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Turlar");

            var headerStyle = ws.Range("A1:F1").Style;
            headerStyle.Fill.BackgroundColor = XLColor.FromHtml("#3a9c3f");
            headerStyle.Font.FontColor = XLColor.White;
            headerStyle.Font.Bold = true;

            string[] headers = { "Tur Adı", "Gün Sayısı", "Kapasite", "Fiyat", "Durum", "Etiket" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            int row = 2;
            foreach (var t in tours)
            {
                ws.Cell(row, 1).Value = t.Title;
                ws.Cell(row, 2).Value = t.DayCount;
                ws.Cell(row, 3).Value = t.Capacity;
                ws.Cell(row, 4).Value = (double)t.Price;
                ws.Cell(row, 4).Style.NumberFormat.Format = "$#,##0.00";
                ws.Cell(row, 5).Value = t.IsStatus ? "Aktif" : "Pasif";
                ws.Cell(row, 6).Value = t.Badge;

                if (row % 2 == 0)
                    ws.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8fafc");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"TurListesi_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        // ══════════════════════════════════════
        // TUR LİSTESİ — PDF
        // ══════════════════════════════════════
        public async Task<IActionResult> TourPdf()
        {
            var tours = await _tourService.GetAllTourAsync();

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4, 20f, 20f, 30f, 20f);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            // YENİ
            var titleFont = GetFont(Font.BOLD, 16f, new BaseColor(58, 156, 63));
            var headerFont = GetFont(Font.BOLD, 9f, BaseColor.White);
            var cellFont = GetFont(Font.NORMAL, 8f, BaseColor.DarkGray);
            var subFont = GetFont(Font.NORMAL, 10f, BaseColor.Gray);

            doc.Add(new Paragraph("Tur Listesi", titleFont) { SpacingAfter = 4f });
            doc.Add(new Paragraph($"Oluşturulma: {DateTime.Now:dd MMMM yyyy HH:mm}", subFont) { SpacingAfter = 16f });

            var table = new PdfPTable(5) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 35f, 15f, 15f, 20f, 15f });

            var headerBg = new BaseColor(58, 156, 63);
            foreach (var col in new[] { "Tur Adı", "Gün", "Kapasite", "Fiyat", "Durum" })
            {
                table.AddCell(new PdfPCell(new Phrase(col, headerFont))
                {
                    BackgroundColor = headerBg,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 7f,
                    BorderColor = BaseColor.White
                });
            }

            bool alt = false;
            var altBg = new BaseColor(248, 250, 252);
            foreach (var t in tours)
            {
                var bg = alt ? altBg : BaseColor.White;
                void AddCell(string text, int align = Element.ALIGN_LEFT)
                {
                    table.AddCell(new PdfPCell(new Phrase(text, cellFont))
                    {
                        BackgroundColor = bg,
                        Padding = 6f,
                        HorizontalAlignment = align,
                        BorderColor = new BaseColor(226, 232, 240)
                    });
                }
                AddCell(t.Title ?? "");
                AddCell($"{t.DayCount} Gün", Element.ALIGN_CENTER);
                AddCell(t.Capacity.ToString(), Element.ALIGN_CENTER);
                AddCell($"${t.Price:N0}", Element.ALIGN_RIGHT);
                AddCell(t.IsStatus ? "Aktif" : "Pasif", Element.ALIGN_CENTER);
                alt = !alt;
            }

            doc.Add(table);
            doc.Close();

            return File(ms.ToArray(), "application/pdf",
                $"TurListesi_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // ══════════════════════════════════════
        // GELİR ÖZETİ — EXCEL
        // ══════════════════════════════════════
        public async Task<IActionResult> RevenueExcel()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tours = await _tourService.GetAllTourAsync();
            foreach (var r in reservations)
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Gelir Özeti");

            // Genel özet
            ws.Cell("A1").Value = "Toplam Rezervasyon";
            ws.Cell("B1").Value = reservations.Count;
            ws.Cell("A2").Value = "Toplam Gelir";
            ws.Cell("B2").Value = (double)reservations.Sum(r => r.TotalPrice);
            ws.Cell("B2").Style.NumberFormat.Format = "$#,##0.00";
            ws.Cell("A3").Value = "Toplam Kişi";
            ws.Cell("B3").Value = reservations.Sum(r => r.PersonCount);
            ws.Cell("A4").Value = "Ort. Rezervasyon Değeri";
            ws.Cell("B4").Value = reservations.Any() ? (double)(reservations.Sum(r => r.TotalPrice) / reservations.Count) : 0;
            ws.Cell("B4").Style.NumberFormat.Format = "$#,##0.00";

            ws.Range("A1:A4").Style.Font.Bold = true;
            ws.Range("A1:B4").Style.Fill.BackgroundColor = XLColor.FromHtml("#f0fdf4");

            // Tura göre gelir tablosu
            ws.Cell("A6").Value = "Tura Göre Gelir Dağılımı";
            ws.Cell("A6").Style.Font.Bold = true;
            ws.Cell("A6").Style.Font.FontSize = 13;
            ws.Cell("A6").Style.Font.FontColor = XLColor.FromHtml("#3a9c3f");

            string[] headers = { "Tur Adı", "Rezervasyon Sayısı", "Toplam Kişi", "Toplam Gelir", "Ort. Gelir" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(7, i + 1);
                cell.Value = headers[i];
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#3a9c3f");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Font.Bold = true;
            }

            var grouped = reservations.GroupBy(r => r.TourName)
                .Select(g => new {
                    TourName = g.Key,
                    Count = g.Count(),
                    TotalPerson = g.Sum(r => r.PersonCount),
                    Revenue = g.Sum(r => r.TotalPrice),
                    AvgRevenue = g.Average(r => r.TotalPrice)
                }).OrderByDescending(g => g.Revenue).ToList();

            int row = 8;
            foreach (var g in grouped)
            {
                ws.Cell(row, 1).Value = g.TourName;
                ws.Cell(row, 2).Value = g.Count;
                ws.Cell(row, 3).Value = g.TotalPerson;
                ws.Cell(row, 4).Value = (double)g.Revenue;
                ws.Cell(row, 4).Style.NumberFormat.Format = "$#,##0.00";
                ws.Cell(row, 5).Value = (double)g.AvgRevenue;
                ws.Cell(row, 5).Style.NumberFormat.Format = "$#,##0.00";

                if (row % 2 == 0)
                    ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8fafc");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"GelirOzeti_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        // ══════════════════════════════════════
        // GELİR ÖZETİ — PDF
        // ══════════════════════════════════════
        public async Task<IActionResult> RevenuePdf()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tours = await _tourService.GetAllTourAsync();
            foreach (var r in reservations)
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4, 30f, 30f, 40f, 30f);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            var green = new BaseColor(58, 156, 63);
            var titleFont = GetFont(Font.BOLD, 16f, new BaseColor(58, 156, 63));
            var headerFont = GetFont(Font.BOLD, 9f, BaseColor.White);
            var cellFont = GetFont(Font.NORMAL, 8f, BaseColor.DarkGray);
            var subFont = GetFont(Font.NORMAL, 10f, BaseColor.Gray);
            var boldFont = GetFont(Font.BOLD, 10f, BaseColor.DarkGray);
            var sectionFont = GetFont(Font.BOLD, 12f, green);

            doc.Add(new Paragraph("Gelir Özeti Raporu", titleFont) { SpacingAfter = 4f });
            doc.Add(new Paragraph($"Oluşturulma: {DateTime.Now:dd MMMM yyyy HH:mm}", subFont) { SpacingAfter = 20f });

            // Özet kutuları
            var summaryTable = new PdfPTable(4) { WidthPercentage = 100, SpacingAfter = 20f };
            void AddSummaryCell(string label, string value)
            {
                var cell = new PdfPCell
                {
                    BackgroundColor = new BaseColor(240, 253, 244),
                    Padding = 12f,
                    BorderColor = new BaseColor(58, 156, 63),
                    BorderWidth = 1.5f
                };
                cell.AddElement(new Paragraph(label, subFont));
                cell.AddElement(new Paragraph(value, boldFont));
                summaryTable.AddCell(cell);
            }

            AddSummaryCell("Toplam Rezervasyon", reservations.Count.ToString());
            AddSummaryCell("Toplam Gelir", $"${reservations.Sum(r => r.TotalPrice):N0}");
            AddSummaryCell("Toplam Kişi", reservations.Sum(r => r.PersonCount).ToString());
            AddSummaryCell("Ort. Değer",
                reservations.Any() ? $"${reservations.Average(r => r.TotalPrice):N0}" : "$0");

            doc.Add(summaryTable);
            doc.Add(new Paragraph("Tura Göre Gelir Dağılımı", sectionFont) { SpacingAfter = 10f });

            var table = new PdfPTable(4) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 40f, 20f, 20f, 20f });

            foreach (var col in new[] { "Tur Adı", "Rezervasyon", "Toplam Kişi", "Toplam Gelir" })
            {
                table.AddCell(new PdfPCell(new Phrase(col, headerFont))
                {
                    BackgroundColor = green,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 7f,
                    BorderColor = BaseColor.White
                });
            }

            var grouped = reservations.GroupBy(r => r.TourName)
                .Select(g => new {
                    TourName = g.Key,
                    Count = g.Count(),
                    Person = g.Sum(r => r.PersonCount),
                    Revenue = g.Sum(r => r.TotalPrice)
                }).OrderByDescending(g => g.Revenue).ToList();

            bool alt = false;
            var altBg = new BaseColor(248, 250, 252);
            foreach (var g in grouped)
            {
                var bg = alt ? altBg : BaseColor.White;
                void AddCell(string text, int align = Element.ALIGN_LEFT)
                {
                    table.AddCell(new PdfPCell(new Phrase(text, cellFont))
                    {
                        BackgroundColor = bg,
                        Padding = 6f,
                        HorizontalAlignment = align,
                        BorderColor = new BaseColor(226, 232, 240)
                    });
                }
                AddCell(g.TourName);
                AddCell(g.Count.ToString(), Element.ALIGN_CENTER);
                AddCell(g.Person.ToString(), Element.ALIGN_CENTER);
                AddCell($"${g.Revenue:N0}", Element.ALIGN_RIGHT);
                alt = !alt;
            }

            doc.Add(table);
            doc.Close();

            return File(ms.ToArray(), "application/pdf",
                $"GelirOzeti_{DateTime.Now:yyyyMMdd}.pdf");
        }
        
    }
}


