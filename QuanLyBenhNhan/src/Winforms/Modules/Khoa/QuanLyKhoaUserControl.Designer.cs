namespace QuanLyBenhNhan.Winforms.Modules.Khoa
{
    partial class QuanLyKhoaUserControl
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
            buttonXoaNguoiDung = new Button();
            buttonSuaNguoiDung = new Button();
            buttonThemNguoiDung = new Button();
            panelButtons = new Panel();
            dataGridViewKhoa = new DataGridView();
            MaKhoa = new DataGridViewTextBoxColumn();
            TenKhoa = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoa).BeginInit();
            SuspendLayout();
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 91);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1384, 1);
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
            labelTieuDe.Size = new Size(164, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý khoa";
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
            panelHeader.Size = new Size(1384, 92);
            panelHeader.TabIndex = 3;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã, tên khoa";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // buttonXoaNguoiDung
            // 
            buttonXoaNguoiDung.Location = new Point(7, 82);
            buttonXoaNguoiDung.Name = "buttonXoaNguoiDung";
            buttonXoaNguoiDung.Size = new Size(94, 29);
            buttonXoaNguoiDung.TabIndex = 3;
            buttonXoaNguoiDung.Text = "Xoá";
            buttonXoaNguoiDung.UseVisualStyleBackColor = true;
            buttonXoaNguoiDung.Click += buttonXoaNguoiDung_Click;
            // 
            // buttonSuaNguoiDung
            // 
            buttonSuaNguoiDung.Location = new Point(7, 47);
            buttonSuaNguoiDung.Name = "buttonSuaNguoiDung";
            buttonSuaNguoiDung.Size = new Size(94, 29);
            buttonSuaNguoiDung.TabIndex = 2;
            buttonSuaNguoiDung.Text = "Sửa";
            buttonSuaNguoiDung.UseVisualStyleBackColor = true;
            buttonSuaNguoiDung.Click += buttonSuaNguoiDung_Click;
            // 
            // buttonThemNguoiDung
            // 
            buttonThemNguoiDung.Location = new Point(7, 12);
            buttonThemNguoiDung.Name = "buttonThemNguoiDung";
            buttonThemNguoiDung.Size = new Size(94, 29);
            buttonThemNguoiDung.TabIndex = 1;
            buttonThemNguoiDung.Text = "Thêm";
            buttonThemNguoiDung.UseVisualStyleBackColor = true;
            buttonThemNguoiDung.Click += buttonThemNguoiDung_Click;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoaNguoiDung);
            panelButtons.Controls.Add(buttonSuaNguoiDung);
            panelButtons.Controls.Add(buttonThemNguoiDung);
            panelButtons.Location = new Point(1275, 91);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(109, 700);
            panelButtons.TabIndex = 4;
            // 
            // dataGridViewKhoa
            // 
            dataGridViewKhoa.AllowUserToAddRows = false;
            dataGridViewKhoa.AllowUserToDeleteRows = false;
            dataGridViewKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKhoa.Columns.AddRange(new DataGridViewColumn[] { MaKhoa, TenKhoa, MoTa, NgayTao, NgaySua });
            dataGridViewKhoa.Location = new Point(0, 91);
            dataGridViewKhoa.MultiSelect = false;
            dataGridViewKhoa.Name = "dataGridViewKhoa";
            dataGridViewKhoa.ReadOnly = true;
            dataGridViewKhoa.RowHeadersWidth = 51;
            dataGridViewKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewKhoa.Size = new Size(1276, 700);
            dataGridViewKhoa.TabIndex = 5;
            // 
            // MaKhoa
            // 
            MaKhoa.HeaderText = "Mã khoa";
            MaKhoa.MinimumWidth = 6;
            MaKhoa.Name = "MaKhoa";
            MaKhoa.ReadOnly = true;
            // 
            // TenKhoa
            // 
            TenKhoa.HeaderText = "Tên khoa";
            TenKhoa.MinimumWidth = 6;
            TenKhoa.Name = "TenKhoa";
            TenKhoa.ReadOnly = true;
            // 
            // MoTa
            // 
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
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
            // QuanLyKhoaUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewKhoa);
            Name = "QuanLyKhoaUserControl";
            Size = new Size(1384, 791);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private Button buttonXoaNguoiDung;
        private Button buttonSuaNguoiDung;
        private Button buttonThemNguoiDung;
        private Panel panelButtons;
        private DataGridView dataGridViewKhoa;
        private DataGridViewTextBoxColumn MaKhoa;
        private DataGridViewTextBoxColumn TenKhoa;
        private DataGridViewTextBoxColumn MoTa;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
    }
}
