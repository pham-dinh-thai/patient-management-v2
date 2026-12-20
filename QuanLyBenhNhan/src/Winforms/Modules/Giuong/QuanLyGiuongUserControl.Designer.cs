namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    partial class QuanLyGiuongUserControl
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
            panelHeaderLine = new Panel();
            buttonTimKiem = new Button();
            labelTieuDe = new Label();
            panelHeader = new Panel();
            textTimKiem = new TextBox();
            buttonXoaGiuong = new Button();
            buttonSuaGiuong = new Button();
            buttonThemGiuong = new Button();
            panelButtons = new Panel();
            dataGridViewGiuong = new DataGridView();
            MaGiuong = new DataGridViewTextBoxColumn();
            TenGiuong = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenKhoa = new DataGridViewTextBoxColumn();
            LoaiGiuong = new DataGridViewTextBoxColumn();
            GiaGiuong = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGiuong).BeginInit();
            SuspendLayout();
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
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(16, 12);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(140, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý giường";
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
            panelHeader.TabIndex = 3;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã, tên giường, tên phòng";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // buttonXoaGiuong
            // 
            buttonXoaGiuong.Location = new Point(7, 82);
            buttonXoaGiuong.Name = "buttonXoaGiuong";
            buttonXoaGiuong.Size = new Size(94, 29);
            buttonXoaGiuong.TabIndex = 3;
            buttonXoaGiuong.Text = "Xoá";
            buttonXoaGiuong.UseVisualStyleBackColor = true;
            buttonXoaGiuong.Click += buttonXoaGiuong_Click;
            // 
            // buttonSuaGiuong
            // 
            buttonSuaGiuong.Location = new Point(7, 47);
            buttonSuaGiuong.Name = "buttonSuaGiuong";
            buttonSuaGiuong.Size = new Size(94, 29);
            buttonSuaGiuong.TabIndex = 2;
            buttonSuaGiuong.Text = "Sửa";
            buttonSuaGiuong.UseVisualStyleBackColor = true;
            buttonSuaGiuong.Click += buttonSuaGiuong_Click;
            // 
            // buttonThemGiuong
            // 
            buttonThemGiuong.Location = new Point(7, 12);
            buttonThemGiuong.Name = "buttonThemGiuong";
            buttonThemGiuong.Size = new Size(94, 29);
            buttonThemGiuong.TabIndex = 1;
            buttonThemGiuong.Text = "Thêm";
            buttonThemGiuong.UseVisualStyleBackColor = true;
            buttonThemGiuong.Click += buttonThemGiuong_Click;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaGiuong);
            panelButtons.Controls.Add(buttonSuaGiuong);
            panelButtons.Controls.Add(buttonThemGiuong);
            panelButtons.Location = new Point(1048, 91);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(109, 569);
            panelButtons.TabIndex = 4;
            // 
            // dataGridViewGiuong
            // 
            dataGridViewGiuong.AllowUserToAddRows = false;
            dataGridViewGiuong.AllowUserToDeleteRows = false;
            dataGridViewGiuong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGiuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewGiuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGiuong.Columns.AddRange(new DataGridViewColumn[] { MaGiuong, TenGiuong, TenPhong, TenKhoa, LoaiGiuong, GiaGiuong, TrangThai, NgayTao, NgaySua });
            dataGridViewGiuong.Location = new Point(0, 91);
            dataGridViewGiuong.MultiSelect = false;
            dataGridViewGiuong.Name = "dataGridViewGiuong";
            dataGridViewGiuong.ReadOnly = true;
            dataGridViewGiuong.RowHeadersWidth = 51;
            dataGridViewGiuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGiuong.Size = new Size(1049, 569);
            dataGridViewGiuong.TabIndex = 5;
            // 
            // MaGiuong
            // 
            MaGiuong.HeaderText = "Mã giường";
            MaGiuong.MinimumWidth = 6;
            MaGiuong.Name = "MaGiuong";
            MaGiuong.ReadOnly = true;
            // 
            // TenGiuong
            // 
            TenGiuong.HeaderText = "Tên giường";
            TenGiuong.MinimumWidth = 6;
            TenGiuong.Name = "TenGiuong";
            TenGiuong.ReadOnly = true;
            // 
            // TenPhong
            // 
            TenPhong.HeaderText = "Phòng";
            TenPhong.MinimumWidth = 6;
            TenPhong.Name = "TenPhong";
            TenPhong.ReadOnly = true;
            // 
            // TenKhoa
            // 
            TenKhoa.HeaderText = "Khoa";
            TenKhoa.MinimumWidth = 6;
            TenKhoa.Name = "TenKhoa";
            TenKhoa.ReadOnly = true;
            // 
            // LoaiGiuong
            // 
            LoaiGiuong.HeaderText = "Loại giường";
            LoaiGiuong.MinimumWidth = 6;
            LoaiGiuong.Name = "LoaiGiuong";
            LoaiGiuong.ReadOnly = true;
            // 
            // GiaGiuong
            // 
            GiaGiuong.HeaderText = "Giá giường";
            GiaGiuong.MinimumWidth = 6;
            GiaGiuong.Name = "GiaGiuong";
            GiaGiuong.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // NgayTao
            // 
            NgayTao.HeaderText = "Ngày tạo";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            NgayTao.ReadOnly = true;
            // 
            // NgaySua
            // 
            NgaySua.HeaderText = "Ngày sửa";
            NgaySua.MinimumWidth = 6;
            NgaySua.Name = "NgaySua";
            NgaySua.ReadOnly = true;
            // 
            // QuanLyGiuongUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewGiuong);
            Name = "QuanLyGiuongUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGiuong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private Button buttonXoaGiuong;
        private Button buttonSuaGiuong;
        private Button buttonThemGiuong;
        private Panel panelButtons;
        private DataGridView dataGridViewGiuong;
        private DataGridViewTextBoxColumn MaGiuong;
        private DataGridViewTextBoxColumn TenGiuong;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn LoaiGiuong;
        private DataGridViewTextBoxColumn GiaGiuong;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
    }
}
