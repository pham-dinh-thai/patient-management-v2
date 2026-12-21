namespace QuanLyBenhNhan.Winforms.Modules.PhieuNhapVien
{
    partial class ThemPhieuNhapVienForm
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
            labelBenhNhan = new Label();
            comboBoxBenhNhan = new ComboBox();
            labelLoaiDoiTuong = new Label();
            comboBoxLoaiDoiTuong = new ComboBox();
            labelGiuong = new Label();
            comboBoxGiuong = new ComboBox();
            labelBacSi = new Label();
            comboBoxBacSi = new ComboBox();
            labelLyDo = new Label();
            textBoxLyDoNhapVien = new TextBox();
            labelChanDoan = new Label();
            textBoxChanDoanSoBo = new TextBox();
            labelGhiChu = new Label();
            textBoxGhiChu = new TextBox();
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
            labelTitle.Text = "Lập phiếu nhập viện";
            // 
            // labelBenhNhan
            // 
            labelBenhNhan.AutoSize = true;
            labelBenhNhan.Location = new Point(19, 62);
            labelBenhNhan.Name = "labelBenhNhan";
            labelBenhNhan.Size = new Size(78, 20);
            labelBenhNhan.TabIndex = 1;
            labelBenhNhan.Text = "Bệnh nhân";
            // 
            // comboBoxBenhNhan
            // 
            comboBoxBenhNhan.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBenhNhan.FormattingEnabled = true;
            comboBoxBenhNhan.Location = new Point(177, 54);
            comboBoxBenhNhan.Name = "comboBoxBenhNhan";
            comboBoxBenhNhan.Size = new Size(360, 28);
            comboBoxBenhNhan.TabIndex = 2;
            // 
            // labelLoaiDoiTuong
            // 
            labelLoaiDoiTuong.AutoSize = true;
            labelLoaiDoiTuong.Location = new Point(19, 102);
            labelLoaiDoiTuong.Name = "labelLoaiDoiTuong";
            labelLoaiDoiTuong.Size = new Size(152, 20);
            labelLoaiDoiTuong.TabIndex = 3;
            labelLoaiDoiTuong.Text = "Đối tượng thanh toán";
            // 
            // comboBoxLoaiDoiTuong
            // 
            comboBoxLoaiDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLoaiDoiTuong.FormattingEnabled = true;
            comboBoxLoaiDoiTuong.Location = new Point(177, 102);
            comboBoxLoaiDoiTuong.Name = "comboBoxLoaiDoiTuong";
            comboBoxLoaiDoiTuong.Size = new Size(360, 28);
            comboBoxLoaiDoiTuong.TabIndex = 4;
            // 
            // labelGiuong
            // 
            labelGiuong.AutoSize = true;
            labelGiuong.Location = new Point(19, 142);
            labelGiuong.Name = "labelGiuong";
            labelGiuong.Size = new Size(58, 20);
            labelGiuong.TabIndex = 5;
            labelGiuong.Text = "Giường";
            // 
            // comboBoxGiuong
            // 
            comboBoxGiuong.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGiuong.FormattingEnabled = true;
            comboBoxGiuong.Location = new Point(177, 145);
            comboBoxGiuong.Name = "comboBoxGiuong";
            comboBoxGiuong.Size = new Size(360, 28);
            comboBoxGiuong.TabIndex = 6;
            // 
            // labelBacSi
            // 
            labelBacSi.AutoSize = true;
            labelBacSi.Location = new Point(19, 182);
            labelBacSi.Name = "labelBacSi";
            labelBacSi.Size = new Size(47, 20);
            labelBacSi.TabIndex = 7;
            labelBacSi.Text = "Bác sĩ";
            // 
            // comboBoxBacSi
            // 
            comboBoxBacSi.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBacSi.FormattingEnabled = true;
            comboBoxBacSi.Location = new Point(177, 185);
            comboBoxBacSi.Name = "comboBoxBacSi";
            comboBoxBacSi.Size = new Size(360, 28);
            comboBoxBacSi.TabIndex = 8;
            // 
            // labelLyDo
            // 
            labelLyDo.AutoSize = true;
            labelLyDo.Location = new Point(19, 222);
            labelLyDo.Name = "labelLyDo";
            labelLyDo.Size = new Size(81, 20);
            labelLyDo.TabIndex = 9;
            labelLyDo.Text = "Lý do nhập";
            // 
            // textBoxLyDoNhapVien
            // 
            textBoxLyDoNhapVien.Location = new Point(177, 226);
            textBoxLyDoNhapVien.Name = "textBoxLyDoNhapVien";
            textBoxLyDoNhapVien.Size = new Size(360, 27);
            textBoxLyDoNhapVien.TabIndex = 10;
            // 
            // labelChanDoan
            // 
            labelChanDoan.AutoSize = true;
            labelChanDoan.Location = new Point(19, 262);
            labelChanDoan.Name = "labelChanDoan";
            labelChanDoan.Size = new Size(121, 20);
            labelChanDoan.TabIndex = 11;
            labelChanDoan.Text = "Chẩn đoán sơ bộ";
            // 
            // textBoxChanDoanSoBo
            // 
            textBoxChanDoanSoBo.Location = new Point(177, 266);
            textBoxChanDoanSoBo.Name = "textBoxChanDoanSoBo";
            textBoxChanDoanSoBo.Size = new Size(360, 27);
            textBoxChanDoanSoBo.TabIndex = 12;
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.Location = new Point(19, 302);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(58, 20);
            labelGhiChu.TabIndex = 13;
            labelGhiChu.Text = "Ghi chú";
            // 
            // textBoxGhiChu
            // 
            textBoxGhiChu.Location = new Point(177, 309);
            textBoxGhiChu.Multiline = true;
            textBoxGhiChu.Name = "textBoxGhiChu";
            textBoxGhiChu.ScrollBars = ScrollBars.Vertical;
            textBoxGhiChu.Size = new Size(360, 86);
            textBoxGhiChu.TabIndex = 14;
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(443, 430);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 17;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(323, 430);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 16;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ThemPhieuNhapVienForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 480);
            Controls.Add(labelTitle);
            Controls.Add(labelBenhNhan);
            Controls.Add(comboBoxBenhNhan);
            Controls.Add(labelLoaiDoiTuong);
            Controls.Add(comboBoxLoaiDoiTuong);
            Controls.Add(labelGiuong);
            Controls.Add(comboBoxGiuong);
            Controls.Add(labelBacSi);
            Controls.Add(comboBoxBacSi);
            Controls.Add(labelLyDo);
            Controls.Add(textBoxLyDoNhapVien);
            Controls.Add(labelChanDoan);
            Controls.Add(textBoxChanDoanSoBo);
            Controls.Add(labelGhiChu);
            Controls.Add(textBoxGhiChu);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Name = "ThemPhieuNhapVienForm";
            Text = "Lập phiếu nhập viện";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelBenhNhan;
        private ComboBox comboBoxBenhNhan;
        private Label labelLoaiDoiTuong;
        private ComboBox comboBoxLoaiDoiTuong;
        private Label labelGiuong;
        private ComboBox comboBoxGiuong;
        private Label labelBacSi;
        private ComboBox comboBoxBacSi;
        private Label labelLyDo;
        private TextBox textBoxLyDoNhapVien;
        private Label labelChanDoan;
        private TextBox textBoxChanDoanSoBo;
        private Label labelGhiChu;
        private TextBox textBoxGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;
    }
}
