namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    partial class LapBangKeForm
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
            labelDotDieuTri = new Label();
            comboBoxDotDieuTri = new ComboBox();
            labelBenhNhan = new Label();
            labelGiaTriBenhNhan = new Label();
            labelNgayVao = new Label();
            labelGiaTriNgayVao = new Label();
            labelNgayRa = new Label();
            labelGiaTriNgayRa = new Label();
            labelTrangThai = new Label();
            labelGiaTriTrangThai = new Label();
            labelGhiChu = new Label();
            buttonLuu = new Button();
            buttonHuy = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(176, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Lập bảng kê chi phí";
            // 
            // labelDotDieuTri
            // 
            labelDotDieuTri.AutoSize = true;
            labelDotDieuTri.Location = new Point(19, 62);
            labelDotDieuTri.Name = "labelDotDieuTri";
            labelDotDieuTri.Size = new Size(100, 20);
            labelDotDieuTri.TabIndex = 1;
            labelDotDieuTri.Text = "Đợt điều trị";
            // 
            // comboBoxDotDieuTri
            // 
            comboBoxDotDieuTri.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDotDieuTri.FormattingEnabled = true;
            comboBoxDotDieuTri.Location = new Point(177, 58);
            comboBoxDotDieuTri.Name = "comboBoxDotDieuTri";
            comboBoxDotDieuTri.Size = new Size(480, 28);
            comboBoxDotDieuTri.TabIndex = 2;
            comboBoxDotDieuTri.SelectedIndexChanged += comboBoxDotDieuTri_SelectedIndexChanged;
            // 
            // labelBenhNhan
            // 
            labelBenhNhan.AutoSize = true;
            labelBenhNhan.Location = new Point(19, 102);
            labelBenhNhan.Name = "labelBenhNhan";
            labelBenhNhan.Size = new Size(84, 20);
            labelBenhNhan.TabIndex = 3;
            labelBenhNhan.Text = "Bệnh nhân";
            // 
            // labelGiaTriBenhNhan
            // 
            labelGiaTriBenhNhan.AutoSize = true;
            labelGiaTriBenhNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTriBenhNhan.Location = new Point(177, 102);
            labelGiaTriBenhNhan.Name = "labelGiaTriBenhNhan";
            labelGiaTriBenhNhan.Size = new Size(180, 20);
            labelGiaTriBenhNhan.TabIndex = 4;
            labelGiaTriBenhNhan.Text = "—";
            // 
            // labelNgayVao
            // 
            labelNgayVao.AutoSize = true;
            labelNgayVao.Location = new Point(19, 140);
            labelNgayVao.Name = "labelNgayVao";
            labelNgayVao.Size = new Size(98, 20);
            labelNgayVao.TabIndex = 5;
            labelNgayVao.Text = "Ngày vào viện";
            // 
            // labelGiaTriNgayVao
            // 
            labelGiaTriNgayVao.AutoSize = true;
            labelGiaTriNgayVao.Location = new Point(177, 140);
            labelGiaTriNgayVao.Name = "labelGiaTriNgayVao";
            labelGiaTriNgayVao.Size = new Size(17, 20);
            labelGiaTriNgayVao.TabIndex = 6;
            labelGiaTriNgayVao.Text = "—";
            // 
            // labelNgayRa
            // 
            labelNgayRa.AutoSize = true;
            labelNgayRa.Location = new Point(19, 178);
            labelNgayRa.Name = "labelNgayRa";
            labelNgayRa.Size = new Size(92, 20);
            labelNgayRa.TabIndex = 7;
            labelNgayRa.Text = "Ngày ra viện";
            // 
            // labelGiaTriNgayRa
            // 
            labelGiaTriNgayRa.AutoSize = true;
            labelGiaTriNgayRa.Location = new Point(177, 178);
            labelGiaTriNgayRa.Name = "labelGiaTriNgayRa";
            labelGiaTriNgayRa.Size = new Size(17, 20);
            labelGiaTriNgayRa.TabIndex = 8;
            labelGiaTriNgayRa.Text = "—";
            // 
            // labelTrangThai
            // 
            labelTrangThai.AutoSize = true;
            labelTrangThai.Location = new Point(19, 216);
            labelTrangThai.Name = "labelTrangThai";
            labelTrangThai.Size = new Size(140, 20);
            labelTrangThai.TabIndex = 9;
            labelTrangThai.Text = "Trạng thái điều trị";
            // 
            // labelGiaTriTrangThai
            // 
            labelGiaTriTrangThai.AutoSize = true;
            labelGiaTriTrangThai.Location = new Point(177, 216);
            labelGiaTriTrangThai.Name = "labelGiaTriTrangThai";
            labelGiaTriTrangThai.Size = new Size(17, 20);
            labelGiaTriTrangThai.TabIndex = 10;
            labelGiaTriTrangThai.Text = "—";
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Location = new Point(19, 258);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(420, 20);
            labelGhiChu.TabIndex = 11;
            labelGhiChu.Text = "Hệ thống tự động tổng hợp tiền giường và tạo bảng kê chi phí.";
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(563, 300);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 32);
            buttonLuu.TabIndex = 13;
            buttonLuu.Text = "Lập bảng kê";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(453, 300);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 32);
            buttonHuy.TabIndex = 12;
            buttonHuy.Text = "Hủy";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // LapBangKeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 356);
            Controls.Add(labelTitle);
            Controls.Add(labelDotDieuTri);
            Controls.Add(comboBoxDotDieuTri);
            Controls.Add(labelBenhNhan);
            Controls.Add(labelGiaTriBenhNhan);
            Controls.Add(labelNgayVao);
            Controls.Add(labelGiaTriNgayVao);
            Controls.Add(labelNgayRa);
            Controls.Add(labelGiaTriNgayRa);
            Controls.Add(labelTrangThai);
            Controls.Add(labelGiaTriTrangThai);
            Controls.Add(labelGhiChu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LapBangKeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lập bảng kê chi phí";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDotDieuTri;
        private ComboBox comboBoxDotDieuTri;
        private Label labelBenhNhan;
        private Label labelGiaTriBenhNhan;
        private Label labelNgayVao;
        private Label labelGiaTriNgayVao;
        private Label labelNgayRa;
        private Label labelGiaTriNgayRa;
        private Label labelTrangThai;
        private Label labelGiaTriTrangThai;
        private Label labelGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
