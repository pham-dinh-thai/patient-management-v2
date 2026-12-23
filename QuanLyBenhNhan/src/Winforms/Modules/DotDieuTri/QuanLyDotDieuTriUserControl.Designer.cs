namespace QuanLyBenhNhan.Winforms.Modules.DotDieuTri
{
    partial class QuanLyDotDieuTriUserControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewDotDieuTri = new DataGridView();
            MaDotDieuTri = new DataGridViewTextBoxColumn();
            MaPhieuNhap = new DataGridViewTextBoxColumn();
            HoTenBenhNhan = new DataGridViewTextBoxColumn();
            NgayVao = new DataGridViewTextBoxColumn();
            NgayXuatVien = new DataGridViewTextBoxColumn();
            TenKhoa = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenGiuong = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            MaGiuongHienTai = new DataGridViewTextBoxColumn();
            panelButtons = new Panel();
            buttonXemLichSu = new Button();
            buttonChonChuyenGiuong = new Button();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            textTimKiem = new TextBox();
            labelTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDotDieuTri).BeginInit();
            panelButtons.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewDotDieuTri
            // 
            dataGridViewDotDieuTri.AllowUserToAddRows = false;
            dataGridViewDotDieuTri.AllowUserToDeleteRows = false;
            dataGridViewDotDieuTri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDotDieuTri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDotDieuTri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDotDieuTri.Columns.AddRange(new DataGridViewColumn[] {
                MaDotDieuTri, MaPhieuNhap, HoTenBenhNhan, NgayVao, NgayXuatVien,
                TenKhoa, TenPhong, TenGiuong, TrangThai, MaGiuongHienTai });
            dataGridViewDotDieuTri.Location = new Point(0, 92);
            dataGridViewDotDieuTri.MultiSelect = false;
            dataGridViewDotDieuTri.Name = "dataGridViewDotDieuTri";
            dataGridViewDotDieuTri.ReadOnly = true;
            dataGridViewDotDieuTri.RowHeadersWidth = 51;
            dataGridViewDotDieuTri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDotDieuTri.Size = new Size(1005, 568);
            dataGridViewDotDieuTri.TabIndex = 2;
            // 
            // MaDotDieuTri
            // 
            MaDotDieuTri.HeaderText = "Mã đợt";
            MaDotDieuTri.MinimumWidth = 6;
            MaDotDieuTri.Name = "MaDotDieuTri";
            MaDotDieuTri.ReadOnly = true;
            // 
            // MaPhieuNhap
            // 
            MaPhieuNhap.HeaderText = "Phiếu nhập";
            MaPhieuNhap.MinimumWidth = 6;
            MaPhieuNhap.Name = "MaPhieuNhap";
            MaPhieuNhap.ReadOnly = true;
            // 
            // HoTenBenhNhan
            // 
            HoTenBenhNhan.HeaderText = "Bệnh nhân";
            HoTenBenhNhan.MinimumWidth = 6;
            HoTenBenhNhan.Name = "HoTenBenhNhan";
            HoTenBenhNhan.ReadOnly = true;
            // 
            // NgayVao
            // 
            NgayVao.HeaderText = "Ngày vào";
            NgayVao.MinimumWidth = 6;
            NgayVao.Name = "NgayVao";
            NgayVao.ReadOnly = true;
            // 
            // NgayXuatVien
            // 
            NgayXuatVien.HeaderText = "Ngày xuất viện";
            NgayXuatVien.MinimumWidth = 6;
            NgayXuatVien.Name = "NgayXuatVien";
            NgayXuatVien.ReadOnly = true;
            // 
            // TenKhoa
            // 
            TenKhoa.HeaderText = "Khoa";
            TenKhoa.MinimumWidth = 6;
            TenKhoa.Name = "TenKhoa";
            TenKhoa.ReadOnly = true;
            // 
            // TenPhong
            // 
            TenPhong.HeaderText = "Phòng";
            TenPhong.MinimumWidth = 6;
            TenPhong.Name = "TenPhong";
            TenPhong.ReadOnly = true;
            // 
            // TenGiuong
            // 
            TenGiuong.HeaderText = "Giường hiện tại";
            TenGiuong.MinimumWidth = 6;
            TenGiuong.Name = "TenGiuong";
            TenGiuong.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // MaGiuongHienTai
            // 
            MaGiuongHienTai.HeaderText = "MaGiuongHienTai";
            MaGiuongHienTai.MinimumWidth = 6;
            MaGiuongHienTai.Name = "MaGiuongHienTai";
            MaGiuongHienTai.ReadOnly = true;
            MaGiuongHienTai.Visible = false;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXemLichSu);
            panelButtons.Controls.Add(buttonChonChuyenGiuong);
            panelButtons.Location = new Point(1005, 92);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(152, 568);
            panelButtons.TabIndex = 1;
            // 
            // buttonChonChuyenGiuong
            // 
            buttonChonChuyenGiuong.Location = new Point(7, 12);
            buttonChonChuyenGiuong.Name = "buttonChonChuyenGiuong";
            buttonChonChuyenGiuong.Size = new Size(138, 36);
            buttonChonChuyenGiuong.TabIndex = 1;
            buttonChonChuyenGiuong.Text = "Chọn / Chuyển giường";
            buttonChonChuyenGiuong.UseVisualStyleBackColor = true;
            buttonChonChuyenGiuong.Click += buttonChonChuyenGiuong_Click;
            // 
            // buttonXemLichSu
            // 
            buttonXemLichSu.Location = new Point(7, 56);
            buttonXemLichSu.Name = "buttonXemLichSu";
            buttonXemLichSu.Size = new Size(138, 32);
            buttonXemLichSu.TabIndex = 2;
            buttonXemLichSu.Text = "Lịch sử giường";
            buttonXemLichSu.UseVisualStyleBackColor = true;
            buttonXemLichSu.Click += buttonXemLichSu_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(buttonTimKiem);
            panelHeader.Controls.Add(textTimKiem);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 92);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 91);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1157, 1);
            panelHeaderLine.TabIndex = 3;
            // 
            // buttonTimKiem
            // 
            buttonTimKiem.Location = new Point(326, 52);
            buttonTimKiem.Name = "buttonTimKiem";
            buttonTimKiem.Size = new Size(92, 30);
            buttonTimKiem.TabIndex = 2;
            buttonTimKiem.Text = "Tìm kiếm";
            buttonTimKiem.UseVisualStyleBackColor = true;
            buttonTimKiem.Click += buttonTimKiem_Click;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã đợt, phiếu nhập, bệnh nhân, giường";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            textTimKiem.KeyDown += textTimKiem_KeyDown;
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(276, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý đợt điều trị";
            // 
            // QuanLyDotDieuTriUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(panelButtons);
            Controls.Add(dataGridViewDotDieuTri);
            Name = "QuanLyDotDieuTriUserControl";
            Size = new Size(1157, 660);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDotDieuTri).EndInit();
            panelButtons.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewDotDieuTri;
        private DataGridViewTextBoxColumn MaDotDieuTri;
        private DataGridViewTextBoxColumn MaPhieuNhap;
        private DataGridViewTextBoxColumn HoTenBenhNhan;
        private DataGridViewTextBoxColumn NgayVao;
        private DataGridViewTextBoxColumn NgayXuatVien;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenGiuong;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn MaGiuongHienTai;
        private Panel panelButtons;
        private Button buttonXemLichSu;
        private Button buttonChonChuyenGiuong;
        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private TextBox textTimKiem;
        private Label labelTieuDe;
    }
}
