namespace QuanLyBenhNhan.Winforms.Modules.BaoCaoThongKe
{
    partial class BaoCaoUserControl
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
            labelLoaiBaoCao = new Label();
            comboBoxLoaiBaoCao = new ComboBox();
            labelTuNgay = new Label();
            dateTimePickerTu = new DateTimePicker();
            labelDenNgay = new Label();
            dateTimePickerDen = new DateTimePicker();
            labelKhoa = new Label();
            comboBoxKhoa = new ComboBox();
            buttonXemBaoCao = new Button();
            buttonXuatPdf = new Button();
            buttonXuatExcel = new Button();
            buttonTaiLai = new Button();
            panelFooter = new Panel();
            labelKetQua = new Label();
            panelNoiDung = new Panel();
            dataGridViewKetQua = new DataGridView();
            panelHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            panelNoiDung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKetQua).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Controls.Add(labelLoaiBaoCao);
            panelHeader.Controls.Add(comboBoxLoaiBaoCao);
            panelHeader.Controls.Add(labelTuNgay);
            panelHeader.Controls.Add(dateTimePickerTu);
            panelHeader.Controls.Add(labelDenNgay);
            panelHeader.Controls.Add(dateTimePickerDen);
            panelHeader.Controls.Add(labelKhoa);
            panelHeader.Controls.Add(comboBoxKhoa);
            panelHeader.Controls.Add(buttonXemBaoCao);
            panelHeader.Controls.Add(buttonXuatPdf);
            panelHeader.Controls.Add(buttonXuatExcel);
            panelHeader.Controls.Add(buttonTaiLai);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1157, 164);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(221, 229, 227);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 163);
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
            labelTieuDe.Size = new Size(210, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "Báo cáo thống kê";
            // 
            // labelLoaiBaoCao
            // 
            labelLoaiBaoCao.AutoSize = true;
            labelLoaiBaoCao.Location = new Point(16, 58);
            labelLoaiBaoCao.Name = "labelLoaiBaoCao";
            labelLoaiBaoCao.Size = new Size(84, 20);
            labelLoaiBaoCao.TabIndex = 1;
            labelLoaiBaoCao.Text = "Loại báo cáo";
            // 
            // comboBoxLoaiBaoCao
            // 
            comboBoxLoaiBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLoaiBaoCao.FormattingEnabled = true;
            comboBoxLoaiBaoCao.Location = new Point(106, 54);
            comboBoxLoaiBaoCao.Name = "comboBoxLoaiBaoCao";
            comboBoxLoaiBaoCao.Size = new Size(280, 28);
            comboBoxLoaiBaoCao.TabIndex = 2;
            comboBoxLoaiBaoCao.SelectedIndexChanged += comboBoxLoaiBaoCao_SelectedIndexChanged;
            // 
            // labelTuNgay
            // 
            labelTuNgay.AutoSize = true;
            labelTuNgay.Location = new Point(406, 58);
            labelTuNgay.Name = "labelTuNgay";
            labelTuNgay.Size = new Size(62, 20);
            labelTuNgay.TabIndex = 3;
            labelTuNgay.Text = "Từ ngày";
            // 
            // dateTimePickerTu
            // 
            dateTimePickerTu.Format = DateTimePickerFormat.Short;
            dateTimePickerTu.Location = new Point(470, 54);
            dateTimePickerTu.Name = "dateTimePickerTu";
            dateTimePickerTu.Size = new Size(120, 27);
            dateTimePickerTu.TabIndex = 4;
            dateTimePickerTu.ValueChanged += dateTimePickerTu_ValueChanged;
            // 
            // labelDenNgay
            // 
            labelDenNgay.AutoSize = true;
            labelDenNgay.Location = new Point(606, 58);
            labelDenNgay.Name = "labelDenNgay";
            labelDenNgay.Size = new Size(70, 20);
            labelDenNgay.TabIndex = 5;
            labelDenNgay.Text = "Đến ngày";
            // 
            // dateTimePickerDen
            // 
            dateTimePickerDen.Format = DateTimePickerFormat.Short;
            dateTimePickerDen.Location = new Point(678, 54);
            dateTimePickerDen.Name = "dateTimePickerDen";
            dateTimePickerDen.Size = new Size(120, 27);
            dateTimePickerDen.TabIndex = 6;
            dateTimePickerDen.ValueChanged += dateTimePickerDen_ValueChanged;
            // 
            // labelKhoa
            // 
            labelKhoa.AutoSize = true;
            labelKhoa.Location = new Point(814, 58);
            labelKhoa.Name = "labelKhoa";
            labelKhoa.Size = new Size(42, 20);
            labelKhoa.TabIndex = 7;
            labelKhoa.Text = "Khoa";
            // 
            // comboBoxKhoa
            // 
            comboBoxKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKhoa.FormattingEnabled = true;
            comboBoxKhoa.Location = new Point(862, 54);
            comboBoxKhoa.Name = "comboBoxKhoa";
            comboBoxKhoa.Size = new Size(220, 28);
            comboBoxKhoa.TabIndex = 8;
            comboBoxKhoa.SelectedIndexChanged += comboBoxKhoa_SelectedIndexChanged;
            // 
            // buttonXemBaoCao
            // 
            buttonXemBaoCao.BackColor = Color.FromArgb(19, 78, 74);
            buttonXemBaoCao.Cursor = Cursors.Hand;
            buttonXemBaoCao.FlatAppearance.BorderSize = 0;
            buttonXemBaoCao.FlatStyle = FlatStyle.Flat;
            buttonXemBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonXemBaoCao.ForeColor = Color.White;
            buttonXemBaoCao.Location = new Point(16, 98);
            buttonXemBaoCao.Name = "buttonXemBaoCao";
            buttonXemBaoCao.Size = new Size(110, 34);
            buttonXemBaoCao.TabIndex = 10;
            buttonXemBaoCao.Text = "Xem / In";
            buttonXemBaoCao.UseVisualStyleBackColor = false;
            buttonXemBaoCao.Click += buttonXemBaoCao_Click;
            // 
            // buttonXuatPdf
            // 
            buttonXuatPdf.Location = new Point(132, 98);
            buttonXuatPdf.Name = "buttonXuatPdf";
            buttonXuatPdf.Size = new Size(100, 34);
            buttonXuatPdf.TabIndex = 11;
            buttonXuatPdf.Text = "Xuất PDF";
            buttonXuatPdf.UseVisualStyleBackColor = true;
            buttonXuatPdf.Click += buttonXuatPdf_Click;
            // 
            // buttonXuatExcel
            // 
            buttonXuatExcel.Location = new Point(238, 98);
            buttonXuatExcel.Name = "buttonXuatExcel";
            buttonXuatExcel.Size = new Size(110, 34);
            buttonXuatExcel.TabIndex = 12;
            buttonXuatExcel.Text = "Xuất Excel";
            buttonXuatExcel.UseVisualStyleBackColor = true;
            buttonXuatExcel.Click += buttonXuatExcel_Click;
            // 
            // buttonTaiLai
            // 
            buttonTaiLai.Location = new Point(354, 98);
            buttonTaiLai.Name = "buttonTaiLai";
            buttonTaiLai.Size = new Size(100, 34);
            buttonTaiLai.TabIndex = 13;
            buttonTaiLai.Text = "Làm mới";
            buttonTaiLai.UseVisualStyleBackColor = true;
            buttonTaiLai.Click += buttonTaiLai_Click;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(242, 245, 244);
            panelFooter.Controls.Add(labelKetQua);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 628);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1157, 32);
            panelFooter.TabIndex = 2;
            // 
            // labelKetQua
            // 
            labelKetQua.Dock = DockStyle.Fill;
            labelKetQua.ForeColor = Color.FromArgb(60, 72, 70);
            labelKetQua.Location = new Point(0, 0);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Padding = new Padding(16, 0, 0, 0);
            labelKetQua.Size = new Size(1157, 32);
            labelKetQua.TabIndex = 0;
            labelKetQua.Text = "Sẵn sàng";
            labelKetQua.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelNoiDung
            // 
            panelNoiDung.Controls.Add(dataGridViewKetQua);
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(0, 164);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Padding = new Padding(12);
            panelNoiDung.Size = new Size(1157, 464);
            panelNoiDung.TabIndex = 1;
            // 
            // dataGridViewKetQua
            // 
            dataGridViewKetQua.AllowUserToAddRows = false;
            dataGridViewKetQua.AllowUserToDeleteRows = false;
            dataGridViewKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewKetQua.BackgroundColor = Color.White;
            dataGridViewKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKetQua.Dock = DockStyle.Fill;
            dataGridViewKetQua.Location = new Point(12, 12);
            dataGridViewKetQua.MultiSelect = false;
            dataGridViewKetQua.Name = "dataGridViewKetQua";
            dataGridViewKetQua.ReadOnly = true;
            dataGridViewKetQua.RowHeadersWidth = 51;
            dataGridViewKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewKetQua.Size = new Size(1133, 440);
            dataGridViewKetQua.TabIndex = 0;
            // 
            // BaoCaoUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelNoiDung);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            Name = "BaoCaoUserControl";
            Size = new Size(1157, 660);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelNoiDung.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewKetQua).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelHeaderLine;
        private Label labelTieuDe;
        private Label labelLoaiBaoCao;
        private ComboBox comboBoxLoaiBaoCao;
        private Label labelTuNgay;
        private DateTimePicker dateTimePickerTu;
        private Label labelDenNgay;
        private DateTimePicker dateTimePickerDen;
        private Label labelKhoa;
        private ComboBox comboBoxKhoa;
        private Button buttonXemBaoCao;
        private Button buttonXuatPdf;
        private Button buttonXuatExcel;
        private Button buttonTaiLai;
        private Panel panelFooter;
        private Label labelKetQua;
        private Panel panelNoiDung;
        private DataGridView dataGridViewKetQua;
    }
}
