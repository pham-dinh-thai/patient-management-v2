namespace QuanLyBenhNhan.Winforms.Modules.LoaiDoiTuongThanhToan
{
    partial class QuanLyLoaiDoiTuongThanhToanUserControl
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
            buttonXoa = new Button();
            buttonSua = new Button();
            buttonThem = new Button();
            panelButtons = new Panel();
            dataGridViewLoai = new DataGridView();
            MaLoai = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TyLeHuong = new DataGridViewTextBoxColumn();
            LaBHYT = new DataGridViewCheckBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            NgaySua = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoai).BeginInit();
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
            labelTieuDe.Size = new Size(365, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Quản lý loại đối tượng thanh toán";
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
            textTimKiem.PlaceholderText = "Nhập mã, tên loại đối tượng";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // buttonXoa
            // 
            buttonXoa.Location = new Point(7, 82);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(94, 29);
            buttonXoa.TabIndex = 3;
            buttonXoa.Text = "Xoá";
            buttonXoa.UseVisualStyleBackColor = true;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // buttonSua
            // 
            buttonSua.Location = new Point(7, 47);
            buttonSua.Name = "buttonSua";
            buttonSua.Size = new Size(94, 29);
            buttonSua.TabIndex = 2;
            buttonSua.Text = "Sửa";
            buttonSua.UseVisualStyleBackColor = true;
            buttonSua.Click += buttonSua_Click;
            // 
            // buttonThem
            // 
            buttonThem.Location = new Point(7, 12);
            buttonThem.Name = "buttonThem";
            buttonThem.Size = new Size(94, 29);
            buttonThem.TabIndex = 1;
            buttonThem.Text = "Thêm";
            buttonThem.UseVisualStyleBackColor = true;
            buttonThem.Click += buttonThem_Click;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(buttonXoa);
            panelButtons.Controls.Add(buttonSua);
            panelButtons.Controls.Add(buttonThem);
            panelButtons.Location = new Point(1048, 91);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(109, 569);
            panelButtons.TabIndex = 4;
            // 
            // dataGridViewLoai
            // 
            dataGridViewLoai.AllowUserToAddRows = false;
            dataGridViewLoai.AllowUserToDeleteRows = false;
            dataGridViewLoai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLoai.Columns.AddRange(new DataGridViewColumn[] { MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa, NgayTao, NgaySua });
            dataGridViewLoai.Location = new Point(0, 91);
            dataGridViewLoai.MultiSelect = false;
            dataGridViewLoai.Name = "dataGridViewLoai";
            dataGridViewLoai.ReadOnly = true;
            dataGridViewLoai.RowHeadersWidth = 51;
            dataGridViewLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLoai.Size = new Size(1049, 569);
            dataGridViewLoai.TabIndex = 5;
            // 
            // MaLoai
            // 
            MaLoai.HeaderText = "Mã loại";
            MaLoai.MinimumWidth = 6;
            MaLoai.Name = "MaLoai";
            MaLoai.ReadOnly = true;
            // 
            // TenLoai
            // 
            TenLoai.HeaderText = "Tên loại";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            TenLoai.ReadOnly = true;
            // 
            // TyLeHuong
            // 
            TyLeHuong.HeaderText = "Tỷ lệ hưởng";
            TyLeHuong.MinimumWidth = 6;
            TyLeHuong.Name = "TyLeHuong";
            TyLeHuong.ReadOnly = true;
            // 
            // LaBHYT
            // 
            LaBHYT.HeaderText = "BHYT";
            LaBHYT.MinimumWidth = 6;
            LaBHYT.Name = "LaBHYT";
            LaBHYT.ReadOnly = true;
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
            // QuanLyLoaiDoiTuongThanhToanUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelButtons);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewLoai);
            Name = "QuanLyLoaiDoiTuongThanhToanUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private Button buttonXoa;
        private Button buttonSua;
        private Button buttonThem;
        private Panel panelButtons;
        private DataGridView dataGridViewLoai;
        private DataGridViewTextBoxColumn MaLoai;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TyLeHuong;
        private DataGridViewCheckBoxColumn LaBHYT;
        private DataGridViewTextBoxColumn MoTa;
        private DataGridViewTextBoxColumn NgayTao;
        private DataGridViewTextBoxColumn NgaySua;
    }
}
