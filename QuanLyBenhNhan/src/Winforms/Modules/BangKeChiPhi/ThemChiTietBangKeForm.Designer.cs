namespace QuanLyBenhNhan.Winforms.Modules.BangKeChiPhi
{
    partial class ThemChiTietBangKeForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelDichVu = new Label();
            comboBoxDichVu = new ComboBox();
            labelTenKhoanMuc = new Label();
            textBoxTenKhoanMuc = new TextBox();
            labelDonViTinh = new Label();
            textBoxDonViTinh = new TextBox();
            labelSoLuong = new Label();
            numericUpDownSoLuong = new NumericUpDown();
            labelDonGia = new Label();
            numericUpDownDonGia = new NumericUpDown();
            checkBoxTrongPhamViBHYT = new CheckBox();
            checkBoxGiaTranBHYT = new CheckBox();
            numericUpDownGiaTranBHYT = new NumericUpDown();
            labelGiaTranBHYT = new Label();
            labelThongBao = new Label();
            buttonLuu = new Button();
            buttonHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGiaTranBHYT).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(240, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Thêm chi tiết bảng kê";
            // 
            // labelDichVu
            // 
            labelDichVu.AutoSize = true;
            labelDichVu.Location = new Point(19, 60);
            labelDichVu.Name = "labelDichVu";
            labelDichVu.Size = new Size(62, 20);
            labelDichVu.TabIndex = 1;
            labelDichVu.Text = "Dịch vụ";
            // 
            // comboBoxDichVu
            // 
            comboBoxDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDichVu.FormattingEnabled = true;
            comboBoxDichVu.Location = new Point(181, 56);
            comboBoxDichVu.Name = "comboBoxDichVu";
            comboBoxDichVu.Size = new Size(440, 28);
            comboBoxDichVu.TabIndex = 2;
            comboBoxDichVu.SelectedIndexChanged += comboBoxDichVu_SelectedIndexChanged;
            // 
            // labelTenKhoanMuc
            // 
            labelTenKhoanMuc.AutoSize = true;
            labelTenKhoanMuc.Location = new Point(19, 100);
            labelTenKhoanMuc.Name = "labelTenKhoanMuc";
            labelTenKhoanMuc.Size = new Size(118, 20);
            labelTenKhoanMuc.TabIndex = 3;
            labelTenKhoanMuc.Text = "Tên khoản mục";
            // 
            // textBoxTenKhoanMuc
            // 
            textBoxTenKhoanMuc.Location = new Point(181, 96);
            textBoxTenKhoanMuc.Name = "textBoxTenKhoanMuc";
            textBoxTenKhoanMuc.Size = new Size(440, 27);
            textBoxTenKhoanMuc.TabIndex = 4;
            // 
            // labelDonViTinh
            // 
            labelDonViTinh.AutoSize = true;
            labelDonViTinh.Location = new Point(19, 140);
            labelDonViTinh.Name = "labelDonViTinh";
            labelDonViTinh.Size = new Size(79, 20);
            labelDonViTinh.TabIndex = 5;
            labelDonViTinh.Text = "Đơn vị tính";
            // 
            // textBoxDonViTinh
            // 
            textBoxDonViTinh.Location = new Point(181, 136);
            textBoxDonViTinh.Name = "textBoxDonViTinh";
            textBoxDonViTinh.Size = new Size(440, 27);
            textBoxDonViTinh.TabIndex = 6;
            // 
            // labelSoLuong
            // 
            labelSoLuong.AutoSize = true;
            labelSoLuong.Location = new Point(19, 180);
            labelSoLuong.Name = "labelSoLuong";
            labelSoLuong.Size = new Size(69, 20);
            labelSoLuong.TabIndex = 7;
            labelSoLuong.Text = "Số lượng";
            // 
            // numericUpDownSoLuong
            // 
            numericUpDownSoLuong.Location = new Point(181, 178);
            numericUpDownSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownSoLuong.Name = "numericUpDownSoLuong";
            numericUpDownSoLuong.Size = new Size(160, 27);
            numericUpDownSoLuong.TabIndex = 8;
            numericUpDownSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // labelDonGia
            // 
            labelDonGia.AutoSize = true;
            labelDonGia.Location = new Point(19, 220);
            labelDonGia.Name = "labelDonGia";
            labelDonGia.Size = new Size(73, 20);
            labelDonGia.TabIndex = 9;
            labelDonGia.Text = "Đơn giá (đ)";
            // 
            // numericUpDownDonGia
            // 
            numericUpDownDonGia.DecimalPlaces = 0;
            numericUpDownDonGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownDonGia.Location = new Point(181, 218);
            numericUpDownDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownDonGia.Name = "numericUpDownDonGia";
            numericUpDownDonGia.Size = new Size(240, 27);
            numericUpDownDonGia.TabIndex = 10;
            numericUpDownDonGia.ThousandsSeparator = true;
            // 
            // checkBoxTrongPhamViBHYT
            // 
            checkBoxTrongPhamViBHYT.AutoSize = true;
            checkBoxTrongPhamViBHYT.Location = new Point(181, 258);
            checkBoxTrongPhamViBHYT.Name = "checkBoxTrongPhamViBHYT";
            checkBoxTrongPhamViBHYT.Size = new Size(184, 24);
            checkBoxTrongPhamViBHYT.TabIndex = 11;
            checkBoxTrongPhamViBHYT.Text = "Thuộc phạm vi BHYT";
            checkBoxTrongPhamViBHYT.UseVisualStyleBackColor = true;
            // 
            // checkBoxGiaTranBHYT
            // 
            checkBoxGiaTranBHYT.AutoSize = true;
            checkBoxGiaTranBHYT.Location = new Point(19, 300);
            checkBoxGiaTranBHYT.Name = "checkBoxGiaTranBHYT";
            checkBoxGiaTranBHYT.Size = new Size(142, 24);
            checkBoxGiaTranBHYT.TabIndex = 12;
            checkBoxGiaTranBHYT.Text = "Có giá trần BHYT";
            checkBoxGiaTranBHYT.UseVisualStyleBackColor = true;
            checkBoxGiaTranBHYT.CheckedChanged += checkBoxGiaTranBHYT_CheckedChanged;
            // 
            // labelGiaTranBHYT
            // 
            labelGiaTranBHYT.AutoSize = true;
            labelGiaTranBHYT.Location = new Point(181, 300);
            labelGiaTranBHYT.Name = "labelGiaTranBHYT";
            labelGiaTranBHYT.Size = new Size(121, 20);
            labelGiaTranBHYT.TabIndex = 13;
            labelGiaTranBHYT.Text = "Giá trần BHYT (đ)";
            // 
            // numericUpDownGiaTranBHYT
            // 
            numericUpDownGiaTranBHYT.DecimalPlaces = 0;
            numericUpDownGiaTranBHYT.Enabled = false;
            numericUpDownGiaTranBHYT.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownGiaTranBHYT.Location = new Point(323, 298);
            numericUpDownGiaTranBHYT.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownGiaTranBHYT.Name = "numericUpDownGiaTranBHYT";
            numericUpDownGiaTranBHYT.Size = new Size(220, 27);
            numericUpDownGiaTranBHYT.TabIndex = 14;
            numericUpDownGiaTranBHYT.ThousandsSeparator = true;
            // 
            // labelThongBao
            // 
            labelThongBao.AutoSize = false;
            labelThongBao.Font = new Font("Segoe UI", 9F);
            labelThongBao.ForeColor = Color.FromArgb(192, 57, 43);
            labelThongBao.Location = new Point(19, 360);
            labelThongBao.Name = "labelThongBao";
            labelThongBao.Size = new Size(380, 28);
            labelThongBao.TabIndex = 15;
            labelThongBao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(527, 356);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 32);
            buttonLuu.TabIndex = 16;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(417, 356);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 32);
            buttonHuy.TabIndex = 15;
            buttonHuy.Text = "Hủy";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ThemChiTietBangKeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 410);
            Controls.Add(labelTitle);
            Controls.Add(labelDichVu);
            Controls.Add(comboBoxDichVu);
            Controls.Add(labelTenKhoanMuc);
            Controls.Add(textBoxTenKhoanMuc);
            Controls.Add(labelDonViTinh);
            Controls.Add(textBoxDonViTinh);
            Controls.Add(labelSoLuong);
            Controls.Add(numericUpDownSoLuong);
            Controls.Add(labelDonGia);
            Controls.Add(numericUpDownDonGia);
            Controls.Add(checkBoxTrongPhamViBHYT);
            Controls.Add(checkBoxGiaTranBHYT);
            Controls.Add(labelGiaTranBHYT);
            Controls.Add(numericUpDownGiaTranBHYT);
            Controls.Add(labelThongBao);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ThemChiTietBangKeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết bảng kê chi phí";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGiaTranBHYT).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDichVu;
        private ComboBox comboBoxDichVu;
        private Label labelTenKhoanMuc;
        private TextBox textBoxTenKhoanMuc;
        private Label labelDonViTinh;
        private TextBox textBoxDonViTinh;
        private Label labelSoLuong;
        private NumericUpDown numericUpDownSoLuong;
        private Label labelDonGia;
        private NumericUpDown numericUpDownDonGia;
        private CheckBox checkBoxTrongPhamViBHYT;
        private CheckBox checkBoxGiaTranBHYT;
        private Label labelGiaTranBHYT;
        private Label labelThongBao;
        private NumericUpDown numericUpDownGiaTranBHYT;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
