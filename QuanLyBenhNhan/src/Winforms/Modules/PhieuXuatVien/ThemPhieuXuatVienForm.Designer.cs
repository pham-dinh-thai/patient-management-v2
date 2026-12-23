namespace QuanLyBenhNhan.Winforms.Modules.PhieuXuatVien
{
    partial class ThemPhieuXuatVienForm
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
            labelTitle = new Label();
            labelDotDieuTri = new Label();
            comboBoxDotDieuTri = new ComboBox();
            labelNgayXuatVien = new Label();
            dateTimePickerNgayXuatVien = new DateTimePicker();
            labelBacSi = new Label();
            labelTenBacSi = new Label();
            labelChanDoan = new Label();
            textBoxChanDoanRaVien = new TextBox();
            labelTinhTrang = new Label();
            textBoxTinhTrangRaVien = new TextBox();
            labelHinhThuc = new Label();
            comboBoxHinhThucRaVien = new ComboBox();
            labelLoiDan = new Label();
            textBoxLoiDan = new TextBox();
            buttonLuu = new Button();
            buttonHuy = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(191, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Lập phiếu xuất viện";
            // 
            // labelDotDieuTri
            // 
            labelDotDieuTri.AutoSize = true;
            labelDotDieuTri.Location = new Point(19, 62);
            labelDotDieuTri.Name = "labelDotDieuTri";
            labelDotDieuTri.Size = new Size(92, 20);
            labelDotDieuTri.TabIndex = 1;
            labelDotDieuTri.Text = "Đợt điều trị";
            // 
            // comboBoxDotDieuTri
            // 
            comboBoxDotDieuTri.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDotDieuTri.FormattingEnabled = true;
            comboBoxDotDieuTri.Location = new Point(177, 54);
            comboBoxDotDieuTri.Name = "comboBoxDotDieuTri";
            comboBoxDotDieuTri.Size = new Size(440, 28);
            comboBoxDotDieuTri.TabIndex = 2;
            // 
            // labelNgayXuatVien
            // 
            labelNgayXuatVien.AutoSize = true;
            labelNgayXuatVien.Location = new Point(19, 102);
            labelNgayXuatVien.Name = "labelNgayXuatVien";
            labelNgayXuatVien.Size = new Size(105, 20);
            labelNgayXuatVien.TabIndex = 3;
            labelNgayXuatVien.Text = "Ngày xuất viện";
            // 
            // dateTimePickerNgayXuatVien
            // 
            dateTimePickerNgayXuatVien.Format = DateTimePickerFormat.Short;
            dateTimePickerNgayXuatVien.Location = new Point(177, 102);
            dateTimePickerNgayXuatVien.Name = "dateTimePickerNgayXuatVien";
            dateTimePickerNgayXuatVien.Size = new Size(440, 27);
            dateTimePickerNgayXuatVien.TabIndex = 4;
            // 
            // labelBacSi
            // 
            labelBacSi.AutoSize = true;
            labelBacSi.Location = new Point(19, 142);
            labelBacSi.Name = "labelBacSi";
            labelBacSi.Size = new Size(47, 20);
            labelBacSi.TabIndex = 5;
            labelBacSi.Text = "Bác sĩ";
            // 
            // labelTenBacSi
            // 
            labelTenBacSi.AutoSize = true;
            labelTenBacSi.Location = new Point(177, 142);
            labelTenBacSi.Name = "labelTenBacSi";
            labelTenBacSi.Size = new Size(80, 20);
            labelTenBacSi.TabIndex = 6;
            labelTenBacSi.Text = "Bác sĩ lập";
            // 
            // labelChanDoan
            // 
            labelChanDoan.AutoSize = true;
            labelChanDoan.Location = new Point(19, 182);
            labelChanDoan.Name = "labelChanDoan";
            labelChanDoan.Size = new Size(121, 20);
            labelChanDoan.TabIndex = 7;
            labelChanDoan.Text = "Chẩn đoán ra viện";
            // 
            // textBoxChanDoanRaVien
            // 
            textBoxChanDoanRaVien.Location = new Point(177, 184);
            textBoxChanDoanRaVien.Name = "textBoxChanDoanRaVien";
            textBoxChanDoanRaVien.Size = new Size(440, 27);
            textBoxChanDoanRaVien.TabIndex = 8;
            // 
            // labelTinhTrang
            // 
            labelTinhTrang.AutoSize = true;
            labelTinhTrang.Location = new Point(19, 222);
            labelTinhTrang.Name = "labelTinhTrang";
            labelTinhTrang.Size = new Size(121, 20);
            labelTinhTrang.TabIndex = 9;
            labelTinhTrang.Text = "Tình trạng ra viện";
            // 
            // textBoxTinhTrangRaVien
            // 
            textBoxTinhTrangRaVien.Location = new Point(177, 224);
            textBoxTinhTrangRaVien.Name = "textBoxTinhTrangRaVien";
            textBoxTinhTrangRaVien.Size = new Size(440, 27);
            textBoxTinhTrangRaVien.TabIndex = 10;
            // 
            // labelHinhThuc
            // 
            labelHinhThuc.AutoSize = true;
            labelHinhThuc.Location = new Point(19, 262);
            labelHinhThuc.Name = "labelHinhThuc";
            labelHinhThuc.Size = new Size(121, 20);
            labelHinhThuc.TabIndex = 11;
            labelHinhThuc.Text = "Hình thức ra viện";
            // 
            // comboBoxHinhThucRaVien
            // 
            comboBoxHinhThucRaVien.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHinhThucRaVien.FormattingEnabled = true;
            comboBoxHinhThucRaVien.Location = new Point(177, 264);
            comboBoxHinhThucRaVien.Name = "comboBoxHinhThucRaVien";
            comboBoxHinhThucRaVien.Size = new Size(440, 28);
            comboBoxHinhThucRaVien.TabIndex = 12;
            // 
            // labelLoiDan
            // 
            labelLoiDan.AutoSize = true;
            labelLoiDan.Location = new Point(19, 302);
            labelLoiDan.Name = "labelLoiDan";
            labelLoiDan.Size = new Size(50, 20);
            labelLoiDan.TabIndex = 13;
            labelLoiDan.Text = "Lời dặn";
            // 
            // textBoxLoiDan
            // 
            textBoxLoiDan.Location = new Point(177, 309);
            textBoxLoiDan.Multiline = true;
            textBoxLoiDan.Name = "textBoxLoiDan";
            textBoxLoiDan.ScrollBars = ScrollBars.Vertical;
            textBoxLoiDan.Size = new Size(440, 86);
            textBoxLoiDan.TabIndex = 14;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(523, 430);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 16;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(403, 430);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 15;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ThemPhieuXuatVienForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 480);
            Controls.Add(labelTitle);
            Controls.Add(labelDotDieuTri);
            Controls.Add(comboBoxDotDieuTri);
            Controls.Add(labelNgayXuatVien);
            Controls.Add(dateTimePickerNgayXuatVien);
            Controls.Add(labelBacSi);
            Controls.Add(labelTenBacSi);
            Controls.Add(labelChanDoan);
            Controls.Add(textBoxChanDoanRaVien);
            Controls.Add(labelTinhTrang);
            Controls.Add(textBoxTinhTrangRaVien);
            Controls.Add(labelHinhThuc);
            Controls.Add(comboBoxHinhThucRaVien);
            Controls.Add(labelLoiDan);
            Controls.Add(textBoxLoiDan);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Name = "ThemPhieuXuatVienForm";
            Text = "Lập phiếu xuất viện";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDotDieuTri;
        private ComboBox comboBoxDotDieuTri;
        private Label labelNgayXuatVien;
        private DateTimePicker dateTimePickerNgayXuatVien;
        private Label labelBacSi;
        private Label labelTenBacSi;
        private Label labelChanDoan;
        private TextBox textBoxChanDoanRaVien;
        private Label labelTinhTrang;
        private TextBox textBoxTinhTrangRaVien;
        private Label labelHinhThuc;
        private ComboBox comboBoxHinhThucRaVien;
        private Label labelLoiDan;
        private TextBox textBoxLoiDan;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
