namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    partial class QuanLyBangKeUserControl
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
            buttonLapBangKe = new Button();
            buttonThemChiTiet = new Button();
            buttonSuaChiTiet = new Button();
            buttonXoaChiTiet = new Button();
            buttonChot = new Button();
            buttonHuy = new Button();
            buttonIn = new Button();
            buttonLamMoi = new Button();
            splitContainerChinh = new SplitContainer();
            dataGridViewBangKe = new DataGridView();
            MaBangKe = new DataGridViewTextBoxColumn();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            SoCCCD = new DataGridViewTextBoxColumn();
            NgayVao = new DataGridViewTextBoxColumn();
            NgayRa = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            TrangThaiBangKe = new DataGridViewTextBoxColumn();
            labelChiTiet = new Label();
            dataGridViewChiTiet = new DataGridView();
            TenKhoanMuc = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            TrongPhamViBHYT = new DataGridViewTextBoxColumn();
            GiaTranBHYT = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerChinh).BeginInit();
            splitContainerChinh.Panel1.SuspendLayout();
            splitContainerChinh.Panel2.SuspendLayout();
            splitContainerChinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBangKe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChiTiet).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Controls.Add(buttonLapBangKe);
            panelHeader.Controls.Add(buttonThemChiTiet);
            panelHeader.Controls.Add(buttonSuaChiTiet);
            panelHeader.Controls.Add(buttonXoaChiTiet);
            panelHeader.Controls.Add(buttonChot);
            panelHeader.Controls.Add(buttonHuy);
            panelHeader.Controls.Add(buttonIn);
            panelHeader.Controls.Add(buttonLamMoi);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 96);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 95);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1157, 1);
            panelHeaderLine.TabIndex = 9;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(290, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý bảng kê chi phí";
            // 
            // buttonLapBangKe
            // 
            buttonLapBangKe.Location = new Point(16, 52);
            buttonLapBangKe.Name = "buttonLapBangKe";
            buttonLapBangKe.Size = new Size(108, 32);
            buttonLapBangKe.TabIndex = 1;
            buttonLapBangKe.Text = "Lập bảng kê";
            buttonLapBangKe.UseVisualStyleBackColor = true;
            buttonLapBangKe.Click += buttonLapBangKe_Click;
            // 
            // buttonThemChiTiet
            // 
            buttonThemChiTiet.Location = new Point(130, 52);
            buttonThemChiTiet.Name = "buttonThemChiTiet";
            buttonThemChiTiet.Size = new Size(104, 32);
            buttonThemChiTiet.TabIndex = 2;
            buttonThemChiTiet.Text = "Thêm chi tiết";
            buttonThemChiTiet.UseVisualStyleBackColor = true;
            buttonThemChiTiet.Click += buttonThemChiTiet_Click;
            // 
            // buttonSuaChiTiet
            // 
            buttonSuaChiTiet.Location = new Point(240, 52);
            buttonSuaChiTiet.Name = "buttonSuaChiTiet";
            buttonSuaChiTiet.Size = new Size(96, 32);
            buttonSuaChiTiet.TabIndex = 3;
            buttonSuaChiTiet.Text = "Sửa chi tiết";
            buttonSuaChiTiet.UseVisualStyleBackColor = true;
            buttonSuaChiTiet.Click += buttonSuaChiTiet_Click;
            // 
            // buttonXoaChiTiet
            // 
            buttonXoaChiTiet.Location = new Point(342, 52);
            buttonXoaChiTiet.Name = "buttonXoaChiTiet";
            buttonXoaChiTiet.Size = new Size(94, 32);
            buttonXoaChiTiet.TabIndex = 4;
            buttonXoaChiTiet.Text = "Xóa chi tiết";
            buttonXoaChiTiet.UseVisualStyleBackColor = true;
            buttonXoaChiTiet.Click += buttonXoaChiTiet_Click;
            // 
            // buttonChot
            // 
            buttonChot.Location = new Point(442, 52);
            buttonChot.Name = "buttonChot";
            buttonChot.Size = new Size(80, 32);
            buttonChot.TabIndex = 5;
            buttonChot.Text = "Chốt";
            buttonChot.UseVisualStyleBackColor = true;
            buttonChot.Click += buttonChot_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(528, 52);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(80, 32);
            buttonHuy.TabIndex = 6;
            buttonHuy.Text = "Hủy";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // buttonIn
            // 
            buttonIn.Location = new Point(614, 52);
            buttonIn.Name = "buttonIn";
            buttonIn.Size = new Size(100, 32);
            buttonIn.TabIndex = 7;
            buttonIn.Text = "In bảng kê";
            buttonIn.UseVisualStyleBackColor = true;
            buttonIn.Click += buttonIn_Click;
            // 
            // buttonLamMoi
            // 
            buttonLamMoi.Location = new Point(720, 52);
            buttonLamMoi.Name = "buttonLamMoi";
            buttonLamMoi.Size = new Size(90, 32);
            buttonLamMoi.TabIndex = 8;
            buttonLamMoi.Text = "Làm mới";
            buttonLamMoi.UseVisualStyleBackColor = true;
            buttonLamMoi.Click += buttonLamMoi_Click;
            // 
            // splitContainerChinh
            // 
            splitContainerChinh.Dock = DockStyle.Fill;
            splitContainerChinh.Location = new Point(0, 96);
            splitContainerChinh.Name = "splitContainerChinh";
            splitContainerChinh.Orientation = Orientation.Horizontal;
            // 
            // splitContainerChinh.Panel1
            // 
            splitContainerChinh.Panel1.Controls.Add(dataGridViewBangKe);
            splitContainerChinh.Panel1MinSize = 160;
            // 
            // splitContainerChinh.Panel2
            // 
            splitContainerChinh.Panel2.Controls.Add(dataGridViewChiTiet);
            splitContainerChinh.Panel2.Controls.Add(labelChiTiet);
            splitContainerChinh.Panel2MinSize = 180;
            splitContainerChinh.Size = new Size(1157, 564);
            splitContainerChinh.SplitterDistance = 250;
            splitContainerChinh.TabIndex = 1;
            // 
            // dataGridViewBangKe
            // 
            dataGridViewBangKe.AllowUserToAddRows = false;
            dataGridViewBangKe.AllowUserToDeleteRows = false;
            dataGridViewBangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBangKe.Columns.AddRange(new DataGridViewColumn[]
            {
                MaBangKe, MaDotDieuTri, HoTenBenhNhan, SoCCCD, NgayVao, NgayRa, NgayLap, TongTien, TrangThaiBangKe
            });
            dataGridViewBangKe.Dock = DockStyle.Fill;
            dataGridViewBangKe.Location = new Point(0, 0);
            dataGridViewBangKe.MultiSelect = false;
            dataGridViewBangKe.Name = "dataGridViewBangKe";
            dataGridViewBangKe.ReadOnly = true;
            dataGridViewBangKe.RowHeadersWidth = 51;
            dataGridViewBangKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBangKe.Size = new Size(1157, 250);
            dataGridViewBangKe.TabIndex = 0;
            dataGridViewBangKe.SelectionChanged += dataGridViewBangKe_SelectionChanged;
            // 
            // MaBangKe
            // 
            MaBangKe.HeaderText = "Mã bảng kê";
            MaBangKe.MinimumWidth = 6;
            MaBangKe.Name = "MaBangKe";
            MaBangKe.ReadOnly = true;
            // 
            // MaDotDieuTri
            // 
            MaDotDieuTri.HeaderText = "Đợt điều trị";
            MaDotDieuTri.MinimumWidth = 6;
            MaDotDieuTri.Name = "MaDotDieuTri";
            MaDotDieuTri.ReadOnly = true;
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
            // NgayVao
            // 
            NgayVao.HeaderText = "Ngày vào";
            NgayVao.MinimumWidth = 6;
            NgayVao.Name = "NgayVao";
            NgayVao.ReadOnly = true;
            // 
            // NgayRa
            // 
            NgayRa.HeaderText = "Ngày ra";
            NgayRa.MinimumWidth = 6;
            NgayRa.Name = "NgayRa";
            NgayRa.ReadOnly = true;
            // 
            // NgayLap
            // 
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            NgayLap.ReadOnly = true;
            // 
            // TongTien
            // 
            TongTien.HeaderText = "Tổng tiền (đ)";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            TongTien.ReadOnly = true;
            // 
            // TrangThaiBangKe
            // 
            TrangThaiBangKe.HeaderText = "Trạng thái";
            TrangThaiBangKe.MinimumWidth = 6;
            TrangThaiBangKe.Name = "TrangThaiBangKe";
            TrangThaiBangKe.ReadOnly = true;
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
            labelChiTiet.Text = "Chi tiết bảng kê";
            // 
            // dataGridViewChiTiet
            // 
            dataGridViewChiTiet.AllowUserToAddRows = false;
            dataGridViewChiTiet.AllowUserToDeleteRows = false;
            dataGridViewChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewChiTiet.Columns.AddRange(new DataGridViewColumn[]
            {
                TenKhoanMuc, DonViTinh, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT, GiaTranBHYT
            });
            dataGridViewChiTiet.Dock = DockStyle.Fill;
            dataGridViewChiTiet.Location = new Point(0, 30);
            dataGridViewChiTiet.MultiSelect = false;
            dataGridViewChiTiet.Name = "dataGridViewChiTiet";
            dataGridViewChiTiet.ReadOnly = true;
            dataGridViewChiTiet.RowHeadersWidth = 51;
            dataGridViewChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewChiTiet.Size = new Size(1157, 284);
            dataGridViewChiTiet.TabIndex = 0;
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
            // TrongPhamViBHYT
            // 
            TrongPhamViBHYT.HeaderText = "Trong phạm vi BHYT";
            TrongPhamViBHYT.MinimumWidth = 6;
            TrongPhamViBHYT.Name = "TrongPhamViBHYT";
            TrongPhamViBHYT.ReadOnly = true;
            // 
            // GiaTranBHYT
            // 
            GiaTranBHYT.HeaderText = "Giá trần BHYT (đ)";
            GiaTranBHYT.MinimumWidth = 6;
            GiaTranBHYT.Name = "GiaTranBHYT";
            GiaTranBHYT.ReadOnly = true;
            // 
            // QuanLyBangKeUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainerChinh);
            Controls.Add(panelHeader);
            Name = "QuanLyBangKeUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            splitContainerChinh.Panel1.ResumeLayout(false);
            splitContainerChinh.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerChinh).EndInit();
            splitContainerChinh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBangKe).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChiTiet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTieuDe;
        private Button buttonLapBangKe;
        private Button buttonThemChiTiet;
        private Button buttonSuaChiTiet;
        private Button buttonXoaChiTiet;
        private Button buttonChot;
        private Button buttonHuy;
        private Button buttonIn;
        private Button buttonLamMoi;
        private SplitContainer splitContainerChinh;
        private DataGridView dataGridViewBangKe;
        private DataGridViewTextBoxColumn MaBangKe;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn SoCCCD;
        private DataGridViewTextBoxColumn NgayVao;
        private DataGridViewTextBoxColumn NgayRa;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn TrangThaiBangKe;
        private Label labelChiTiet;
        private DataGridView dataGridViewChiTiet;
        private DataGridViewTextBoxColumn TenKhoanMuc;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
        private DataGridViewTextBoxColumn TrongPhamViBHYT;
        private DataGridViewTextBoxColumn GiaTranBHYT;
    }
}
