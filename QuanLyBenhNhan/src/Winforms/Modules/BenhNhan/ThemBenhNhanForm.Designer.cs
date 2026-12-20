namespace QuanLyBenhNhan.Winforms.Modules.BenhNhan
{
    partial class ThemBenhNhanForm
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
            buttonLuu = new Button();
            buttonHuy = new Button();
            labelHoTen = new Label();
            textBoxHoTen = new TextBox();
            labelNgaySinh = new Label();
            dateTimePickerNgaySinh = new DateTimePicker();
            labelGioiTinh = new Label();
            comboBoxGioiTinh = new ComboBox();
            labelSoCCCD = new Label();
            textBoxSoCCCD = new TextBox();
            labelSoBHYT = new Label();
            textBoxSoBHYT = new TextBox();
            labelSoDienThoai = new Label();
            textBoxSoDienThoai = new TextBox();
            labelDiaChi = new Label();
            textBoxDiaChi = new TextBox();
            labelNgheNghiep = new Label();
            textBoxNgheNghiep = new TextBox();
            labelDanToc = new Label();
            textBoxDanToc = new TextBox();
            labelNguoiThanLienHe = new Label();
            textBoxNguoiThanLienHe = new TextBox();
            labelSDTNguoiThan = new Label();
            textBoxSDTNguoiThan = new TextBox();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(345, 560);
            buttonLuu.Name = "buttonLuu";
            buttonLuu.Size = new Size(94, 29);
            buttonLuu.TabIndex = 25;
            buttonLuu.Text = "Lưu";
            buttonLuu.UseVisualStyleBackColor = true;
            buttonLuu.Click += buttonLuu_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.BackColor = Color.Red;
            buttonHuy.ForeColor = Color.White;
            buttonHuy.Location = new Point(243, 560);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 24;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = false;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // labelHoTen
            // 
            labelHoTen.AutoSize = true;
            labelHoTen.Location = new Point(19, 66);
            labelHoTen.Name = "labelHoTen";
            labelHoTen.Size = new Size(44, 20);
            labelHoTen.TabIndex = 1;
            labelHoTen.Text = "Họ tên";
            // 
            // textBoxHoTen
            // 
            textBoxHoTen.Location = new Point(130, 63);
            textBoxHoTen.Name = "textBoxHoTen";
            textBoxHoTen.Size = new Size(360, 27);
            textBoxHoTen.TabIndex = 2;
            // 
            // labelNgaySinh
            // 
            labelNgaySinh.AutoSize = true;
            labelNgaySinh.Location = new Point(19, 106);
            labelNgaySinh.Name = "labelNgaySinh";
            labelNgaySinh.Size = new Size(67, 20);
            labelNgaySinh.TabIndex = 3;
            labelNgaySinh.Text = "Ngày sinh";
            // 
            // dateTimePickerNgaySinh
            // 
            dateTimePickerNgaySinh.Location = new Point(130, 103);
            dateTimePickerNgaySinh.MaxDate = new DateTime(2100, 12, 31);
            dateTimePickerNgaySinh.MinDate = new DateTime(1900, 1, 1);
            dateTimePickerNgaySinh.Name = "dateTimePickerNgaySinh";
            dateTimePickerNgaySinh.Size = new Size(360, 27);
            dateTimePickerNgaySinh.TabIndex = 4;
            // 
            // labelGioiTinh
            // 
            labelGioiTinh.AutoSize = true;
            labelGioiTinh.Location = new Point(19, 146);
            labelGioiTinh.Name = "labelGioiTinh";
            labelGioiTinh.Size = new Size(61, 20);
            labelGioiTinh.TabIndex = 5;
            labelGioiTinh.Text = "Giới tính";
            // 
            // comboBoxGioiTinh
            // 
            comboBoxGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGioiTinh.FormattingEnabled = true;
            comboBoxGioiTinh.Items.AddRange(new object[] { "", "Nam", "Nữ", "Khác" });
            comboBoxGioiTinh.Location = new Point(130, 143);
            comboBoxGioiTinh.Name = "comboBoxGioiTinh";
            comboBoxGioiTinh.Size = new Size(360, 28);
            comboBoxGioiTinh.TabIndex = 6;
            comboBoxGioiTinh.SelectedIndex = 0;
            // 
            // labelSoCCCD
            // 
            labelSoCCCD.AutoSize = true;
            labelSoCCCD.Location = new Point(19, 186);
            labelSoCCCD.Name = "labelSoCCCD";
            labelSoCCCD.Size = new Size(53, 20);
            labelSoCCCD.TabIndex = 7;
            labelSoCCCD.Text = "Số CCCD";
            // 
            // textBoxSoCCCD
            // 
            textBoxSoCCCD.Location = new Point(130, 183);
            textBoxSoCCCD.Name = "textBoxSoCCCD";
            textBoxSoCCCD.Size = new Size(360, 27);
            textBoxSoCCCD.TabIndex = 8;
            // 
            // labelSoBHYT
            // 
            labelSoBHYT.AutoSize = true;
            labelSoBHYT.Location = new Point(19, 226);
            labelSoBHYT.Name = "labelSoBHYT";
            labelSoBHYT.Size = new Size(54, 20);
            labelSoBHYT.TabIndex = 9;
            labelSoBHYT.Text = "Số BHYT";
            // 
            // textBoxSoBHYT
            // 
            textBoxSoBHYT.Location = new Point(130, 223);
            textBoxSoBHYT.Name = "textBoxSoBHYT";
            textBoxSoBHYT.Size = new Size(360, 27);
            textBoxSoBHYT.TabIndex = 10;
            // 
            // labelSoDienThoai
            // 
            labelSoDienThoai.AutoSize = true;
            labelSoDienThoai.Location = new Point(19, 266);
            labelSoDienThoai.Name = "labelSoDienThoai";
            labelSoDienThoai.Size = new Size(81, 20);
            labelSoDienThoai.TabIndex = 11;
            labelSoDienThoai.Text = "Điện thoại";
            // 
            // textBoxSoDienThoai
            // 
            textBoxSoDienThoai.Location = new Point(130, 263);
            textBoxSoDienThoai.Name = "textBoxSoDienThoai";
            textBoxSoDienThoai.Size = new Size(360, 27);
            textBoxSoDienThoai.TabIndex = 12;
            // 
            // labelDiaChi
            // 
            labelDiaChi.AutoSize = true;
            labelDiaChi.Location = new Point(19, 306);
            labelDiaChi.Name = "labelDiaChi";
            labelDiaChi.Size = new Size(44, 20);
            labelDiaChi.TabIndex = 13;
            labelDiaChi.Text = "Địa chỉ";
            // 
            // textBoxDiaChi
            // 
            textBoxDiaChi.Location = new Point(130, 303);
            textBoxDiaChi.Multiline = true;
            textBoxDiaChi.Name = "textBoxDiaChi";
            textBoxDiaChi.ScrollBars = ScrollBars.Vertical;
            textBoxDiaChi.Size = new Size(360, 70);
            textBoxDiaChi.TabIndex = 14;
            // 
            // labelNgheNghiep
            // 
            labelNgheNghiep.AutoSize = true;
            labelNgheNghiep.Location = new Point(19, 386);
            labelNgheNghiep.Name = "labelNgheNghiep";
            labelNgheNghiep.Size = new Size(74, 20);
            labelNgheNghiep.TabIndex = 15;
            labelNgheNghiep.Text = "Nghề nghiệp";
            // 
            // textBoxNgheNghiep
            // 
            textBoxNgheNghiep.Location = new Point(130, 383);
            textBoxNgheNghiep.Name = "textBoxNgheNghiep";
            textBoxNgheNghiep.Size = new Size(360, 27);
            textBoxNgheNghiep.TabIndex = 16;
            // 
            // labelDanToc
            // 
            labelDanToc.AutoSize = true;
            labelDanToc.Location = new Point(19, 426);
            labelDanToc.Name = "labelDanToc";
            labelDanToc.Size = new Size(48, 20);
            labelDanToc.TabIndex = 17;
            labelDanToc.Text = "Dân tộc";
            // 
            // textBoxDanToc
            // 
            textBoxDanToc.Location = new Point(130, 423);
            textBoxDanToc.Name = "textBoxDanToc";
            textBoxDanToc.Size = new Size(360, 27);
            textBoxDanToc.TabIndex = 18;
            // 
            // labelNguoiThanLienHe
            // 
            labelNguoiThanLienHe.AutoSize = true;
            labelNguoiThanLienHe.Location = new Point(19, 466);
            labelNguoiThanLienHe.Name = "labelNguoiThanLienHe";
            labelNguoiThanLienHe.Size = new Size(105, 20);
            labelNguoiThanLienHe.TabIndex = 19;
            labelNguoiThanLienHe.Text = "Người thân LH";
            // 
            // textBoxNguoiThanLienHe
            // 
            textBoxNguoiThanLienHe.Location = new Point(130, 463);
            textBoxNguoiThanLienHe.Name = "textBoxNguoiThanLienHe";
            textBoxNguoiThanLienHe.Size = new Size(360, 27);
            textBoxNguoiThanLienHe.TabIndex = 20;
            // 
            // labelSDTNguoiThan
            // 
            labelSDTNguoiThan.AutoSize = true;
            labelSDTNguoiThan.Location = new Point(19, 506);
            labelSDTNguoiThan.Name = "labelSDTNguoiThan";
            labelSDTNguoiThan.Size = new Size(118, 20);
            labelSDTNguoiThan.TabIndex = 21;
            labelSDTNguoiThan.Text = "SĐT người thân";
            // 
            // textBoxSDTNguoiThan
            // 
            textBoxSDTNguoiThan.Location = new Point(130, 503);
            textBoxSDTNguoiThan.Name = "textBoxSDTNguoiThan";
            textBoxSDTNguoiThan.Size = new Size(360, 27);
            textBoxSDTNguoiThan.TabIndex = 22;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(112, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Thêm bệnh nhân";
            // 
            // ThemBenhNhanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 610);
            Controls.Add(textBoxSDTNguoiThan);
            Controls.Add(labelSDTNguoiThan);
            Controls.Add(textBoxNguoiThanLienHe);
            Controls.Add(labelNguoiThanLienHe);
            Controls.Add(textBoxDanToc);
            Controls.Add(labelDanToc);
            Controls.Add(textBoxNgheNghiep);
            Controls.Add(labelNgheNghiep);
            Controls.Add(textBoxDiaChi);
            Controls.Add(labelDiaChi);
            Controls.Add(textBoxSoDienThoai);
            Controls.Add(labelSoDienThoai);
            Controls.Add(textBoxSoBHYT);
            Controls.Add(labelSoBHYT);
            Controls.Add(textBoxSoCCCD);
            Controls.Add(labelSoCCCD);
            Controls.Add(comboBoxGioiTinh);
            Controls.Add(labelGioiTinh);
            Controls.Add(dateTimePickerNgaySinh);
            Controls.Add(labelNgaySinh);
            Controls.Add(textBoxHoTen);
            Controls.Add(labelHoTen);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelTitle);
            Name = "ThemBenhNhanForm";
            Text = "Thêm bệnh nhân";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelHoTen;
        private TextBox textBoxHoTen;
        private Label labelNgaySinh;
        private DateTimePicker dateTimePickerNgaySinh;
        private Label labelGioiTinh;
        private ComboBox comboBoxGioiTinh;
        private Label labelSoCCCD;
        private TextBox textBoxSoCCCD;
        private Label labelSoBHYT;
        private TextBox textBoxSoBHYT;
        private Label labelSoDienThoai;
        private TextBox textBoxSoDienThoai;
        private Label labelDiaChi;
        private TextBox textBoxDiaChi;
        private Label labelNgheNghiep;
        private TextBox textBoxNgheNghiep;
        private Label labelDanToc;
        private TextBox textBoxDanToc;
        private Label labelNguoiThanLienHe;
        private TextBox textBoxNguoiThanLienHe;
        private Label labelSDTNguoiThan;
        private TextBox textBoxSDTNguoiThan;
        private Label labelTitle;
    }
}
