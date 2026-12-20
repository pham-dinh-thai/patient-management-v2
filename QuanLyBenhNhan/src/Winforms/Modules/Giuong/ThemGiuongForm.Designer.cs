namespace QuanLyBenhNhan.Winforms.Modules.Giuong
{
    partial class ThemGiuongForm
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
            labelPhong = new Label();
            comboBoxPhong = new ComboBox();
            labelTenGiuong = new Label();
            textBoxTenGiuong = new TextBox();
            labelLoaiGiuong = new Label();
            textBoxLoaiGiuong = new TextBox();
            labelGiaGiuong = new Label();
            numericUpDownGiaGiuong = new NumericUpDown();
            labelTrangThai = new Label();
            comboBoxTrangThai = new ComboBox();
            labelTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGiaGiuong).BeginInit();
            SuspendLayout();
            // 
            // buttonLuu
            // 
            buttonLuu.Location = new Point(325, 275);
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
            buttonHuy.Location = new Point(223, 275);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 29);
            buttonHuy.TabIndex = 24;
            buttonHuy.Text = "Huỷ";
            buttonHuy.UseVisualStyleBackColor = false;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // labelPhong
            // 
            labelPhong.AutoSize = true;
            labelPhong.Location = new Point(19, 66);
            labelPhong.Name = "labelPhong";
            labelPhong.Size = new Size(39, 20);
            labelPhong.TabIndex = 14;
            labelPhong.Text = "Phòng";
            // 
            // comboBoxPhong
            // 
            comboBoxPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPhong.FormattingEnabled = true;
            comboBoxPhong.Location = new Point(139, 63);
            comboBoxPhong.Name = "comboBoxPhong";
            comboBoxPhong.Size = new Size(280, 28);
            comboBoxPhong.TabIndex = 15;
            // 
            // labelTenGiuong
            // 
            labelTenGiuong.AutoSize = true;
            labelTenGiuong.Location = new Point(19, 106);
            labelTenGiuong.Name = "labelTenGiuong";
            labelTenGiuong.Size = new Size(72, 20);
            labelTenGiuong.TabIndex = 16;
            labelTenGiuong.Text = "Tên giường";
            // 
            // textBoxTenGiuong
            // 
            textBoxTenGiuong.Location = new Point(139, 103);
            textBoxTenGiuong.Name = "textBoxTenGiuong";
            textBoxTenGiuong.Size = new Size(280, 27);
            textBoxTenGiuong.TabIndex = 17;
            // 
            // labelLoaiGiuong
            // 
            labelLoaiGiuong.AutoSize = true;
            labelLoaiGiuong.Location = new Point(19, 148);
            labelLoaiGiuong.Name = "labelLoaiGiuong";
            labelLoaiGiuong.Size = new Size(76, 20);
            labelLoaiGiuong.TabIndex = 18;
            labelLoaiGiuong.Text = "Loại giường";
            // 
            // textBoxLoaiGiuong
            // 
            textBoxLoaiGiuong.Location = new Point(139, 145);
            textBoxLoaiGiuong.Name = "textBoxLoaiGiuong";
            textBoxLoaiGiuong.Size = new Size(280, 27);
            textBoxLoaiGiuong.TabIndex = 19;
            // 
            // labelGiaGiuong
            // 
            labelGiaGiuong.AutoSize = true;
            labelGiaGiuong.Location = new Point(19, 190);
            labelGiaGiuong.Name = "labelGiaGiuong";
            labelGiaGiuong.Size = new Size(68, 20);
            labelGiaGiuong.TabIndex = 20;
            labelGiaGiuong.Text = "Giá giường";
            // 
            // numericUpDownGiaGiuong
            // 
            numericUpDownGiaGiuong.DecimalPlaces = 2;
            numericUpDownGiaGiuong.Location = new Point(139, 187);
            numericUpDownGiaGiuong.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownGiaGiuong.Name = "numericUpDownGiaGiuong";
            numericUpDownGiaGiuong.Size = new Size(150, 27);
            numericUpDownGiaGiuong.TabIndex = 21;
            numericUpDownGiaGiuong.ThousandsSeparator = true;
            // 
            // labelTrangThai
            // 
            labelTrangThai.AutoSize = true;
            labelTrangThai.Location = new Point(19, 232);
            labelTrangThai.Name = "labelTrangThai";
            labelTrangThai.Size = new Size(68, 20);
            labelTrangThai.TabIndex = 22;
            labelTrangThai.Text = "Trạng thái";
            // 
            // comboBoxTrangThai
            // 
            comboBoxTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTrangThai.FormattingEnabled = true;
            comboBoxTrangThai.Items.AddRange(new object[] { "Trống", "Đang dùng", "Bảo trì" });
            comboBoxTrangThai.Location = new Point(139, 229);
            comboBoxTrangThai.Name = "comboBoxTrangThai";
            comboBoxTrangThai.Size = new Size(150, 28);
            comboBoxTrangThai.TabIndex = 23;
            comboBoxTrangThai.SelectedIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(94, 25);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Thêm giường";
            // 
            // ThemGiuongForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 356);
            Controls.Add(comboBoxTrangThai);
            Controls.Add(labelTrangThai);
            Controls.Add(numericUpDownGiaGiuong);
            Controls.Add(labelGiaGiuong);
            Controls.Add(textBoxLoaiGiuong);
            Controls.Add(labelLoaiGiuong);
            Controls.Add(textBoxTenGiuong);
            Controls.Add(labelTenGiuong);
            Controls.Add(comboBoxPhong);
            Controls.Add(labelPhong);
            Controls.Add(buttonLuu);
            Controls.Add(buttonHuy);
            Controls.Add(labelTitle);
            Name = "ThemGiuongForm";
            Text = "Thêm giường";
            ((System.ComponentModel.ISupportInitialize)numericUpDownGiaGiuong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonLuu;
        private Button buttonHuy;
        private Label labelPhong;
        private ComboBox comboBoxPhong;
        private Label labelTenGiuong;
        private TextBox textBoxTenGiuong;
        private Label labelLoaiGiuong;
        private TextBox textBoxLoaiGiuong;
        private Label labelGiaGiuong;
        private NumericUpDown numericUpDownGiaGiuong;
        private Label labelTrangThai;
        private ComboBox comboBoxTrangThai;
        private Label labelTitle;
    }
}
