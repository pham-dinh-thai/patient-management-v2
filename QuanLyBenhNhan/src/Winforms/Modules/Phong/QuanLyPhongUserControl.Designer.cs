namespace QuanLyBenhNhan.Winforms.Modules.Phong
{
    partial class QuanLyPhongUserControl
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
            buttonXoaPhong = new Button();
            buttonSuaPhong = new Button();
            buttonThemPhong = new Button();
            panelButtons = new Panel();
            dataGridViewPhong = new DataGridView();
            MaPhong = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenKhoa = new DataGridViewTextBoxColumn();
            LoaiPhong = new DataGridViewTextBoxColumn();
            SucChua = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhong).BeginInit();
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
            labelTieuDe.Text = "Quản lý phòng";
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
            textTimKiem.PlaceholderText = "Nhập mã, tên phòng, tên khoa";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // buttonXoaPhong
            // 
            buttonXoaPhong.Location = new Point(7, 82);
            buttonXoaPhong.Name = "buttonXoaPhong";
            buttonXoaPhong.Size = new Size(94, 29);
            buttonXoaPhong.TabIndex = 3;
            buttonXoaPhong.Text = "Xoá";
            buttonXoaPhong.UseVisualStyleBackColor = true;
            buttonXoaPhong.Click += buttonXoaPhong_Click;
            // 
            // buttonSuaPhong
            // 
            buttonSuaPhong.Location = new Point(7, 47);
            buttonSuaPhong.Name = "buttonSuaPhong";
            buttonSuaPhong.Size = new Size(94, 29);
            buttonSuaPhong.TabIndex = 2;
            buttonSuaPhong.Text = "Sửa";
            buttonSuaPhong.UseVisualStyleBackColor = true;
            buttonSuaPhong.Click += buttonSuaPhong_Click;
            // 
            // buttonThemPhong
            // 
            buttonThemPhong.Location = new Point(7, 12);
            buttonThemPhong.Name = "buttonThemPhong";
            buttonThemPhong.Size = new Size(94, 29);
            buttonThemPhong.TabIndex = 1;
            buttonThemPhong.Text = "Thêm";
            buttonThemPhong.UseVisualStyleBackColor = true;
            buttonThemPhong.Click += buttonThemPhong_Click;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaPhong);
            panelButtons.Controls.Add(buttonSuaPhong);
            panelButtons.Controls.Add(buttonThemPhong);
            panelButtons.Location = new Point(1048, 91);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(109, 569);
            panelButtons.TabIndex = 4;
            // 
            // dataGridViewPhong
            // 
            dataGridViewPhong.AllowUserToAddRows = false;
            dataGridViewPhong.AllowUserToDeleteRows = false;
            dataGridViewPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPhong.Columns.AddRange(new DataGridViewColumn[] { MaPhong, TenPhong, TenKhoa, LoaiPhong, SucChua, NgayTao, NgaySua });
            dataGridViewPhong.Location = new Point(0, 91);
            dataGridViewPhong.MultiSelect = false;
            dataGridViewPhong.Name = "dataGridViewPhong";
            dataGridViewPhong.ReadOnly = true;
            dataGridViewPhong.RowHeadersWidth = 51;
            dataGridViewPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhong.Size = new Size(1049, 569);
            dataGridViewPhong.TabIndex = 5;
            // 
            // MaPhong
            // 
            MaPhong.HeaderText = "Mã phòng";
            MaPhong.MinimumWidth = 6;
            MaPhong.Name = "MaPhong";
            MaPhong.ReadOnly = true;
            // 
            // TenPhong
            // 
            TenPhong.HeaderText = "Tên phòng";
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
            // LoaiPhong
            // 
            LoaiPhong.HeaderText = "Loại phòng";
            LoaiPhong.MinimumWidth = 6;
            LoaiPhong.Name = "LoaiPhong";
            LoaiPhong.ReadOnly = true;
            // 
            // SucChua
            // 
            SucChua.HeaderText = "Sức chứa";
            SucChua.MinimumWidth = 6;
            SucChua.Name = "SucChua";
            SucChua.ReadOnly = true;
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
            // QuanLyPhongUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewPhong);
            Name = "QuanLyPhongUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private Button buttonXoaPhong;
        private Button buttonSuaPhong;
        private Button buttonThemPhong;
        private Panel panelButtons;
        private DataGridView dataGridViewPhong;
        private DataGridViewTextBoxColumn MaPhong;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn LoaiPhong;
        private DataGridViewTextBoxColumn SucChua;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
    }
}
