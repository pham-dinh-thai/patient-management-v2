namespace QuanLyBenhNhan.src.Winforms.Modules.NhatKyHoatDong
{
    partial class QuanLyNhatKyHoatDongUserControl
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
            dataGridViewNhatKy = new DataGridView();
            MaNhatKy = new DataGridViewTextBoxColumn();
            ThoiDiemXayRa = new DataGridViewTextBoxColumn();
            HanhDong = new DataGridViewTextBoxColumn();
            TacNhan = new DataGridViewTextBoxColumn();
            DoiTuongBiTacDong = new DataGridViewTextBoxColumn();
            Metadata = new DataGridViewTextBoxColumn();
            DiaChiIp = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhatKy).BeginInit();
            SuspendLayout();
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 91);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(660, 1);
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
            labelTieuDe.Size = new Size(309, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Lịch sử nhật ký hoạt động";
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
            panelHeader.Size = new Size(660, 92);
            panelHeader.TabIndex = 3;
            // 
            // textTimKiem
            // 
            textTimKiem.BorderStyle = BorderStyle.FixedSingle;
            textTimKiem.Font = new Font("Segoe UI", 10F);
            textTimKiem.Location = new Point(16, 52);
            textTimKiem.Name = "textTimKiem";
            textTimKiem.PlaceholderText = "Nhập mã, hành động, tác nhân, đối tượng bị tác động";
            textTimKiem.Size = new Size(300, 30);
            textTimKiem.TabIndex = 1;
            // 
            // dataGridViewNhatKy
            // 
            dataGridViewNhatKy.AllowUserToAddRows = false;
            dataGridViewNhatKy.AllowUserToDeleteRows = false;
            dataGridViewNhatKy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNhatKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNhatKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNhatKy.Columns.AddRange(new DataGridViewColumn[] { MaNhatKy, ThoiDiemXayRa, HanhDong, TacNhan, DoiTuongBiTacDong, Metadata, DiaChiIp });
            dataGridViewNhatKy.Location = new Point(3, 91);
            dataGridViewNhatKy.MultiSelect = false;
            dataGridViewNhatKy.Name = "dataGridViewNhatKy";
            dataGridViewNhatKy.ReadOnly = true;
            dataGridViewNhatKy.RowHeadersWidth = 51;
            dataGridViewNhatKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNhatKy.Size = new Size(657, 373);
            dataGridViewNhatKy.TabIndex = 5;
            // 
            // MaNhatKy
            // 
            MaNhatKy.HeaderText = "Mã Nhật Ký";
            MaNhatKy.MinimumWidth = 6;
            MaNhatKy.Name = "MaNhatKy";
            MaNhatKy.ReadOnly = true;
            // 
            // ThoiDiemXayRa
            // 
            ThoiDiemXayRa.HeaderText = "Thời điểm xảy ra";
            ThoiDiemXayRa.MinimumWidth = 6;
            ThoiDiemXayRa.Name = "ThoiDiemXayRa";
            ThoiDiemXayRa.ReadOnly = true;
            // 
            // HanhDong
            // 
            HanhDong.HeaderText = "Hành động";
            HanhDong.MinimumWidth = 6;
            HanhDong.Name = "HanhDong";
            HanhDong.ReadOnly = true;
            // 
            // TacNhan
            // 
            TacNhan.HeaderText = "Tác nhân";
            TacNhan.MinimumWidth = 6;
            TacNhan.Name = "TacNhan";
            TacNhan.ReadOnly = true;
            // 
            // DoiTuongBiTacDong
            // 
            DoiTuongBiTacDong.HeaderText = "Đối tượng bị tác động";
            DoiTuongBiTacDong.MinimumWidth = 6;
            DoiTuongBiTacDong.Name = "DoiTuongBiTacDong";
            DoiTuongBiTacDong.ReadOnly = true;
            // 
            // Metadata
            // 
            Metadata.HeaderText = "Metadata";
            Metadata.MinimumWidth = 6;
            Metadata.Name = "Metadata";
            Metadata.ReadOnly = true;
            // 
            // DiaChiIp
            // 
            DiaChiIp.HeaderText = "Địa chỉ IP";
            DiaChiIp.MinimumWidth = 6;
            DiaChiIp.Name = "DiaChiIp";
            DiaChiIp.ReadOnly = true;
            // 
            // QuanLyNhatKyHoatDongUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewNhatKy);
            Name = "QuanLyNhatKyHoatDongUserControl";
            Size = new Size(660, 464);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhatKy).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderLine;
        private Button buttonTimKiem;
        private Label labelTieuDe;
        private Panel panelHeader;
        private TextBox textTimKiem;
        private DataGridView dataGridViewNhatKy;
        private DataGridViewTextBoxColumn MaNhatKy;
        private DataGridViewTextBoxColumn ThoiDiemXayRa;
        private DataGridViewTextBoxColumn HanhDong;
        private DataGridViewTextBoxColumn TacNhan;
        private DataGridViewTextBoxColumn DoiTuongBiTacDong;
        private DataGridViewTextBoxColumn Metadata;
        private DataGridViewTextBoxColumn DiaChiIp;
    }
}
