namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    partial class QuanLyHoaDonUserControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            labelTieuDe = new Label();
            labelTuNgay = new Label();
            dateTimePickerTu = new DateTimePicker();
            labelDenNgay = new Label();
            dateTimePickerDen = new DateTimePicker();
            labelTrangThai = new Label();
            comboBoxTrangThai = new ComboBox();
            buttonLoc = new Button();
            buttonLamMoi = new Button();
            buttonLapHoaDon = new Button();
            buttonThanhToan = new Button();
            buttonHuyHoaDon = new Button();
            buttonInHoaDon = new Button();
            splitContainerChinh = new SplitContainer();
            dataGridViewHoaDon = new DataGridView();
            MaHoaDon = new DataGridViewTextBoxColumn();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            MaBangKe = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            SoCCCD = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            TrangThaiHienThi = new DataGridViewTextBoxColumn();
            TongChiPhi = new DataGridViewTextBoxColumn();
            TienBHYTTra = new DataGridViewTextBoxColumn();
            BenhNhanTra = new DataGridViewTextBoxColumn();
            DaTamUng = new DataGridViewTextBoxColumn();
            ConNo = new DataGridViewTextBoxColumn();
            SoTienDaThanhToan = new DataGridViewTextBoxColumn();
            DaThanhToan = new DataGridViewTextBoxColumn();
            DaHuy = new DataGridViewTextBoxColumn();
            dataGridViewChiTiet = new DataGridView();
            TenKhoanMuc = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            TrongPhamViBHYTHienThi = new DataGridViewTextBoxColumn();
            GiaTranBHYT = new DataGridViewTextBoxColumn();
            labelChiTiet = new Label();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerChinh).BeginInit();
            splitContainerChinh.Panel1.SuspendLayout();
            splitContainerChinh.Panel2.SuspendLayout();
            splitContainerChinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHoaDon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChiTiet).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Controls.Add(labelTuNgay);
            panelHeader.Controls.Add(dateTimePickerTu);
            panelHeader.Controls.Add(labelDenNgay);
            panelHeader.Controls.Add(dateTimePickerDen);
            panelHeader.Controls.Add(labelTrangThai);
            panelHeader.Controls.Add(comboBoxTrangThai);
            panelHeader.Controls.Add(buttonLoc);
            panelHeader.Controls.Add(buttonLamMoi);
            panelHeader.Controls.Add(buttonLapHoaDon);
            panelHeader.Controls.Add(buttonThanhToan);
            panelHeader.Controls.Add(buttonHuyHoaDon);
            panelHeader.Controls.Add(buttonInHoaDon);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 148);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 147);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1157, 1);
            panelHeaderLine.TabIndex = 20;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(301, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý hóa đơn viện phí";
            // 
            // labelTuNgay
            // 
            labelTuNgay.AutoSize = true;
            labelTuNgay.Location = new Point(16, 54);
            labelTuNgay.Name = "labelTuNgay";
            labelTuNgay.Size = new Size(62, 20);
            labelTuNgay.TabIndex = 1;
            labelTuNgay.Text = "Từ ngày";
            // 
            // dateTimePickerTu
            // 
            dateTimePickerTu.Format = DateTimePickerFormat.Short;
            dateTimePickerTu.Location = new Point(90, 50);
            dateTimePickerTu.Name = "dateTimePickerTu";
            dateTimePickerTu.Size = new Size(130, 27);
            dateTimePickerTu.TabIndex = 2;
            // 
            // labelDenNgay
            // 
            labelDenNgay.AutoSize = true;
            labelDenNgay.Location = new Point(232, 54);
            labelDenNgay.Name = "labelDenNgay";
            labelDenNgay.Size = new Size(72, 20);
            labelDenNgay.TabIndex = 3;
            labelDenNgay.Text = "Đến ngày";
            // 
            // dateTimePickerDen
            // 
            dateTimePickerDen.Format = DateTimePickerFormat.Short;
            dateTimePickerDen.Location = new Point(312, 50);
            dateTimePickerDen.Name = "dateTimePickerDen";
            dateTimePickerDen.Size = new Size(130, 27);
            dateTimePickerDen.TabIndex = 4;
            // 
            // labelTrangThai
            // 
            labelTrangThai.AutoSize = true;
            labelTrangThai.Location = new Point(458, 54);
            labelTrangThai.Name = "labelTrangThai";
            labelTrangThai.Size = new Size(75, 20);
            labelTrangThai.TabIndex = 5;
            labelTrangThai.Text = "Trạng thái";
            // 
            // comboBoxTrangThai
            // 
            comboBoxTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTrangThai.FormattingEnabled = true;
            comboBoxTrangThai.Location = new Point(540, 50);
            comboBoxTrangThai.Name = "comboBoxTrangThai";
            comboBoxTrangThai.Size = new Size(180, 28);
            comboBoxTrangThai.TabIndex = 6;
            // 
            // buttonLoc
            // 
            buttonLoc.Location = new Point(732, 49);
            buttonLoc.Name = "buttonLoc";
            buttonLoc.Size = new Size(80, 30);
            buttonLoc.TabIndex = 7;
            buttonLoc.Text = "Lọc";
            buttonLoc.UseVisualStyleBackColor = true;
            buttonLoc.Click += buttonLoc_Click;
            // 
            // buttonLamMoi
            // 
            buttonLamMoi.Location = new Point(818, 49);
            buttonLamMoi.Name = "buttonLamMoi";
            buttonLamMoi.Size = new Size(90, 30);
            buttonLamMoi.TabIndex = 8;
            buttonLamMoi.Text = "Làm mới";
            buttonLamMoi.UseVisualStyleBackColor = true;
            buttonLamMoi.Click += buttonLamMoi_Click;
            // 
            // buttonLapHoaDon
            // 
            buttonLapHoaDon.Location = new Point(16, 96);
            buttonLapHoaDon.Name = "buttonLapHoaDon";
            buttonLapHoaDon.Size = new Size(110, 34);
            buttonLapHoaDon.TabIndex = 10;
            buttonLapHoaDon.Text = "Lập hóa đơn";
            buttonLapHoaDon.UseVisualStyleBackColor = true;
            buttonLapHoaDon.Click += buttonLapHoaDon_Click;
            // 
            // buttonThanhToan
            // 
            buttonThanhToan.Location = new Point(132, 96);
            buttonThanhToan.Name = "buttonThanhToan";
            buttonThanhToan.Size = new Size(100, 34);
            buttonThanhToan.TabIndex = 11;
            buttonThanhToan.Text = "Thanh toán";
            buttonThanhToan.UseVisualStyleBackColor = true;
            buttonThanhToan.Click += buttonThanhToan_Click;
            // 
            // buttonHuyHoaDon
            // 
            buttonHuyHoaDon.Location = new Point(238, 96);
            buttonHuyHoaDon.Name = "buttonHuyHoaDon";
            buttonHuyHoaDon.Size = new Size(100, 34);
            buttonHuyHoaDon.TabIndex = 12;
            buttonHuyHoaDon.Text = "Hủy hóa đơn";
            buttonHuyHoaDon.UseVisualStyleBackColor = true;
            buttonHuyHoaDon.Click += buttonHuyHoaDon_Click;
            // 
            // buttonInHoaDon
            // 
            buttonInHoaDon.Location = new Point(344, 96);
            buttonInHoaDon.Name = "buttonInHoaDon";
            buttonInHoaDon.Size = new Size(100, 34);
            buttonInHoaDon.TabIndex = 13;
            buttonInHoaDon.Text = "In hóa đơn";
            buttonInHoaDon.UseVisualStyleBackColor = true;
            buttonInHoaDon.Click += buttonInHoaDon_Click;
            // 
            // splitContainerChinh
            // 
            splitContainerChinh.Dock = DockStyle.Fill;
            splitContainerChinh.Location = new Point(0, 148);
            splitContainerChinh.Name = "splitContainerChinh";
            splitContainerChinh.Orientation = Orientation.Horizontal;
            // 
            // splitContainerChinh.Panel1
            // 
            splitContainerChinh.Panel1.Controls.Add(dataGridViewHoaDon);
            splitContainerChinh.Panel1MinSize = 160;
            // 
            // splitContainerChinh.Panel2
            // 
            splitContainerChinh.Panel2.Controls.Add(dataGridViewChiTiet);
            splitContainerChinh.Panel2.Controls.Add(labelChiTiet);
            splitContainerChinh.Panel2MinSize = 180;
            splitContainerChinh.Size = new Size(1157, 512);
            splitContainerChinh.SplitterDistance = 240;
            splitContainerChinh.TabIndex = 1;
            // 
            // dataGridViewHoaDon
            // 
            dataGridViewHoaDon.AllowUserToAddRows = false;
            dataGridViewHoaDon.AllowUserToDeleteRows = false;
            dataGridViewHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHoaDon.Columns.AddRange(new DataGridViewColumn[] { MaHoaDon, MaDotDieuTri, MaBangKe, HoTenBenhNhan, SoCCCD, NgayTao, TrangThaiHienThi, TongChiPhi, TienBHYTTra, BenhNhanTra, DaTamUng, ConNo, SoTienDaThanhToan, DaThanhToan, DaHuy });
            dataGridViewHoaDon.Dock = DockStyle.Fill;
            dataGridViewHoaDon.Location = new Point(0, 0);
            dataGridViewHoaDon.MultiSelect = false;
            dataGridViewHoaDon.Name = "dataGridViewHoaDon";
            dataGridViewHoaDon.ReadOnly = true;
            dataGridViewHoaDon.RowHeadersWidth = 51;
            dataGridViewHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewHoaDon.Size = new Size(1157, 240);
            dataGridViewHoaDon.TabIndex = 0;
            dataGridViewHoaDon.SelectionChanged += dataGridViewHoaDon_SelectionChanged;
            // 
            // MaHoaDon
            // 
            MaHoaDon.HeaderText = "Mã HĐ";
            MaHoaDon.MinimumWidth = 6;
            MaHoaDon.Name = "MaHoaDon";
            MaHoaDon.ReadOnly = true;
            // 
            // MaDotDieuTri
            // 
            MaDotDieuTri.HeaderText = "Đợt điều trị";
            MaDotDieuTri.MinimumWidth = 6;
            MaDotDieuTri.Name = "MaDotDieuTri";
            MaDotDieuTri.ReadOnly = true;
            // 
            // MaBangKe
            // 
            MaBangKe.HeaderText = "Bảng kê";
            MaBangKe.MinimumWidth = 6;
            MaBangKe.Name = "MaBangKe";
            MaBangKe.ReadOnly = true;
            // 
            // HoTenBenhNhan
            // 
            HoTenBenhNhan.HeaderText = "Bệnh nhân";
            HoTenBenhNhan.MinimumWidth = 6;
            HoTenBenhNhan.Name = "HoTenBenhNhan";
            HoTenBenhNhan.ReadOnly = true;
            // 
            // SoCCCD
            // 
            SoCCCD.HeaderText = "CCCD";
            SoCCCD.MinimumWidth = 6;
            SoCCCD.Name = "SoCCCD";
            SoCCCD.ReadOnly = true;
            // 
            // NgayTao
            // 
            NgayTao.HeaderText = "Ngày lập";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            NgayTao.ReadOnly = true;
            // 
            // TrangThaiHienThi
            // 
            TrangThaiHienThi.HeaderText = "Trạng thái";
            TrangThaiHienThi.MinimumWidth = 6;
            TrangThaiHienThi.Name = "TrangThaiHienThi";
            TrangThaiHienThi.ReadOnly = true;
            // 
            // TongChiPhi
            // 
            TongChiPhi.HeaderText = "Tổng chi phí";
            TongChiPhi.MinimumWidth = 6;
            TongChiPhi.Name = "TongChiPhi";
            TongChiPhi.ReadOnly = true;
            // 
            // TienBHYTTra
            // 
            TienBHYTTra.HeaderText = "BHYT trả";
            TienBHYTTra.MinimumWidth = 6;
            TienBHYTTra.Name = "TienBHYTTra";
            TienBHYTTra.ReadOnly = true;
            // 
            // BenhNhanTra
            // 
            BenhNhanTra.HeaderText = "BN phải trả";
            BenhNhanTra.MinimumWidth = 6;
            BenhNhanTra.Name = "BenhNhanTra";
            BenhNhanTra.ReadOnly = true;
            // 
            // DaTamUng
            // 
            DaTamUng.HeaderText = "Đã tạm ứng";
            DaTamUng.MinimumWidth = 6;
            DaTamUng.Name = "DaTamUng";
            DaTamUng.ReadOnly = true;
            // 
            // ConNo
            // 
            ConNo.HeaderText = "Còn nợ";
            ConNo.MinimumWidth = 6;
            ConNo.Name = "ConNo";
            ConNo.ReadOnly = true;
            // 
            // SoTienDaThanhToan
            // 
            SoTienDaThanhToan.HeaderText = "Đã thanh toán";
            SoTienDaThanhToan.MinimumWidth = 6;
            SoTienDaThanhToan.Name = "SoTienDaThanhToan";
            SoTienDaThanhToan.ReadOnly = true;
            // 
            // DaThanhToan
            // 
            DaThanhToan.HeaderText = "DaThanhToan";
            DaThanhToan.MinimumWidth = 6;
            DaThanhToan.Name = "DaThanhToan";
            DaThanhToan.ReadOnly = true;
            DaThanhToan.Visible = false;
            // 
            // DaHuy
            // 
            DaHuy.HeaderText = "DaHuy";
            DaHuy.MinimumWidth = 6;
            DaHuy.Name = "DaHuy";
            DaHuy.ReadOnly = true;
            DaHuy.Visible = false;
            // 
            // dataGridViewChiTiet
            // 
            dataGridViewChiTiet.AllowUserToAddRows = false;
            dataGridViewChiTiet.AllowUserToDeleteRows = false;
            dataGridViewChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewChiTiet.Columns.AddRange(new DataGridViewColumn[] { TenKhoanMuc, DonViTinh, SoLuong, DonGia, ThanhTien, TrongPhamViBHYTHienThi, GiaTranBHYT });
            dataGridViewChiTiet.Dock = DockStyle.Fill;
            dataGridViewChiTiet.Location = new Point(0, 30);
            dataGridViewChiTiet.MultiSelect = false;
            dataGridViewChiTiet.Name = "dataGridViewChiTiet";
            dataGridViewChiTiet.ReadOnly = true;
            dataGridViewChiTiet.RowHeadersWidth = 51;
            dataGridViewChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewChiTiet.Size = new Size(1157, 238);
            dataGridViewChiTiet.TabIndex = 0;
            dataGridViewChiTiet.CellContentClick += dataGridViewChiTiet_CellContentClick;
            // 
            // TenKhoanMuc
            // 
            TenKhoanMuc.HeaderText = "Khoản mục";
            TenKhoanMuc.MinimumWidth = 6;
            TenKhoanMuc.Name = "TenKhoanMuc";
            TenKhoanMuc.ReadOnly = true;
            // 
            // DonViTinh
            // 
            DonViTinh.HeaderText = "Đơn vị tính";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            DonViTinh.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.HeaderText = "Đơn giá (đ)";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.HeaderText = "Thành tiền (đ)";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // TrongPhamViBHYTHienThi
            // 
            TrongPhamViBHYTHienThi.HeaderText = "Trong phạm vi BHYT";
            TrongPhamViBHYTHienThi.MinimumWidth = 6;
            TrongPhamViBHYTHienThi.Name = "TrongPhamViBHYTHienThi";
            TrongPhamViBHYTHienThi.ReadOnly = true;
            // 
            // GiaTranBHYT
            // 
            GiaTranBHYT.HeaderText = "Giá trần BHYT (đ)";
            GiaTranBHYT.MinimumWidth = 6;
            GiaTranBHYT.Name = "GiaTranBHYT";
            GiaTranBHYT.ReadOnly = true;
            // 
            // labelChiTiet
            // 
            labelChiTiet.BackColor = Color.FromArgb(242, 245, 244);
            labelChiTiet.Dock = DockStyle.Top;
            labelChiTiet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelChiTiet.ForeColor = Color.FromArgb(19, 78, 74);
            labelChiTiet.Location = new Point(0, 0);
            labelChiTiet.Name = "labelChiTiet";
            labelChiTiet.Padding = new Padding(12, 4, 0, 0);
            labelChiTiet.Size = new Size(1157, 30);
            labelChiTiet.TabIndex = 1;
            labelChiTiet.Text = "Chi tiết hóa đơn";
            // 
            // QuanLyHoaDonUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainerChinh);
            Controls.Add(panelHeader);
            Name = "QuanLyHoaDonUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            splitContainerChinh.Panel1.ResumeLayout(false);
            splitContainerChinh.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerChinh).EndInit();
            splitContainerChinh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewHoaDon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChiTiet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTieuDe;
        private Label labelTuNgay;
        private DateTimePicker dateTimePickerTu;
        private Label labelDenNgay;
        private DateTimePicker dateTimePickerDen;
        private Label labelTrangThai;
        private ComboBox comboBoxTrangThai;
        private Button buttonLoc;
        private Button buttonLamMoi;
        private Button buttonLapHoaDon;
        private Button buttonThanhToan;
        private Button buttonHuyHoaDon;
        private Button buttonInHoaDon;
        private SplitContainer splitContainerChinh;
        private DataGridView dataGridViewHoaDon;
        private DataGridViewTextBoxColumn MaHoaDon;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn MaBangKe;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn SoCCCD;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn TrangThaiHienThi;
        private DataGridViewTextBoxColumn TongChiPhi;
        private DataGridViewTextBoxColumn TienBHYTTra;
        private DataGridViewTextBoxColumn BenhNhanTra;
        private DataGridViewTextBoxColumn DaTamUng;
        private DataGridViewTextBoxColumn ConNo;
        private DataGridViewTextBoxColumn SoTienDaThanhToan;
        private DataGridViewTextBoxColumn DaThanhToan;
        private DataGridViewTextBoxColumn DaHuy;
        private Label labelChiTiet;
        private DataGridView dataGridViewChiTiet;
        private DataGridViewTextBoxColumn TenKhoanMuc;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
        private DataGridViewTextBoxColumn TrongPhamViBHYTHienThi;
        private DataGridViewTextBoxColumn GiaTranBHYT;
    }
}
