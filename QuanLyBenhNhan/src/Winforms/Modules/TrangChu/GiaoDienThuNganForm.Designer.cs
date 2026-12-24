namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    partial class GiaoDienThuNganForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            labelTenHeThong = new Label();
            panelUserInfo = new Panel();
            labelXinChao = new Label();
            labelVaiTro = new Label();
            buttonDangXuat = new Button();
            panelSidebar = new Panel();
            labelTenVaiTro = new Label();
            sidebarLine = new Panel();
            labelNhomNghiepVu = new Label();
            buttonPhieuThuTamUng = new Button();
            buttonQuanLyBangKe = new Button();
            buttonQuanLyHoaDon = new Button();
            buttonBaoCaoThongKe = new Button();
            panelNoiDung = new Panel();
            panelHeader.SuspendLayout();
            panelUserInfo.SuspendLayout();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTenHeThong);
            panelHeader.Controls.Add(panelUserInfo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 88);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Location = new Point(0, 87);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1000, 1);
            panelHeaderLine.TabIndex = 3;
            // 
            // labelTenHeThong
            // 
            labelTenHeThong.AutoSize = true;
            labelTenHeThong.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTenHeThong.ForeColor = Color.FromArgb(19, 78, 74);
            labelTenHeThong.Location = new Point(12, 18);
            labelTenHeThong.Name = "labelTenHeThong";
            labelTenHeThong.Size = new Size(474, 46);
            labelTenHeThong.TabIndex = 1;
            labelTenHeThong.Text = "Hệ thống quản lý bệnh nhân";
            // 
            // panelUserInfo
            // 
            panelUserInfo.BackColor = Color.White;
            panelUserInfo.Controls.Add(labelXinChao);
            panelUserInfo.Controls.Add(labelVaiTro);
            panelUserInfo.Controls.Add(buttonDangXuat);
            panelUserInfo.Dock = DockStyle.Right;
            panelUserInfo.Location = new Point(620, 0);
            panelUserInfo.Name = "panelUserInfo";
            panelUserInfo.Size = new Size(380, 88);
            panelUserInfo.TabIndex = 2;
            // 
            // labelXinChao
            // 
            labelXinChao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelXinChao.AutoEllipsis = true;
            labelXinChao.Font = new Font("Segoe UI", 9.5F);
            labelXinChao.ForeColor = Color.FromArgb(60, 72, 70);
            labelXinChao.Location = new Point(8, 20);
            labelXinChao.Name = "labelXinChao";
            labelXinChao.Size = new Size(220, 24);
            labelXinChao.TabIndex = 0;
            labelXinChao.Text = "Xin chào, Tên người dùng";
            labelXinChao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelVaiTro
            // 
            labelVaiTro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelVaiTro.AutoEllipsis = true;
            labelVaiTro.Font = new Font("Segoe UI", 9F);
            labelVaiTro.ForeColor = Color.FromArgb(110, 122, 120);
            labelVaiTro.Location = new Point(8, 46);
            labelVaiTro.Name = "labelVaiTro";
            labelVaiTro.Size = new Size(220, 22);
            labelVaiTro.TabIndex = 1;
            labelVaiTro.Text = "THU NGÂN";
            labelVaiTro.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonDangXuat
            // 
            buttonDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDangXuat.BackColor = Color.FromArgb(19, 78, 74);
            buttonDangXuat.Cursor = Cursors.Hand;
            buttonDangXuat.FlatAppearance.BorderSize = 0;
            buttonDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonDangXuat.FlatStyle = FlatStyle.Flat;
            buttonDangXuat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonDangXuat.ForeColor = Color.White;
            buttonDangXuat.Location = new Point(248, 24);
            buttonDangXuat.Name = "buttonDangXuat";
            buttonDangXuat.Size = new Size(120, 38);
            buttonDangXuat.TabIndex = 2;
            buttonDangXuat.Text = "Đăng xuất";
            buttonDangXuat.UseVisualStyleBackColor = false;
            buttonDangXuat.Click += buttonDangXuat_Click;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(19, 78, 74);
            panelSidebar.Controls.Add(labelTenVaiTro);
            panelSidebar.Controls.Add(sidebarLine);
            panelSidebar.Controls.Add(labelNhomNghiepVu);
            panelSidebar.Controls.Add(buttonPhieuThuTamUng);
            panelSidebar.Controls.Add(buttonQuanLyBangKe);
            panelSidebar.Controls.Add(buttonQuanLyHoaDon);
            panelSidebar.Controls.Add(buttonBaoCaoThongKe);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 88);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(200, 512);
            panelSidebar.TabIndex = 1;
            // 
            // labelTenVaiTro
            // 
            labelTenVaiTro.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTenVaiTro.ForeColor = Color.White;
            labelTenVaiTro.Location = new Point(16, 18);
            labelTenVaiTro.Name = "labelTenVaiTro";
            labelTenVaiTro.Size = new Size(174, 50);
            labelTenVaiTro.TabIndex = 0;
            labelTenVaiTro.Text = "THU NGÂN";
            labelTenVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // sidebarLine
            // 
            sidebarLine.BackColor = Color.FromArgb(60, 122, 117);
            sidebarLine.Location = new Point(16, 74);
            sidebarLine.Name = "sidebarLine";
            sidebarLine.Size = new Size(168, 1);
            sidebarLine.TabIndex = 1;
            // 
            // labelNhomNghiepVu
            // 
            labelNhomNghiepVu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            labelNhomNghiepVu.ForeColor = Color.FromArgb(160, 205, 201);
            labelNhomNghiepVu.Location = new Point(16, 80);
            labelNhomNghiepVu.Name = "labelNhomNghiepVu";
            labelNhomNghiepVu.Size = new Size(170, 18);
            labelNhomNghiepVu.TabIndex = 6;
            labelNhomNghiepVu.Text = "NGHIỆP VỤ";
            labelNhomNghiepVu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonPhieuThuTamUng
            // 
            buttonPhieuThuTamUng.BackColor = Color.Transparent;
            buttonPhieuThuTamUng.Cursor = Cursors.Hand;
            buttonPhieuThuTamUng.FlatAppearance.BorderSize = 0;
            buttonPhieuThuTamUng.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonPhieuThuTamUng.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonPhieuThuTamUng.FlatStyle = FlatStyle.Flat;
            buttonPhieuThuTamUng.Font = new Font("Segoe UI", 10F);
            buttonPhieuThuTamUng.ForeColor = Color.White;
            buttonPhieuThuTamUng.Location = new Point(0, 98);
            buttonPhieuThuTamUng.Name = "buttonPhieuThuTamUng";
            buttonPhieuThuTamUng.Padding = new Padding(16, 0, 0, 0);
            buttonPhieuThuTamUng.Size = new Size(200, 42);
            buttonPhieuThuTamUng.TabIndex = 2;
            buttonPhieuThuTamUng.Text = "Phiếu thu tạm ứng";
            buttonPhieuThuTamUng.TextAlign = ContentAlignment.MiddleLeft;
            buttonPhieuThuTamUng.UseVisualStyleBackColor = false;
            buttonPhieuThuTamUng.Click += buttonPhieuThuTamUng_Click;
            // 
            // buttonQuanLyBangKe
            // 
            buttonQuanLyBangKe.BackColor = Color.Transparent;
            buttonQuanLyBangKe.Cursor = Cursors.Hand;
            buttonQuanLyBangKe.FlatAppearance.BorderSize = 0;
            buttonQuanLyBangKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyBangKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyBangKe.FlatStyle = FlatStyle.Flat;
            buttonQuanLyBangKe.Font = new Font("Segoe UI", 10F);
            buttonQuanLyBangKe.ForeColor = Color.White;
            buttonQuanLyBangKe.Location = new Point(0, 142);
            buttonQuanLyBangKe.Name = "buttonQuanLyBangKe";
            buttonQuanLyBangKe.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyBangKe.Size = new Size(200, 42);
            buttonQuanLyBangKe.TabIndex = 3;
            buttonQuanLyBangKe.Text = "Quản lý bảng kê";
            buttonQuanLyBangKe.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyBangKe.UseVisualStyleBackColor = false;
            buttonQuanLyBangKe.Click += buttonQuanLyBangKe_Click;
            // 
            // buttonQuanLyHoaDon
            // 
            buttonQuanLyHoaDon.BackColor = Color.Transparent;
            buttonQuanLyHoaDon.Cursor = Cursors.Hand;
            buttonQuanLyHoaDon.FlatAppearance.BorderSize = 0;
            buttonQuanLyHoaDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyHoaDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyHoaDon.FlatStyle = FlatStyle.Flat;
            buttonQuanLyHoaDon.Font = new Font("Segoe UI", 10F);
            buttonQuanLyHoaDon.ForeColor = Color.White;
            buttonQuanLyHoaDon.Location = new Point(0, 186);
            buttonQuanLyHoaDon.Name = "buttonQuanLyHoaDon";
            buttonQuanLyHoaDon.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyHoaDon.Size = new Size(200, 42);
            buttonQuanLyHoaDon.TabIndex = 4;
            buttonQuanLyHoaDon.Text = "Quản lý hóa đơn";
            buttonQuanLyHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyHoaDon.UseVisualStyleBackColor = false;
            buttonQuanLyHoaDon.Click += buttonQuanLyHoaDon_Click;
            // 
            // buttonBaoCaoThongKe
            // 
            buttonBaoCaoThongKe.BackColor = Color.Transparent;
            buttonBaoCaoThongKe.Cursor = Cursors.Hand;
            buttonBaoCaoThongKe.FlatAppearance.BorderSize = 0;
            buttonBaoCaoThongKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonBaoCaoThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonBaoCaoThongKe.FlatStyle = FlatStyle.Flat;
            buttonBaoCaoThongKe.Font = new Font("Segoe UI", 10F);
            buttonBaoCaoThongKe.ForeColor = Color.White;
            buttonBaoCaoThongKe.Location = new Point(0, 230);
            buttonBaoCaoThongKe.Name = "buttonBaoCaoThongKe";
            buttonBaoCaoThongKe.Padding = new Padding(16, 0, 0, 0);
            buttonBaoCaoThongKe.Size = new Size(200, 42);
            buttonBaoCaoThongKe.TabIndex = 5;
            buttonBaoCaoThongKe.Text = "Báo cáo thống kê";
            buttonBaoCaoThongKe.TextAlign = ContentAlignment.MiddleLeft;
            buttonBaoCaoThongKe.UseVisualStyleBackColor = false;
            buttonBaoCaoThongKe.Click += buttonBaoCaoThongKe_Click;
            // 
            // panelNoiDung
            // 
            panelNoiDung.BackColor = Color.FromArgb(240, 240, 240);
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(200, 88);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Size = new Size(800, 512);
            panelNoiDung.TabIndex = 2;
            // 
            // GiaoDienThuNganForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 244);
            ClientSize = new Size(1000, 600);
            Controls.Add(panelNoiDung);
            Controls.Add(panelSidebar);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1016, 639);
            Name = "GiaoDienThuNganForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý bệnh nhân - Thu ngân";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelUserInfo.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTenHeThong;
        private Panel panelUserInfo;
        private Label labelXinChao;
        private Label labelVaiTro;
        private Button buttonDangXuat;
        private Panel panelSidebar;
        private Label labelTenVaiTro;
        private Panel sidebarLine;
        private Label labelNhomNghiepVu;
        private Button buttonPhieuThuTamUng;
        private Button buttonQuanLyBangKe;
        private Button buttonQuanLyHoaDon;
        private Button buttonBaoCaoThongKe;
        private Panel panelNoiDung;
    }
}
