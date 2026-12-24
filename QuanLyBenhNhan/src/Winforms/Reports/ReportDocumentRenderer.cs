using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QuanLyBenhNhan.Winforms.Reports
{
    internal static class ReportDocumentRenderer
    {
        public static void GeneratePdf(ReportData data, string filePath)
        {
            if (data is null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Đường dẫn file PDF không được bỏ trống");
            }

            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;

            using MemoryStream stream = new MemoryStream();
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(32);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9).FontColor(Colors.Black));
                    page.Header().Element(header => ComposeHeader(header, data));
                    page.Content().PaddingTop(10).Element(content => ComposeContent(content, data));
                    page.Footer().Element(footer => ComposeFooter(footer, data));
                });
            }).GeneratePdf(stream);

            File.WriteAllBytes(Path.GetFullPath(filePath), stream.ToArray());
        }

        public static void GenerateExcel(ReportData data, string filePath)
        {
            if (data is null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Đường dẫn file Excel không được bỏ trống");
            }

            using XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet ws = workbook.Worksheets.Add("BaoCao");

            int maxCols = Math.Max(2, data.Bang.Count == 0
                ? 2
                : data.Bang.Max(b => Math.Max(b.Cot.Count, b.DongTong?.Length ?? 0)));

            int row = 1;
            ws.Cell(row, 1).SetValue(ReportCatalog.TenBenhVien);
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;
            row++;
            ws.Cell(row, 1).SetValue(ReportCatalog.DiaChiBenhVien);
            row++;
            ws.Cell(row, 1).SetValue(ReportCatalog.DienThoaiBenhVien);
            row += 2;

            ws.Cell(row, 1).SetValue(data.TieuDe);
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 16;
            row++;
            if (!string.IsNullOrWhiteSpace(data.ThongTinLoc))
            {
                ws.Cell(row, 1).SetValue(data.ThongTinLoc);
                ws.Cell(row, 1).Style.Font.Italic = true;
                row++;
            }
            ws.Cell(row, 1).SetValue($"Ngày in: {ReportFormat.NgayGio(data.NgayIn)} - Người lập: {data.NguoiLap}");
            row += 2;

            foreach (var info in data.ThongTin)
            {
                ws.Cell(row, 1).SetValue(info.Nhan);
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Cell(row, 2).SetValue(info.GiaTri);
                if (maxCols > 2 && info.GiaTri.Length > 40)
                {
                    // Giữ toàn bộ nội dung trong ô, bật wrap để dễ đọc.
                    ws.Cell(row, 2).Style.Alignment.WrapText = true;
                }
                row++;
            }
            row++;

            foreach (var table in data.Bang)
            {
                int colCount = Math.Max(table.Cot.Count, table.DongTong?.Length ?? 0);
                if (colCount == 0)
                {
                    continue;
                }
                if (!string.IsNullOrWhiteSpace(table.TieuDe))
                {
                    ws.Cell(row, 1).SetValue(table.TieuDe);
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    row++;
                }

                int startHeaderRow = row;
                for (int c = 0; c < table.Cot.Count; c++)
                {
                    var cell = ws.Cell(row, c + 1);
                    cell.SetValue(table.Cot[c]);
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.WrapText = true;
                }
                row++;

                foreach (var dong in table.Dong)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        var cell = ws.Cell(row, c + 1);
                        cell.SetValue(c < dong.Length ? dong[c] : "");
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        if (table.CanPhai is not null && c < table.CanPhai.Length && table.CanPhai[c])
                        {
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }
                    }
                    row++;
                }

                if (table.DongTong is not null)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        var cell = ws.Cell(row, c + 1);
                        cell.SetValue(c < table.DongTong.Length ? table.DongTong[c] : "");
                        cell.Style.Font.Bold = true;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(235, 240, 239);
                        if (table.CanPhai is not null && c < table.CanPhai.Length && table.CanPhai[c])
                        {
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }
                    }
                    row++;
                }

                // Ghi Chú không cần merge; giữ dòng trống phân cách.
                row++;
            }

            foreach (var ghiChu in data.GhiChu)
            {
                ws.Cell(row, 1).SetValue(ghiChu);
                ws.Cell(row, 1).Style.Font.Italic = true;
                row++;
            }

            try
            {
                ws.Columns().AdjustToContents();
                foreach (var column in ws.ColumnsUsed())
                {
                    if (column.Width > 60)
                    {
                        column.Width = 60;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi tự động căn độ rộng cột.
            }

            using MemoryStream stream = new MemoryStream();
            workbook.SaveAs(stream);
            File.WriteAllBytes(Path.GetFullPath(filePath), stream.ToArray());
        }

        public static string BuildPlainText(ReportData data, bool forPrint = false)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(ReportCatalog.TenBenhVien);
            sb.AppendLine(ReportCatalog.DiaChiBenhVien);
            sb.AppendLine(ReportCatalog.DienThoaiBenhVien);
            sb.AppendLine();
            sb.AppendLine(data.TieuDe);
            if (!string.IsNullOrWhiteSpace(data.ThongTinLoc))
            {
                sb.AppendLine(data.ThongTinLoc);
            }
            sb.AppendLine($"Ngày in: {ReportFormat.NgayGio(data.NgayIn)} - Người lập: {data.NguoiLap}");
            sb.AppendLine();

            foreach (var info in data.ThongTin)
            {
                sb.AppendLine($"{info.Nhan,-28}: {info.GiaTri}");
            }

            foreach (var table in data.Bang)
            {
                sb.AppendLine();
                if (!string.IsNullOrWhiteSpace(table.TieuDe))
                {
                    sb.AppendLine(table.TieuDe);
                }

                var rows = new List<string[]>();
                rows.Add(table.Cot.ToArray());
                rows.AddRange(table.Dong);
                if (table.DongTong is not null)
                {
                    rows.Add(table.DongTong);
                }

                int colCount = rows.Max(r => r.Length);
                int[] widths = new int[colCount];
                for (int c = 0; c < colCount; c++)
                {
                    widths[c] = rows.Max(r => (c < r.Length ? r[c] : "").Length);
                    widths[c] = Math.Max(widths[c], 4);
                }

                int maxLine = forPrint ? 95 : 150;
                int total = widths.Sum() + (colCount - 1) * 2;
                if (total > maxLine)
                {
                    double scale = (double)maxLine / total;
                    for (int c = 0; c < colCount; c++)
                    {
                        widths[c] = Math.Max(4, (int)(widths[c] * scale));
                    }
                }

                foreach (var r in rows)
                {
                    var parts = new List<string>();
                    for (int c = 0; c < colCount; c++)
                    {
                        string value = c < r.Length ? r[c] : "";
                        if (value.Length > widths[c])
                        {
                            value = value.Substring(0, Math.Max(1, widths[c] - 1)) + "…";
                        }

                        bool canPhai = table.CanPhai is not null && c < table.CanPhai.Length && table.CanPhai[c];
                        parts.Add(canPhai ? value.PadLeft(widths[c]) : value.PadRight(widths[c]));
                    }
                    sb.AppendLine(string.Join("  ", parts));
                }
            }

            if (data.GhiChu.Count > 0)
            {
                sb.AppendLine();
                foreach (var ghiChu in data.GhiChu)
                {
                    sb.AppendLine(ghiChu);
                }
            }

            if (!forPrint)
            {
                return sb.ToString();
            }

            return sb.ToString();
        }

        private static void ComposeHeader(IContainer container, ReportData data)
        {
            container.Column(col =>
            {
                col.Item().AlignCenter().Text(ReportCatalog.TenBenhVien).Bold().FontSize(13);
                col.Item().AlignCenter().Text(ReportCatalog.DiaChiBenhVien).FontSize(8);
                col.Item().AlignCenter().Text(ReportCatalog.DienThoaiBenhVien).FontSize(8);
                col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Medium);
            });
        }

        private static void ComposeContent(IContainer container, ReportData data)
        {
            container.Column(col =>
            {
                col.Item().AlignCenter().Text(data.TieuDe).Bold().FontSize(15);
                if (!string.IsNullOrWhiteSpace(data.ThongTinLoc))
                {
                    col.Item().AlignCenter().Text(data.ThongTinLoc).Italic().FontSize(9);
                }
                col.Item().AlignCenter()
                    .Text($"Ngày in: {ReportFormat.NgayGio(data.NgayIn)} - Người lập: {data.NguoiLap}")
                    .FontSize(8);

                if (data.ThongTin.Count > 0)
                {
                    col.Item().PaddingTop(8).Table(infoTable =>
                    {
                        infoTable.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(135);
                            columns.RelativeColumn();
                        });

                        foreach (var info in data.ThongTin)
                        {
                            infoTable.Cell().PaddingVertical(1.5f).Text(info.Nhan).Bold().FontSize(9);
                            infoTable.Cell().PaddingVertical(1.5f).Text(info.GiaTri).FontSize(9);
                        }
                    });
                }

                foreach (var table in data.Bang)
                {
                    col.Item().PaddingTop(10).Element(t => ComposeTable(t, table));
                }

                if (data.GhiChu.Count > 0)
                {
                    col.Item().PaddingTop(10).Column(note =>
                    {
                        foreach (var ghiChu in data.GhiChu)
                        {
                            note.Item().Text(ghiChu).Italic().FontSize(8);
                        }
                    });
                }
            });
        }

        private static void ComposeTable(IContainer container, ReportTable table)
        {
            container.Column(col =>
            {
                if (!string.IsNullOrWhiteSpace(table.TieuDe))
                {
                    col.Item().PaddingBottom(4).Text(table.TieuDe).Bold().FontSize(10);
                }

                int soCot = Math.Max(table.Cot.Count, table.DongTong?.Length ?? 0);
                if (soCot == 0)
                {
                    return;
                }

                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(columns =>
                    {
                        for (int c = 0; c < soCot; c++)
                        {
                            float width = table.DoRong is not null && c < table.DoRong.Length && table.DoRong[c] > 0
                                ? table.DoRong[c]
                                : 1f;
                            columns.RelativeColumn(width);
                        }
                    });

                    t.Header(header =>
                    {
                        for (int c = 0; c < soCot; c++)
                        {
                            string tieuDe = c < table.Cot.Count ? table.Cot[c] : "";
                            header.Cell()
                                .Background(Colors.Grey.Lighten2)
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Medium)
                                .PaddingVertical(3)
                                .PaddingHorizontal(3)
                                .AlignMiddle()
                                .Text(tieuDe)
                                .Bold()
                                .FontSize(8);
                        }
                    });

                    foreach (var dong in table.Dong)
                    {
                        for (int c = 0; c < soCot; c++)
                        {
                            string value = c < dong.Length ? dong[c] : "";
                            var cell = t.Cell()
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Lighten1)
                                .PaddingVertical(2.5f)
                                .PaddingHorizontal(3)
                                .AlignMiddle();
                            if (table.CanPhai is not null && c < table.CanPhai.Length && table.CanPhai[c])
                            {
                                cell = cell.AlignRight();
                            }
                            cell.Text(value).FontSize(8);
                        }
                    }

                    if (table.DongTong is not null)
                    {
                        for (int c = 0; c < soCot; c++)
                        {
                            string value = c < table.DongTong.Length ? table.DongTong[c] : "";
                            var cell = t.Cell()
                                .Background(Colors.Grey.Lighten3)
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Medium)
                                .PaddingVertical(3)
                                .PaddingHorizontal(3)
                                .AlignMiddle();
                            if (table.CanPhai is not null && c < table.CanPhai.Length && table.CanPhai[c])
                            {
                                cell = cell.AlignRight();
                            }
                            cell.Text(value).Bold().FontSize(8);
                        }
                    }
                });
            });
        }

        private static void ComposeFooter(IContainer container, ReportData data)
        {
            container.BorderTop(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text($"Ngày in: {ReportFormat.NgayGio(data.NgayIn)} - Người lập: {data.NguoiLap}")
                    .FontSize(7).FontColor(Colors.Grey.Darken1);

                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.Span("Trang ").FontSize(7);
                    text.CurrentPageNumber().FontSize(7);
                    text.Span(" / ").FontSize(7);
                    text.TotalPages().FontSize(7);
                });
            });
        }
    }
}
