namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    partial class LapHoaDonForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelBangKe = new Label();
            comboBoxBangKe = new ComboBox();
            labelBenhNhan = new Label();
            labelGiaTriBenhNhan = new Label();
            labelNgayVao = new Label();
            labelGiaTriNgayVao = new Label();
            labelDot = new Label();
            labelGiaTriDot = new Label();
            labelTongChiPhi = new Label();
            labelGiaTriTongChiPhi = new Label();
            labelTienBHYT = new Label();
            labelGiaTriTienBHYT = new Label();
            labelBenhNhanTra = new Label();
            labelGiaTriBenhNhanTra = new Label();
            labelDaTamUng = new Label();
            labelGiaTriDaTamUng = new Label();
            labelConNo = new Label();
            labelGiaTriConNo = new Label();
            labelGhiChu = new Label();
            buttonLuu = new Button();
            buttonHuy = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(220, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Lập hóa đơn viện phí";
            // 
            // labelBangKe
            // 
            labelBangKe.AutoSize = true;
            labelBangKe.Location = new Point(19, 62);
            labelBangKe.Name = "labelBangKe";
            labelBangKe.Size = new Size(110, 20);
            labelBangKe.TabIndex = 1;
            labelBangKe.Text = "Bảng kê đã chốt";
            // 
            // comboBoxBangKe
            // 
            comboBoxBangKe.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBangKe.FormattingEnabled = true;
            comboBoxBangKe.Location = new Point(190, 58);
            comboBoxBangKe.Name = "comboBoxBangKe";
            comboBoxBangKe.Size = new Size(500, 28);
            comboBoxBangKe.TabIndex = 2;
            comboBoxBangKe.SelectedIndexChanged += comboBoxBangKe_SelectedIndexChanged;
            // 
            // labelBenhNhan
            // 
            labelBenhNhan.AutoSize = true;
            labelBenhNhan.Location = new Point(19, 106);
            labelBenhNhan.Name = "labelBenhNhan";
            labelBenhNhan.Size = new Size(84, 20);
            labelBenhNhan.TabIndex = 3;
            labelBenhNhan.Text = "Bệnh nhân";
            // 
            // labelGiaTriBenhNhan
            // 
            labelGiaTriBenhNhan.AutoSize = true;
            labelGiaTriBenhNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTriBenhNhan.Location = new Point(190, 106);
            labelGiaTriBenhNhan.Name = "labelGiaTriBenhNhan";
            labelGiaTriBenhNhan.Size = new Size(17, 20);
            labelGiaTriBenhNhan.TabIndex = 4;
            labelGiaTriBenhNhan.Text = "—";
            // 
            // labelNgayVao
            // 
            labelNgayVao.AutoSize = true;
            labelNgayVao.Location = new Point(19, 142);
            labelNgayVao.Name = "labelNgayVao";
            labelNgayVao.Size = new Size(98, 20);
            labelNgayVao.TabIndex = 5;
            labelNgayVao.Text = "Ngày vào viện";
            // 
            // labelGiaTriNgayVao
            // 
            labelGiaTriNgayVao.AutoSize = true;
            labelGiaTriNgayVao.Location = new Point(190, 142);
            labelGiaTriNgayVao.Name = "labelGiaTriNgayVao";
            labelGiaTriNgayVao.Size = new Size(17, 20);
            labelGiaTriNgayVao.TabIndex = 6;
            labelGiaTriNgayVao.Text = "—";
            // 
            // labelDot
            // 
            labelDot.AutoSize = true;
            labelDot.Location = new Point(19, 178);
            labelDot.Name = "labelDot";
            labelDot.Size = new Size(95, 20);
            labelDot.TabIndex = 7;
            labelDot.Text = "Đợt điều trị";
            // 
            // labelGiaTriDot
            // 
            labelGiaTriDot.AutoSize = true;
            labelGiaTriDot.Location = new Point(190, 178);
            labelGiaTriDot.Name = "labelGiaTriDot";
            labelGiaTriDot.Size = new Size(17, 20);
            labelGiaTriDot.TabIndex = 8;
            labelGiaTriDot.Text = "—";
            // 
            // labelTongChiPhi
            // 
            labelTongChiPhi.AutoSize = true;
            labelTongChiPhi.Location = new Point(19, 222);
            labelTongChiPhi.Name = "labelTongChiPhi";
            labelTongChiPhi.Size = new Size(92, 20);
            labelTongChiPhi.TabIndex = 9;
            labelTongChiPhi.Text = "Tổng chi phí";
            // 
            // labelGiaTriTongChiPhi
            // 
            labelGiaTriTongChiPhi.AutoSize = true;
            labelGiaTriTongChiPhi.Location = new Point(190, 222);
            labelGiaTriTongChiPhi.Name = "labelGiaTriTongChiPhi";
            labelGiaTriTongChiPhi.Size = new Size(17, 20);
            labelGiaTriTongChiPhi.TabIndex = 10;
            labelGiaTriTongChiPhi.Text = "—";
            // 
            // labelTienBHYT
            // 
            labelTienBHYT.AutoSize = true;
            labelTienBHYT.Location = new Point(19, 258);
            labelTienBHYT.Name = "labelTienBHYT";
            labelTienBHYT.Size = new Size(134, 20);
            labelTienBHYT.TabIndex = 11;
            labelTienBHYT.Text = "BHYT thanh toán";
            // 
            // labelGiaTriTienBHYT
            // 
            labelGiaTriTienBHYT.AutoSize = true;
            labelGiaTriTienBHYT.Location = new Point(190, 258);
            labelGiaTriTienBHYT.Name = "labelGiaTriTienBHYT";
            labelGiaTriTienBHYT.Size = new Size(17, 20);
            labelGiaTriTienBHYT.TabIndex = 12;
            labelGiaTriTienBHYT.Text = "—";
            // 
            // labelBenhNhanTra
            // 
            labelBenhNhanTra.AutoSize = true;
            labelBenhNhanTra.Location = new Point(19, 294);
            labelBenhNhanTra.Name = "labelBenhNhanTra";
            labelBenhNhanTra.Size = new Size(141, 20);
            labelBenhNhanTra.TabIndex = 13;
            labelBenhNhanTra.Text = "Bệnh nhân phải trả";
            // 
            // labelGiaTriBenhNhanTra
            // 
            labelGiaTriBenhNhanTra.AutoSize = true;
            labelGiaTriBenhNhanTra.Location = new Point(190, 294);
            labelGiaTriBenhNhanTra.Name = "labelGiaTriBenhNhanTra";
            labelGiaTriBenhNhanTra.Size = new Size(17, 20);
            labelGiaTriBenhNhanTra.TabIndex = 14;
            labelGiaTriBenhNhanTra.Text = "—";
            // 
            // labelDaTamUng
            // 
            labelDaTamUng.AutoSize = true;
            labelDaTamUng.Location = new Point(19, 330);
            labelDaTamUng.Name = "labelDaTamUng";
            labelDaTamUng.Size = new Size(112, 20);
            labelDaTamUng.TabIndex = 15;
            labelDaTamUng.Text = "Đã tạm ứng";
            // 
            // labelGiaTriDaTamUng
            // 
            labelGiaTriDaTamUng.AutoSize = true;
            labelGiaTriDaTamUng.Location = new Point(190, 330);
            labelGiaTriDaTamUng.Name = "labelGiaTriDaTamUng";
            labelGiaTriDaTamUng.Size = new Size(17, 20);
            labelGiaTriDaTamUng.TabIndex = 16;
            labelGiaTriDaTamUng.Text = "—";
            // 
            // labelConNo
            // 
            labelConNo.AutoSize = true;
            labelConNo.Location = new Point(19, 366);
            labelConNo.Name = "labelConNo";
            labelConNo.Size = new Size(72, 20);
            labelConNo.TabIndex = 17;
            labelConNo.Text = "Còn nợ";
            // 
            // labelGiaTriConNo
            // 
            labelGiaTriConNo.AutoSize = true;
            labelGiaTriConNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            labelGiaTriConNo.ForeColor = Color.FromArgb(178, 34, 34);
            labelGiaTriConNo.Location = new Point(190, 366);
            labelGiaTriConNo.Name = "labelGiaTriConNo";
            labelGiaTriConNo.Size = new Size(17, 21);
            labelGiaTriConNo.TabIndex = 18;
            labelGiaTriConNo.Text = "—";
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Location = new Point(19, 412);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(430, 20);
            labelGhiChu.TabIndex = 19;
            labelGhiChu.Text = "Chỉ lập hóa đơn cho bảng kê đã chốt, chưa hủy và chưa có hóa đơn.";
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(596, 448);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 32);
            buttonLuu.TabIndex = 21;
            buttonLuu.Text = "Lập hóa đơn";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(486, 448);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 32);
            buttonHuy.TabIndex = 20;
            buttonHuy.Text = "Hủy";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // LapHoaDonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 506);
            Controls.Add(labelTitle);
            Controls.Add(labelBangKe);
            Controls.Add(comboBoxBangKe);
            Controls.Add(labelBenhNhan);
            Controls.Add(labelGiaTriBenhNhan);
            Controls.Add(labelNgayVao);
            Controls.Add(labelGiaTriNgayVao);
            Controls.Add(labelDot);
            Controls.Add(labelGiaTriDot);
            Controls.Add(labelTongChiPhi);
            Controls.Add(labelGiaTriTongChiPhi);
            Controls.Add(labelTienBHYT);
            Controls.Add(labelGiaTriTienBHYT);
            Controls.Add(labelBenhNhanTra);
            Controls.Add(labelGiaTriBenhNhanTra);
            Controls.Add(labelDaTamUng);
            Controls.Add(labelGiaTriDaTamUng);
            Controls.Add(labelConNo);
            Controls.Add(labelGiaTriConNo);
            Controls.Add(labelGhiChu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LapHoaDonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lập hóa đơn viện phí";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelBangKe;
        private ComboBox comboBoxBangKe;
        private Label labelBenhNhan;
        private Label labelGiaTriBenhNhan;
        private Label labelNgayVao;
        private Label labelGiaTriNgayVao;
        private Label labelDot;
        private Label labelGiaTriDot;
        private Label labelTongChiPhi;
        private Label labelGiaTriTongChiPhi;
        private Label labelTienBHYT;
        private Label labelGiaTriTienBHYT;
        private Label labelBenhNhanTra;
        private Label labelGiaTriBenhNhanTra;
        private Label labelDaTamUng;
        private Label labelGiaTriDaTamUng;
        private Label labelConNo;
        private Label labelGiaTriConNo;
        private Label labelGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
