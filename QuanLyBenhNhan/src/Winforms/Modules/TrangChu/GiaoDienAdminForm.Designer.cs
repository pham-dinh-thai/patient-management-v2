namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    partial class GiaoDienAdminForm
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
            buttonQuanLyBenhNhan = new Button();
            buttonQuanLyPhieuNhapVien = new Button();
            buttonQuanLyPhanGiuong = new Button();
            buttonQuanLyPhieuXuatVien = new Button();
            buttonQuanLyBangKe = new Button();
            buttonQuanLyHoaDon = new Button();
            buttonBaoCaoThongKe = new Button();
            buttonQuanLyLoaiDoiTuongThanhToan = new Button();
            buttonQuanLyDichVu = new Button();
            buttonQuanLyGiuong = new Button();
            buttonQuanLyPhong = new Button();
            buttonQuanLyKhoa = new Button();
            buttonQuanLyNhatKyHoatDong = new Button();
            labelTenVaiTro = new Label();
            sidebarLine = new Panel();
            buttonQuanLyNguoiDung = new Button();
            buttonQuanLyVaiTro = new Button();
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
            panelHeader.Size = new Size(1359, 88);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Location = new Point(0, 87);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1359, 1);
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
            panelUserInfo.Location = new Point(979, 0);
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
            labelVaiTro.Text = "QUẢN TRỊ VIÊN";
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
            panelSidebar.AutoScroll = true;
            panelSidebar.BackColor = Color.FromArgb(19, 78, 74);
            panelSidebar.Controls.Add(buttonQuanLyBenhNhan);
            panelSidebar.Controls.Add(buttonQuanLyPhieuNhapVien);
            panelSidebar.Controls.Add(buttonQuanLyPhanGiuong);
            panelSidebar.Controls.Add(buttonQuanLyPhieuXuatVien);
            panelSidebar.Controls.Add(buttonQuanLyBangKe);
            panelSidebar.Controls.Add(buttonQuanLyHoaDon);
            panelSidebar.Controls.Add(buttonBaoCaoThongKe);
            panelSidebar.Controls.Add(buttonQuanLyLoaiDoiTuongThanhToan);
            panelSidebar.Controls.Add(buttonQuanLyDichVu);
            panelSidebar.Controls.Add(buttonQuanLyGiuong);
            panelSidebar.Controls.Add(buttonQuanLyPhong);
            panelSidebar.Controls.Add(buttonQuanLyKhoa);
            panelSidebar.Controls.Add(buttonQuanLyNhatKyHoatDong);
            panelSidebar.Controls.Add(labelTenVaiTro);
            panelSidebar.Controls.Add(sidebarLine);
            panelSidebar.Controls.Add(buttonQuanLyNguoiDung);
            panelSidebar.Controls.Add(buttonQuanLyVaiTro);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 88);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(202, 660);
            panelSidebar.TabIndex = 1;
            // 
            // buttonQuanLyBenhNhan
            // 
            buttonQuanLyBenhNhan.BackColor = Color.Transparent;
            buttonQuanLyBenhNhan.Cursor = Cursors.Hand;
            buttonQuanLyBenhNhan.FlatAppearance.BorderSize = 0;
            buttonQuanLyBenhNhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyBenhNhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyBenhNhan.FlatStyle = FlatStyle.Flat;
            buttonQuanLyBenhNhan.Font = new Font("Segoe UI", 10F);
            buttonQuanLyBenhNhan.ForeColor = Color.White;
            buttonQuanLyBenhNhan.Location = new Point(-1, 380);
            buttonQuanLyBenhNhan.Name = "buttonQuanLyBenhNhan";
            buttonQuanLyBenhNhan.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyBenhNhan.Size = new Size(200, 32);
            buttonQuanLyBenhNhan.TabIndex = 10;
            buttonQuanLyBenhNhan.Text = "Quản lý bệnh nhân";
            buttonQuanLyBenhNhan.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyBenhNhan.UseVisualStyleBackColor = false;
            buttonQuanLyBenhNhan.Click += buttonQuanLyBenhNhan_Click;
            // 
            // buttonQuanLyPhieuNhapVien
            // 
            buttonQuanLyPhieuNhapVien.BackColor = Color.Transparent;
            buttonQuanLyPhieuNhapVien.Cursor = Cursors.Hand;
            buttonQuanLyPhieuNhapVien.FlatAppearance.BorderSize = 0;
            buttonQuanLyPhieuNhapVien.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyPhieuNhapVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyPhieuNhapVien.FlatStyle = FlatStyle.Flat;
            buttonQuanLyPhieuNhapVien.Font = new Font("Segoe UI", 10F);
            buttonQuanLyPhieuNhapVien.ForeColor = Color.White;
            buttonQuanLyPhieuNhapVien.Location = new Point(0, 418);
            buttonQuanLyPhieuNhapVien.Name = "buttonQuanLyPhieuNhapVien";
            buttonQuanLyPhieuNhapVien.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyPhieuNhapVien.Size = new Size(200, 32);
            buttonQuanLyPhieuNhapVien.TabIndex = 11;
            buttonQuanLyPhieuNhapVien.Text = "Phiếu nhập viện";
            buttonQuanLyPhieuNhapVien.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyPhieuNhapVien.UseVisualStyleBackColor = false;
            buttonQuanLyPhieuNhapVien.Click += buttonQuanLyPhieuNhapVien_Click;
            // 
            // buttonQuanLyPhanGiuong
            // 
            buttonQuanLyPhanGiuong.BackColor = Color.Transparent;
            buttonQuanLyPhanGiuong.Cursor = Cursors.Hand;
            buttonQuanLyPhanGiuong.FlatAppearance.BorderSize = 0;
            buttonQuanLyPhanGiuong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyPhanGiuong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyPhanGiuong.FlatStyle = FlatStyle.Flat;
            buttonQuanLyPhanGiuong.Font = new Font("Segoe UI", 10F);
            buttonQuanLyPhanGiuong.ForeColor = Color.White;
            buttonQuanLyPhanGiuong.Location = new Point(0, 456);
            buttonQuanLyPhanGiuong.Name = "buttonQuanLyPhanGiuong";
            buttonQuanLyPhanGiuong.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyPhanGiuong.Size = new Size(200, 32);
            buttonQuanLyPhanGiuong.TabIndex = 12;
            buttonQuanLyPhanGiuong.Text = "Phân giường";
            buttonQuanLyPhanGiuong.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyPhanGiuong.UseVisualStyleBackColor = false;
            buttonQuanLyPhanGiuong.Click += buttonQuanLyPhanGiuong_Click;
            // 
            // buttonQuanLyPhieuXuatVien
            // 
            buttonQuanLyPhieuXuatVien.BackColor = Color.Transparent;
            buttonQuanLyPhieuXuatVien.Cursor = Cursors.Hand;
            buttonQuanLyPhieuXuatVien.FlatAppearance.BorderSize = 0;
            buttonQuanLyPhieuXuatVien.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyPhieuXuatVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyPhieuXuatVien.FlatStyle = FlatStyle.Flat;
            buttonQuanLyPhieuXuatVien.Font = new Font("Segoe UI", 10F);
            buttonQuanLyPhieuXuatVien.ForeColor = Color.White;
            buttonQuanLyPhieuXuatVien.Location = new Point(0, 494);
            buttonQuanLyPhieuXuatVien.Name = "buttonQuanLyPhieuXuatVien";
            buttonQuanLyPhieuXuatVien.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyPhieuXuatVien.Size = new Size(200, 32);
            buttonQuanLyPhieuXuatVien.TabIndex = 13;
            buttonQuanLyPhieuXuatVien.Text = "Phiếu xuất viện";
            buttonQuanLyPhieuXuatVien.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyPhieuXuatVien.UseVisualStyleBackColor = false;
            buttonQuanLyPhieuXuatVien.Click += buttonQuanLyPhieuXuatVien_Click;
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
            buttonQuanLyBangKe.Location = new Point(2, 532);
            buttonQuanLyBangKe.Name = "buttonQuanLyBangKe";
            buttonQuanLyBangKe.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyBangKe.Size = new Size(200, 32);
            buttonQuanLyBangKe.TabIndex = 14;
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
            buttonQuanLyHoaDon.Location = new Point(3, 570);
            buttonQuanLyHoaDon.Name = "buttonQuanLyHoaDon";
            buttonQuanLyHoaDon.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyHoaDon.Size = new Size(200, 32);
            buttonQuanLyHoaDon.TabIndex = 15;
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
            buttonBaoCaoThongKe.Location = new Point(2, 608);
            buttonBaoCaoThongKe.Name = "buttonBaoCaoThongKe";
            buttonBaoCaoThongKe.Padding = new Padding(16, 0, 0, 0);
            buttonBaoCaoThongKe.Size = new Size(200, 32);
            buttonBaoCaoThongKe.TabIndex = 16;
            buttonBaoCaoThongKe.Text = "Báo cáo thống kê";
            buttonBaoCaoThongKe.TextAlign = ContentAlignment.MiddleLeft;
            buttonBaoCaoThongKe.UseVisualStyleBackColor = false;
            buttonBaoCaoThongKe.Click += buttonBaoCaoThongKe_Click;
            // 
            // buttonQuanLyLoaiDoiTuongThanhToan
            // 
            buttonQuanLyLoaiDoiTuongThanhToan.BackColor = Color.Transparent;
            buttonQuanLyLoaiDoiTuongThanhToan.Cursor = Cursors.Hand;
            buttonQuanLyLoaiDoiTuongThanhToan.FlatAppearance.BorderSize = 0;
            buttonQuanLyLoaiDoiTuongThanhToan.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyLoaiDoiTuongThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyLoaiDoiTuongThanhToan.FlatStyle = FlatStyle.Flat;
            buttonQuanLyLoaiDoiTuongThanhToan.Font = new Font("Segoe UI", 10F);
            buttonQuanLyLoaiDoiTuongThanhToan.ForeColor = Color.White;
            buttonQuanLyLoaiDoiTuongThanhToan.Location = new Point(0, 342);
            buttonQuanLyLoaiDoiTuongThanhToan.Name = "buttonQuanLyLoaiDoiTuongThanhToan";
            buttonQuanLyLoaiDoiTuongThanhToan.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyLoaiDoiTuongThanhToan.Size = new Size(200, 32);
            buttonQuanLyLoaiDoiTuongThanhToan.TabIndex = 9;
            buttonQuanLyLoaiDoiTuongThanhToan.Text = "Quản lý loại đối tượng";
            buttonQuanLyLoaiDoiTuongThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyLoaiDoiTuongThanhToan.UseVisualStyleBackColor = false;
            buttonQuanLyLoaiDoiTuongThanhToan.Click += buttonQuanLyLoaiDoiTuongThanhToan_Click;
            // 
            // buttonQuanLyDichVu
            // 
            buttonQuanLyDichVu.BackColor = Color.Transparent;
            buttonQuanLyDichVu.Cursor = Cursors.Hand;
            buttonQuanLyDichVu.FlatAppearance.BorderSize = 0;
            buttonQuanLyDichVu.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyDichVu.FlatStyle = FlatStyle.Flat;
            buttonQuanLyDichVu.Font = new Font("Segoe UI", 10F);
            buttonQuanLyDichVu.ForeColor = Color.White;
            buttonQuanLyDichVu.Location = new Point(0, 304);
            buttonQuanLyDichVu.Name = "buttonQuanLyDichVu";
            buttonQuanLyDichVu.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyDichVu.Size = new Size(200, 32);
            buttonQuanLyDichVu.TabIndex = 8;
            buttonQuanLyDichVu.Text = "Quản lý dịch vụ";
            buttonQuanLyDichVu.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyDichVu.UseVisualStyleBackColor = false;
            buttonQuanLyDichVu.Click += buttonQuanLyDichVu_Click;
            // 
            // buttonQuanLyGiuong
            // 
            buttonQuanLyGiuong.BackColor = Color.Transparent;
            buttonQuanLyGiuong.Cursor = Cursors.Hand;
            buttonQuanLyGiuong.FlatAppearance.BorderSize = 0;
            buttonQuanLyGiuong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyGiuong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyGiuong.FlatStyle = FlatStyle.Flat;
            buttonQuanLyGiuong.Font = new Font("Segoe UI", 10F);
            buttonQuanLyGiuong.ForeColor = Color.White;
            buttonQuanLyGiuong.Location = new Point(-1, 266);
            buttonQuanLyGiuong.Name = "buttonQuanLyGiuong";
            buttonQuanLyGiuong.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyGiuong.Size = new Size(200, 32);
            buttonQuanLyGiuong.TabIndex = 7;
            buttonQuanLyGiuong.Text = "Quản lý giường";
            buttonQuanLyGiuong.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyGiuong.UseVisualStyleBackColor = false;
            buttonQuanLyGiuong.Click += buttonQuanLyGiuong_Click;
            // 
            // buttonQuanLyPhong
            // 
            buttonQuanLyPhong.BackColor = Color.Transparent;
            buttonQuanLyPhong.Cursor = Cursors.Hand;
            buttonQuanLyPhong.FlatAppearance.BorderSize = 0;
            buttonQuanLyPhong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyPhong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyPhong.FlatStyle = FlatStyle.Flat;
            buttonQuanLyPhong.Font = new Font("Segoe UI", 10F);
            buttonQuanLyPhong.ForeColor = Color.White;
            buttonQuanLyPhong.Location = new Point(0, 228);
            buttonQuanLyPhong.Name = "buttonQuanLyPhong";
            buttonQuanLyPhong.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyPhong.Size = new Size(200, 32);
            buttonQuanLyPhong.TabIndex = 6;
            buttonQuanLyPhong.Text = "Quản lý phòng";
            buttonQuanLyPhong.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyPhong.UseVisualStyleBackColor = false;
            buttonQuanLyPhong.Click += buttonQuanLyPhong_Click;
            // 
            // buttonQuanLyKhoa
            // 
            buttonQuanLyKhoa.BackColor = Color.Transparent;
            buttonQuanLyKhoa.Cursor = Cursors.Hand;
            buttonQuanLyKhoa.FlatAppearance.BorderSize = 0;
            buttonQuanLyKhoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyKhoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyKhoa.FlatStyle = FlatStyle.Flat;
            buttonQuanLyKhoa.Font = new Font("Segoe UI", 10F);
            buttonQuanLyKhoa.ForeColor = Color.White;
            buttonQuanLyKhoa.Location = new Point(0, 190);
            buttonQuanLyKhoa.Name = "buttonQuanLyKhoa";
            buttonQuanLyKhoa.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyKhoa.Size = new Size(200, 32);
            buttonQuanLyKhoa.TabIndex = 5;
            buttonQuanLyKhoa.Text = "Quản lý khoa";
            buttonQuanLyKhoa.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyKhoa.UseVisualStyleBackColor = false;
            buttonQuanLyKhoa.Click += buttonQuanLyKhoa_Click;
            // 
            // buttonQuanLyNhatKyHoatDong
            // 
            buttonQuanLyNhatKyHoatDong.BackColor = Color.Transparent;
            buttonQuanLyNhatKyHoatDong.Cursor = Cursors.Hand;
            buttonQuanLyNhatKyHoatDong.FlatAppearance.BorderSize = 0;
            buttonQuanLyNhatKyHoatDong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyNhatKyHoatDong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyNhatKyHoatDong.FlatStyle = FlatStyle.Flat;
            buttonQuanLyNhatKyHoatDong.Font = new Font("Segoe UI", 10F);
            buttonQuanLyNhatKyHoatDong.ForeColor = Color.White;
            buttonQuanLyNhatKyHoatDong.Location = new Point(0, 152);
            buttonQuanLyNhatKyHoatDong.Name = "buttonQuanLyNhatKyHoatDong";
            buttonQuanLyNhatKyHoatDong.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyNhatKyHoatDong.Size = new Size(200, 32);
            buttonQuanLyNhatKyHoatDong.TabIndex = 4;
            buttonQuanLyNhatKyHoatDong.Text = "Quản lý nhật ký";
            buttonQuanLyNhatKyHoatDong.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyNhatKyHoatDong.UseVisualStyleBackColor = false;
            buttonQuanLyNhatKyHoatDong.Click += buttonQuanLyNhatKyHoatDong_Click;
            // 
            // labelTenVaiTro
            // 
            labelTenVaiTro.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTenVaiTro.ForeColor = Color.White;
            labelTenVaiTro.Location = new Point(16, 10);
            labelTenVaiTro.Name = "labelTenVaiTro";
            labelTenVaiTro.Size = new Size(174, 42);
            labelTenVaiTro.TabIndex = 0;
            labelTenVaiTro.Text = "QUẢN TRỊ VIÊN";
            labelTenVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // sidebarLine
            // 
            sidebarLine.BackColor = Color.FromArgb(60, 122, 117);
            sidebarLine.Location = new Point(16, 56);
            sidebarLine.Name = "sidebarLine";
            sidebarLine.Size = new Size(168, 1);
            sidebarLine.TabIndex = 1;
            // 
            // buttonQuanLyNguoiDung
            // 
            buttonQuanLyNguoiDung.BackColor = Color.Transparent;
            buttonQuanLyNguoiDung.Cursor = Cursors.Hand;
            buttonQuanLyNguoiDung.FlatAppearance.BorderSize = 0;
            buttonQuanLyNguoiDung.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyNguoiDung.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyNguoiDung.FlatStyle = FlatStyle.Flat;
            buttonQuanLyNguoiDung.Font = new Font("Segoe UI", 10F);
            buttonQuanLyNguoiDung.ForeColor = Color.White;
            buttonQuanLyNguoiDung.Location = new Point(0, 76);
            buttonQuanLyNguoiDung.Name = "buttonQuanLyNguoiDung";
            buttonQuanLyNguoiDung.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyNguoiDung.Size = new Size(200, 32);
            buttonQuanLyNguoiDung.TabIndex = 2;
            buttonQuanLyNguoiDung.Text = "Quản lý người dùng";
            buttonQuanLyNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyNguoiDung.UseVisualStyleBackColor = false;
            buttonQuanLyNguoiDung.Click += buttonQuanLyNguoiDung_Click;
            // 
            // buttonQuanLyVaiTro
            // 
            buttonQuanLyVaiTro.BackColor = Color.Transparent;
            buttonQuanLyVaiTro.Cursor = Cursors.Hand;
            buttonQuanLyVaiTro.FlatAppearance.BorderSize = 0;
            buttonQuanLyVaiTro.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyVaiTro.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyVaiTro.FlatStyle = FlatStyle.Flat;
            buttonQuanLyVaiTro.Font = new Font("Segoe UI", 10F);
            buttonQuanLyVaiTro.ForeColor = Color.White;
            buttonQuanLyVaiTro.Location = new Point(0, 114);
            buttonQuanLyVaiTro.Name = "buttonQuanLyVaiTro";
            buttonQuanLyVaiTro.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyVaiTro.Size = new Size(200, 32);
            buttonQuanLyVaiTro.TabIndex = 3;
            buttonQuanLyVaiTro.Text = "Quản lý vai trò";
            buttonQuanLyVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyVaiTro.UseVisualStyleBackColor = false;
            buttonQuanLyVaiTro.Click += buttonQuanLyVaiTro_Click;
            // 
            // panelNoiDung
            // 
            panelNoiDung.BackColor = Color.FromArgb(240, 240, 240);
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(202, 88);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Size = new Size(1157, 660);
            panelNoiDung.TabIndex = 2;
            // 
            // GiaoDienAdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 244);
            ClientSize = new Size(1359, 748);
            Controls.Add(panelNoiDung);
            Controls.Add(panelSidebar);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1016, 639);
            Name = "GiaoDienAdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý bệnh nhân";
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
        private Button buttonQuanLyNguoiDung;
        private Button buttonQuanLyVaiTro;
        private Panel panelNoiDung;
        private Button buttonQuanLyNhatKyHoatDong;
        private Button buttonQuanLyKhoa;
        private Button buttonQuanLyPhong;
        private Button buttonQuanLyGiuong;
        private Button buttonQuanLyDichVu;
        private Button buttonQuanLyLoaiDoiTuongThanhToan;
        private Button buttonQuanLyBenhNhan;
        private Button buttonQuanLyPhieuNhapVien;
        private Button buttonQuanLyPhanGiuong;
        private Button buttonQuanLyPhieuXuatVien;
        private Button buttonQuanLyBangKe;
        private Button buttonQuanLyHoaDon;
        private Button buttonBaoCaoThongKe;
    }
}

