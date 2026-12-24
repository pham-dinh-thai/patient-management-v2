namespace QuanLyBenhNhan.Winforms.Modules.HoaDonVienPhi
{
    partial class ThanhToanHoaDonForm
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
            labelHoaDon = new Label();
            labelGiaTriHoaDon = new Label();
            labelBenhNhan = new Label();
            labelGiaTriBenhNhan = new Label();
            labelConNo = new Label();
            labelGiaTriConNo = new Label();
            labelSoTien = new Label();
            numericUpDownSoTien = new NumericUpDown();
            labelHinhThuc = new Label();
            comboBoxHinhThuc = new ComboBox();
            labelGhiChu = new Label();
            buttonXacNhan = new Button();
            buttonHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoTien).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitle.Location = new Point(19, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(210, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Thanh toán hóa đơn viện phí";
            // 
            // labelHoaDon
            // 
            labelHoaDon.AutoSize = true;
            labelHoaDon.Location = new Point(19, 62);
            labelHoaDon.Name = "labelHoaDon";
            labelHoaDon.Size = new Size(80, 20);
            labelHoaDon.TabIndex = 1;
            labelHoaDon.Text = "Hóa đơn";
            // 
            // labelGiaTriHoaDon
            // 
            labelGiaTriHoaDon.AutoSize = true;
            labelGiaTriHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTriHoaDon.Location = new Point(180, 62);
            labelGiaTriHoaDon.Name = "labelGiaTriHoaDon";
            labelGiaTriHoaDon.Size = new Size(17, 20);
            labelGiaTriHoaDon.TabIndex = 2;
            labelGiaTriHoaDon.Text = "—";
            // 
            // labelBenhNhan
            // 
            labelBenhNhan.AutoSize = true;
            labelBenhNhan.Location = new Point(19, 98);
            labelBenhNhan.Name = "labelBenhNhan";
            labelBenhNhan.Size = new Size(84, 20);
            labelBenhNhan.TabIndex = 3;
            labelBenhNhan.Text = "Bệnh nhân";
            // 
            // labelGiaTriBenhNhan
            // 
            labelGiaTriBenhNhan.AutoSize = true;
            labelGiaTriBenhNhan.Location = new Point(180, 98);
            labelGiaTriBenhNhan.Name = "labelGiaTriBenhNhan";
            labelGiaTriBenhNhan.Size = new Size(17, 20);
            labelGiaTriBenhNhan.TabIndex = 4;
            labelGiaTriBenhNhan.Text = "—";
            // 
            // labelConNo
            // 
            labelConNo.AutoSize = true;
            labelConNo.Location = new Point(19, 134);
            labelConNo.Name = "labelConNo";
            labelConNo.Size = new Size(112, 20);
            labelConNo.TabIndex = 5;
            labelConNo.Text = "Số tiền còn nợ";
            // 
            // labelGiaTriConNo
            // 
            labelGiaTriConNo.AutoSize = true;
            labelGiaTriConNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            labelGiaTriConNo.ForeColor = Color.FromArgb(178, 34, 34);
            labelGiaTriConNo.Location = new Point(180, 134);
            labelGiaTriConNo.Name = "labelGiaTriConNo";
            labelGiaTriConNo.Size = new Size(17, 21);
            labelGiaTriConNo.TabIndex = 6;
            labelGiaTriConNo.Text = "—";
            // 
            // labelSoTien
            // 
            labelSoTien.AutoSize = true;
            labelSoTien.Location = new Point(19, 180);
            labelSoTien.Name = "labelSoTien";
            labelSoTien.Size = new Size(126, 20);
            labelSoTien.TabIndex = 7;
            labelSoTien.Text = "Số tiền thanh toán";
            // 
            // numericUpDownSoTien
            // 
            numericUpDownSoTien.DecimalPlaces = 2;
            numericUpDownSoTien.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownSoTien.Location = new Point(180, 178);
            numericUpDownSoTien.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownSoTien.Name = "numericUpDownSoTien";
            numericUpDownSoTien.Size = new Size(240, 27);
            numericUpDownSoTien.TabIndex = 8;
            numericUpDownSoTien.ThousandsSeparator = true;
            // 
            // labelHinhThuc
            // 
            labelHinhThuc.AutoSize = true;
            labelHinhThuc.Location = new Point(19, 222);
            labelHinhThuc.Name = "labelHinhThuc";
            labelHinhThuc.Size = new Size(170, 20);
            labelHinhThuc.TabIndex = 9;
            labelHinhThuc.Text = "Hình thức thanh toán";
            // 
            // comboBoxHinhThuc
            // 
            comboBoxHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHinhThuc.FormattingEnabled = true;
            comboBoxHinhThuc.Location = new Point(180, 218);
            comboBoxHinhThuc.Name = "comboBoxHinhThuc";
            comboBoxHinhThuc.Size = new Size(240, 28);
            comboBoxHinhThuc.TabIndex = 10;
            // 
            // labelGhiChu
            // 
            labelGhiChu.AutoSize = true;
            labelGhiChu.ForeColor = Color.FromArgb(110, 122, 120);
            labelGhiChu.Location = new Point(19, 264);
            labelGhiChu.Name = "labelGhiChu";
            labelGhiChu.Size = new Size(400, 20);
            labelGhiChu.TabIndex = 11;
            labelGhiChu.Text = "Có thể thu một phần, số còn lại sẽ tiếp tục được theo dõi.";
            // 
            // buttonXacNhan
            // 
            buttonXacNhan.Location = new Point(430, 310);
            buttonXacNhan.Name = "buttonXacNhan";
            buttonXacNhan.Size = new Size(104, 32);
            buttonXacNhan.TabIndex = 13;
            buttonXacNhan.Text = "Xác nhận thu";
            buttonXacNhan.UseVisualStyleBackColor = true;
            buttonXacNhan.Click += buttonXacNhan_Click;
            // 
            // buttonHuy
            // 
            buttonHuy.Location = new Point(320, 310);
            buttonHuy.Name = "buttonHuy";
            buttonHuy.Size = new Size(94, 32);
            buttonHuy.TabIndex = 12;
            buttonHuy.Text = "Hủy";
            buttonHuy.UseVisualStyleBackColor = true;
            buttonHuy.Click += buttonHuy_Click;
            // 
            // ThanhToanHoaDonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 362);
            Controls.Add(labelTitle);
            Controls.Add(labelHoaDon);
            Controls.Add(labelGiaTriHoaDon);
            Controls.Add(labelBenhNhan);
            Controls.Add(labelGiaTriBenhNhan);
            Controls.Add(labelConNo);
            Controls.Add(labelGiaTriConNo);
            Controls.Add(labelSoTien);
            Controls.Add(numericUpDownSoTien);
            Controls.Add(labelHinhThuc);
            Controls.Add(comboBoxHinhThuc);
            Controls.Add(labelGhiChu);
            Controls.Add(buttonXacNhan);
            Controls.Add(buttonHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ThanhToanHoaDonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thanh toán hóa đơn viện phí";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSoTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelHoaDon;
        private Label labelGiaTriHoaDon;
        private Label labelBenhNhan;
        private Label labelGiaTriBenhNhan;
        private Label labelConNo;
        private Label labelGiaTriConNo;
        private Label labelSoTien;
        private NumericUpDown numericUpDownSoTien;
        private Label labelHinhThuc;
        private ComboBox comboBoxHinhThuc;
        private Label labelGhiChu;
        private Button buttonXacNhan;
        private Button buttonHuy;
    }
}
