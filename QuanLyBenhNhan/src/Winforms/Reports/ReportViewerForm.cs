using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Reports
{
    public partial class ReportViewerForm : Form
    {
        private readonly ReportService _reportService = ReportFactory.CreateService();
        private readonly ReportRequest _request;
        private ReportData? _data;
        private List<string> _printLines = new();
        private int _printLineIndex;

        public ReportViewerForm(ReportRequest request)
        {
            _request = request ?? throw new ArgumentNullException(nameof(request));
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
            {
                return;
            }

            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                var definition = ReportCatalog.Lay(_request.MaBaoCao);
                Text = $"Xem trước - {definition.TenBaoCao}";
                labelTieuDe.Text = definition.TenBaoCao;

                _data = _reportService.BuildData(_request);
                richTextBoxNoiDung.Text = ReportDocumentRenderer.BuildPlainText(_data);
                richTextBoxNoiDung.Select(0, 0);

                buttonIn.Enabled = true;
                buttonXuatPdf.Enabled = true;
                buttonXuatExcel.Enabled = true;
            }
            catch (ArgumentException ex)
            {
                HienThiLoi(ex.Message);
            }
            catch (SqlException ex)
            {
                HienThiLoi(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                HienThiLoi(ex.Message);
            }
            catch (Exception ex)
            {
                HienThiLoi(ex.Message);
            }
        }

        private void HienThiLoi(string message)
        {
            _data = null;
            buttonIn.Enabled = false;
            buttonXuatPdf.Enabled = false;
            buttonXuatExcel.Enabled = false;
            MessageBox.Show(message, "Không thể tạo báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonXuatPdf_Click(object? sender, EventArgs e)
        {
            if (_data is null)
            {
                return;
            }

            using SaveFileDialog dialog = TaoSaveDialog("PDF (*.pdf)|*.pdf", ".pdf", "Lưu báo cáo PDF");
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _reportService.ExportPdf(_request, dialog.FileName);
                MessageBox.Show($"Đã xuất file PDF:\n{dialog.FileName}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonXuatExcel_Click(object? sender, EventArgs e)
        {
            if (_data is null)
            {
                return;
            }

            using SaveFileDialog dialog = TaoSaveDialog("Excel (*.xlsx)|*.xlsx", ".xlsx", "Lưu báo cáo Excel");
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _reportService.ExportExcel(_request, dialog.FileName);
                MessageBox.Show($"Đã xuất file Excel:\n{dialog.FileName}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonIn_Click(object? sender, EventArgs e)
        {
            if (_data is null)
            {
                return;
            }

            try
            {
                _printLines = ChuanBiDongIn(ReportDocumentRenderer.BuildPlainText(_data, true));
                _printLineIndex = 0;

                using PrintDocument document = new PrintDocument();
                document.DocumentName = _data.TieuDe;
                document.PrintPage += Document_PrintPage;

                using PrintDialog dialog = new PrintDialog
                {
                    Document = document,
                    UseEXDialog = true
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                document.Print();
                _reportService.GhiNhatKyIn(_request, "IN");
                MessageBox.Show("Đã gửi lệnh in báo cáo.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidPrinterException ex)
            {
                MessageBox.Show(ex.Message, "Không thể in báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Không thể in báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Không thể in báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể in báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Document_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics is null)
            {
                e.HasMorePages = false;
                return;
            }

            using Font printFont = new Font("Consolas", 8.5f);
            using SolidBrush brush = new SolidBrush(Color.Black);
            float lineHeight = printFont.GetHeight(e.Graphics) + 1.5f;
            float y = e.MarginBounds.Top;

            while (_printLineIndex < _printLines.Count)
            {
                if (y + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                string line = _printLines[_printLineIndex];
                e.Graphics.DrawString(line, printFont, brush, e.MarginBounds.Left, y);
                y += lineHeight;
                _printLineIndex++;
            }

            e.HasMorePages = false;
        }

        private static List<string> ChuanBiDongIn(string noiDung)
        {
            List<string> ketQua = new();
            foreach (string dongGoc in noiDung.Replace("\r\n", "\n").Split('\n'))
            {
                string dong = dongGoc.TrimEnd();
                if (dong.Length <= 95)
                {
                    ketQua.Add(dong);
                    continue;
                }

                string conLai = dong;
                while (conLai.Length > 95)
                {
                    int cat = conLai.LastIndexOf(' ', 95);
                    if (cat < 40)
                    {
                        cat = 95;
                    }
                    ketQua.Add(conLai[..cat]);
                    conLai = conLai[cat..].TrimStart();
                }
                ketQua.Add(conLai);
            }
            return ketQua;
        }

        private SaveFileDialog TaoSaveDialog(string filter, string extension, string title)
        {
            string tenBaoCao = "BaoCao";
            try
            {
                tenBaoCao = ReportCatalog.Lay(_request.MaBaoCao).TenBaoCao;
            }
            catch (ArgumentException)
            {
            }

            string tenFile = $"{tenBaoCao}_{DateTime.Now:yyyyMMdd_HHmmss}";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                tenFile = tenFile.Replace(c, '_');
            }

            return new SaveFileDialog
            {
                Filter = filter,
                DefaultExt = extension.TrimStart('.'),
                AddExtension = true,
                OverwritePrompt = true,
                FileName = tenFile + extension,
                Title = title
            };
        }

        private void buttonDong_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
