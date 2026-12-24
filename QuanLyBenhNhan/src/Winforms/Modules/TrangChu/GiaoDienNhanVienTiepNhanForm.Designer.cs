namespace QuanLyBenhNhan.Winforms.Modules.TrangChu
{
    partial class GiaoDienNhanVienTiepNhanForm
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
            buttonQuanLyBenhNhan = new Button();
            buttonTiepNhanBenhNhan = new Button();
            buttonQuanLyDotDieuTri = new Button();
            buttonTinhTrangGiuong = new Button();
            buttonLichSuPhanGiuong = new Button();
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
            labelVaiTro.Text = "NHÂN VIÊN TIẾP NHẬN";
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
            panelSidebar.Controls.Add(buttonLichSuPhanGiuong);
            panelSidebar.Controls.Add(buttonTinhTrangGiuong);
            panelSidebar.Controls.Add(buttonQuanLyDotDieuTri);
            panelSidebar.Controls.Add(buttonTiepNhanBenhNhan);
            panelSidebar.Controls.Add(buttonQuanLyBenhNhan);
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
            labelTenVaiTro.Text = "NHÂN VIÊN TIẾP NHẬN";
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
            buttonQuanLyBenhNhan.Location = new Point(0, 98);
            buttonQuanLyBenhNhan.Name = "buttonQuanLyBenhNhan";
            buttonQuanLyBenhNhan.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyBenhNhan.Size = new Size(200, 42);
            buttonQuanLyBenhNhan.TabIndex = 2;
            buttonQuanLyBenhNhan.Text = "Quản lý bệnh nhân";
            buttonQuanLyBenhNhan.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyBenhNhan.UseVisualStyleBackColor = false;
            buttonQuanLyBenhNhan.Click += buttonQuanLyBenhNhan_Click;
            // 
            // buttonTiepNhanBenhNhan
            // 
            buttonTiepNhanBenhNhan.BackColor = Color.Transparent;
            buttonTiepNhanBenhNhan.Cursor = Cursors.Hand;
            buttonTiepNhanBenhNhan.FlatAppearance.BorderSize = 0;
            buttonTiepNhanBenhNhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonTiepNhanBenhNhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonTiepNhanBenhNhan.FlatStyle = FlatStyle.Flat;
            buttonTiepNhanBenhNhan.Font = new Font("Segoe UI", 10F);
            buttonTiepNhanBenhNhan.ForeColor = Color.White;
            buttonTiepNhanBenhNhan.Location = new Point(0, 146);
            buttonTiepNhanBenhNhan.Name = "buttonTiepNhanBenhNhan";
            buttonTiepNhanBenhNhan.Padding = new Padding(16, 0, 0, 0);
            buttonTiepNhanBenhNhan.Size = new Size(200, 42);
            buttonTiepNhanBenhNhan.TabIndex = 3;
            buttonTiepNhanBenhNhan.Text = "Phiếu nhập viện";
            buttonTiepNhanBenhNhan.TextAlign = ContentAlignment.MiddleLeft;
            buttonTiepNhanBenhNhan.UseVisualStyleBackColor = false;
            buttonTiepNhanBenhNhan.Click += buttonTiepNhanBenhNhan_Click;
            // 
            // buttonQuanLyDotDieuTri
            // 
            buttonQuanLyDotDieuTri.BackColor = Color.Transparent;
            buttonQuanLyDotDieuTri.Cursor = Cursors.Hand;
            buttonQuanLyDotDieuTri.FlatAppearance.BorderSize = 0;
            buttonQuanLyDotDieuTri.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonQuanLyDotDieuTri.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonQuanLyDotDieuTri.FlatStyle = FlatStyle.Flat;
            buttonQuanLyDotDieuTri.Font = new Font("Segoe UI", 10F);
            buttonQuanLyDotDieuTri.ForeColor = Color.White;
            buttonQuanLyDotDieuTri.Location = new Point(0, 194);
            buttonQuanLyDotDieuTri.Name = "buttonQuanLyDotDieuTri";
            buttonQuanLyDotDieuTri.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyDotDieuTri.Size = new Size(200, 42);
            buttonQuanLyDotDieuTri.TabIndex = 4;
            buttonQuanLyDotDieuTri.Text = "Quản lý đợt điều trị";
            buttonQuanLyDotDieuTri.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyDotDieuTri.UseVisualStyleBackColor = false;
            buttonQuanLyDotDieuTri.Click += buttonQuanLyDotDieuTri_Click;
            // 
            // buttonTinhTrangGiuong
            // 
            buttonTinhTrangGiuong.BackColor = Color.Transparent;
            buttonTinhTrangGiuong.Cursor = Cursors.Hand;
            buttonTinhTrangGiuong.FlatAppearance.BorderSize = 0;
            buttonTinhTrangGiuong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonTinhTrangGiuong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonTinhTrangGiuong.FlatStyle = FlatStyle.Flat;
            buttonTinhTrangGiuong.Font = new Font("Segoe UI", 10F);
            buttonTinhTrangGiuong.ForeColor = Color.White;
            buttonTinhTrangGiuong.Location = new Point(0, 242);
            buttonTinhTrangGiuong.Name = "buttonTinhTrangGiuong";
            buttonTinhTrangGiuong.Padding = new Padding(16, 0, 0, 0);
            buttonTinhTrangGiuong.Size = new Size(200, 42);
            buttonTinhTrangGiuong.TabIndex = 5;
            buttonTinhTrangGiuong.Text = "Tình trạng giường";
            buttonTinhTrangGiuong.TextAlign = ContentAlignment.MiddleLeft;
            buttonTinhTrangGiuong.UseVisualStyleBackColor = false;
            buttonTinhTrangGiuong.Click += buttonTinhTrangGiuong_Click;
            // 
            // buttonLichSuPhanGiuong
            // 
            buttonLichSuPhanGiuong.BackColor = Color.Transparent;
            buttonLichSuPhanGiuong.Cursor = Cursors.Hand;
            buttonLichSuPhanGiuong.FlatAppearance.BorderSize = 0;
            buttonLichSuPhanGiuong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 62, 59);
            buttonLichSuPhanGiuong.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 106, 100);
            buttonLichSuPhanGiuong.FlatStyle = FlatStyle.Flat;
            buttonLichSuPhanGiuong.Font = new Font("Segoe UI", 10F);
            buttonLichSuPhanGiuong.ForeColor = Color.White;
            buttonLichSuPhanGiuong.Location = new Point(0, 290);
            buttonLichSuPhanGiuong.Name = "buttonLichSuPhanGiuong";
            buttonLichSuPhanGiuong.Padding = new Padding(16, 0, 0, 0);
            buttonLichSuPhanGiuong.Size = new Size(200, 42);
            buttonLichSuPhanGiuong.TabIndex = 6;
            buttonLichSuPhanGiuong.Text = "Lịch sử phân giường";
            buttonLichSuPhanGiuong.TextAlign = ContentAlignment.MiddleLeft;
            buttonLichSuPhanGiuong.UseVisualStyleBackColor = false;
            buttonLichSuPhanGiuong.Click += buttonLichSuPhanGiuong_Click;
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
            // GiaoDienNhanVienTiepNhanForm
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
            Name = "GiaoDienNhanVienTiepNhanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý bệnh nhân - Nhân viên tiếp nhận";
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
        private Button buttonQuanLyBenhNhan;
        private Button buttonTiepNhanBenhNhan;
        private Button buttonQuanLyDotDieuTri;
        private Button buttonTinhTrangGiuong;
        private Button buttonLichSuPhanGiuong;
        private Panel panelNoiDung;
    }
}
