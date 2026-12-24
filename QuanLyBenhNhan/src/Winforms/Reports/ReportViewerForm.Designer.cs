namespace QuanLyBenhNhan.Winforms.Reports
{
    partial class ReportViewerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            labelTieuDe = new Label();
            buttonIn = new Button();
            buttonXuatPdf = new Button();
            buttonXuatExcel = new Button();
            buttonDong = new Button();
            richTextBoxNoiDung = new RichTextBox();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(labelTieuDe);
            panelTop.Controls.Add(buttonIn);
            panelTop.Controls.Add(buttonXuatPdf);
            panelTop.Controls.Add(buttonXuatExcel);
            panelTop.Controls.Add(buttonDong);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1100, 68);
            panelTop.TabIndex = 0;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 18);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(200, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Xem trước báo cáo";
            // 
            // buttonIn
            // 
            buttonIn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonIn.Location = new Point(650, 18);
            buttonIn.Name = "buttonIn";
            buttonIn.Size = new Size(100, 34);
            buttonIn.TabIndex = 1;
            buttonIn.Text = "In";
            buttonIn.UseVisualStyleBackColor = true;
            buttonIn.Click += buttonIn_Click;
            // 
            // buttonXuatPdf
            // 
            buttonXuatPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonXuatPdf.Location = new Point(758, 18);
            buttonXuatPdf.Name = "buttonXuatPdf";
            buttonXuatPdf.Size = new Size(100, 34);
            buttonXuatPdf.TabIndex = 2;
            buttonXuatPdf.Text = "Xuất PDF";
            buttonXuatPdf.UseVisualStyleBackColor = true;
            buttonXuatPdf.Click += buttonXuatPdf_Click;
            // 
            // buttonXuatExcel
            // 
            buttonXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonXuatExcel.Location = new Point(866, 18);
            buttonXuatExcel.Name = "buttonXuatExcel";
            buttonXuatExcel.Size = new Size(108, 34);
            buttonXuatExcel.TabIndex = 3;
            buttonXuatExcel.Text = "Xuất Excel";
            buttonXuatExcel.UseVisualStyleBackColor = true;
            buttonXuatExcel.Click += buttonXuatExcel_Click;
            // 
            // buttonDong
            // 
            buttonDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDong.Location = new Point(982, 18);
            buttonDong.Name = "buttonDong";
            buttonDong.Size = new Size(100, 34);
            buttonDong.TabIndex = 4;
            buttonDong.Text = "Đóng";
            buttonDong.UseVisualStyleBackColor = true;
            buttonDong.Click += buttonDong_Click;
            // 
            // richTextBoxNoiDung
            // 
            richTextBoxNoiDung.BackColor = Color.White;
            richTextBoxNoiDung.BorderStyle = BorderStyle.None;
            richTextBoxNoiDung.Dock = DockStyle.Fill;
            richTextBoxNoiDung.Font = new Font("Consolas", 10F);
            richTextBoxNoiDung.Location = new Point(0, 68);
            richTextBoxNoiDung.Name = "richTextBoxNoiDung";
            richTextBoxNoiDung.ReadOnly = true;
            richTextBoxNoiDung.Size = new Size(1100, 632);
            richTextBoxNoiDung.TabIndex = 1;
            richTextBoxNoiDung.Text = "";
            richTextBoxNoiDung.WordWrap = false;
            // 
            // ReportViewerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 244);
            ClientSize = new Size(1100, 700);
            Controls.Add(richTextBoxNoiDung);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 600);
            Name = "ReportViewerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem trước báo cáo";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelTop;
        private Label labelTieuDe;
        private Button buttonIn;
        private Button buttonXuatPdf;
        private Button buttonXuatExcel;
        private Button buttonDong;
        private RichTextBox richTextBoxNoiDung;
    }
}
