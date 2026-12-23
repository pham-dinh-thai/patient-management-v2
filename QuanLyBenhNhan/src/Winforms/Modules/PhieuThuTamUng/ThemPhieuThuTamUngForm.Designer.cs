namespace QuanLyBenhNhan.Winforms.Modules.PhieuThuTamUng
{
    partial class ThemPhieuThuTamUngForm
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
            labelDaTamUng = new Label();
            labelGiaTriDaTamUng = new Label();
            labelNguoiThu = new Label();
            labelTenNguoiThu = new Label();
            labelSoTien = new Label();
            numericUpDownSoTien = new NumericUpDown();
            labelHinhThuc = new Label();
            comboBoxHinhThucThanhToan = new ComboBox();
            labelGhiChu = new Label();
            textBoxGhiChu = new TextBox();
            buttonLuu = new Button();
            buttonHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoTien).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(218, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Lập phiếu thu tạm ứng";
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
            comboBoxDotDieuTri.Location = new Point(177, 58);
            comboBoxDotDieuTri.Name = "comboBoxDotDieuTri";
            comboBoxDotDieuTri.Size = new Size(440, 28);
            comboBoxDotDieuTri.TabIndex = 2;
            comboBoxDotDieuTri.SelectedIndexChanged += comboBoxDotDieuTri_SelectedIndexChanged;
            // 
            // labelDaTamUng
            // 
            labelDaTamUng.AutoSize = true;
            labelDaTamUng.Location = new Point(19, 102);
            labelDaTamUng.Name = "labelDaTamUng";
            labelDaTamUng.Size = new Size(88, 20);
            labelDaTamUng.TabIndex = 3;
            labelDaTamUng.Text = "Đã tạm ứng";
            // 
            // labelGiaTriDaTamUng
            // 
            labelGiaTriDaTamUng.AutoSize = true;
            labelGiaTriDaTamUng.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTriDaTamUng.ForeColor = Color.FromArgb(19, 78, 74);
            labelGiaTriDaTamUng.Location = new Point(177, 102);
            labelGiaTriDaTamUng.Name = "labelGiaTriDaTamUng";
            labelGiaTriDaTamUng.Size = new Size(34, 20);
            labelGiaTriDaTamUng.TabIndex = 4;
            labelGiaTriDaTamUng.Text = "0 đ";
            // 
            // labelNguoiThu
            // 
            labelNguoiThu.AutoSize = true;
            labelNguoiThu.Location = new Point(19, 142);
            labelNguoiThu.Name = "labelNguoiThu";
            labelNguoiThu.Size = new Size(76, 20);
            labelNguoiThu.TabIndex = 5;
            labelNguoiThu.Text = "Người thu";
            // 
            // labelTenNguoiThu
            // 
            labelTenNguoiThu.AutoSize = true;
            labelTenNguoiThu.Location = new Point(177, 142);
            labelTenNguoiThu.Name = "labelTenNguoiThu";
            labelTenNguoiThu.Size = new Size(76, 20);
            labelTenNguoiThu.TabIndex = 6;
            labelTenNguoiThu.Text = "Người thu";
            // 
            // labelSoTien
            // 
            labelSoTien.AutoSize = true;
            labelSoTien.Location = new Point(19, 182);
            labelSoTien.Name = "labelSoTien";
            labelSoTien.Size = new Size(81, 20);
            labelSoTien.TabIndex = 7;
            labelSoTien.Text = "Số tiền (đ)";
            // 
            // numericUpDownSoTien
            // 
            numericUpDownSoTien.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownSoTien.Location = new Point(177, 180);
            numericUpDownSoTien.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownSoTien.Name = "numericUpDownSoTien";
            numericUpDownSoTien.Size = new Size(440, 27);
            numericUpDownSoTien.TabIndex = 8;
            numericUpDownSoTien.ThousandsSeparator = true;
            numericUpDownSoTien.Value = new decimal(new int[] { 1000000, 0, 0, 0 });
            // 
            // labelHinhThuc
            // 
            labelHinhThuc.AutoSize = true;
            labelHinhThuc.Location = new Point(19, 222);
            labelHinhThuc.Name = "labelHinhThuc";
            labelHinhThuc.Size = new Size(146, 20);
            labelHinhThuc.TabIndex = 9;
            labelHinhThuc.Text = "Hình thức thanh toán";
            // 
            // comboBoxHinhThucThanhToan
            // 
            comboBoxHinhThucThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHinhThucThanhToan.FormattingEnabled = true;
            comboBoxHinhThucThanhToan.Location = new Point(177, 220);
            comboBoxHinhThucThanhToan.Name = "comboBoxHinhThucThanhToan";
            comboBoxHinhThucThanhToan.Size = new Size(440, 28);
            comboBoxHinhThucThanhToan.TabIndex = 10;
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.Location = new Point(19, 262);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(60, 20);
            labelGhiChu.TabIndex = 11;
            labelGhiChu.Text = "Ghi chú";
            // 
            // textBoxGhiChu
            // 
            textBoxGhiChu.Location = new Point(177, 262);
            textBoxGhiChu.Multiline = true;
            textBoxGhiChu.Name = "textBoxGhiChu";
            textBoxGhiChu.ScrollBars = ScrollBars.Vertical;
            textBoxGhiChu.Size = new Size(440, 86);
            textBoxGhiChu.TabIndex = 12;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(523, 378);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 14;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(403, 378);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 13;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ThemPhieuThuTamUngForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 430);
            Controls.Add(labelTitle);
            Controls.Add(labelDotDieuTri);
            Controls.Add(comboBoxDotDieuTri);
            Controls.Add(labelDaTamUng);
            Controls.Add(labelGiaTriDaTamUng);
            Controls.Add(labelNguoiThu);
            Controls.Add(labelTenNguoiThu);
            Controls.Add(labelSoTien);
            Controls.Add(numericUpDownSoTien);
            Controls.Add(labelHinhThuc);
            Controls.Add(comboBoxHinhThucThanhToan);
            Controls.Add(labelGhiChu);
            Controls.Add(textBoxGhiChu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ThemPhieuThuTamUngForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lập phiếu thu tạm ứng";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDotDieuTri;
        private ComboBox comboBoxDotDieuTri;
        private Label labelDaTamUng;
        private Label labelGiaTriDaTamUng;
        private Label labelNguoiThu;
        private Label labelTenNguoiThu;
        private Label labelSoTien;
        private NumericUpDown numericUpDownSoTien;
        private Label labelHinhThuc;
        private ComboBox comboBoxHinhThucThanhToan;
        private Label labelGhiChu;
        private TextBox textBoxGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
