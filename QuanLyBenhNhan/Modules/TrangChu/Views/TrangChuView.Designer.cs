using QuanLyBenhNhan.Common;

namespace QuanLyBenhNhan.Modules.TrangChu.Views
{
    partial class TrangChuView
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
            panelHeader = new Panel();
            labelXinChao = new Label();
            labelTieuDe = new Label();
            panelSidebar = new Panel();
            buttonQuanLyVaiTro = new Button();
            buttonQuanLyNguoiDung = new Button();
            panelNoiDung = new Panel();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(255, 255, 192);
            panelHeader.Controls.Add(labelXinChao);
            panelHeader.Controls.Add(labelTieuDe);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 64);
            panelHeader.TabIndex = 0;
            // 
            // labelXinChao
            // 
            labelXinChao.AutoSize = true;
            labelXinChao.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelXinChao.Location = new Point(629, 20);
            labelXinChao.Name = "labelXinChao";
            labelXinChao.Size = new Size(266, 31);
            labelXinChao.TabIndex = 1;
            labelXinChao.Text = "Xin chào, Tên người dùng";
            // 
            // labelTieuDe
            // 
            labelTieuDe.AutoSize = true;
            labelTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTieuDe.ForeColor = Color.FromArgb(19, 78, 74);
            labelTieuDe.Location = new Point(20, 16);
            labelTieuDe.Name = "labelTieuDe";
            labelTieuDe.Size = new Size(401, 32);
            labelTieuDe.TabIndex = 0;
            labelTieuDe.Text = "HỆ THỐNG QUẢN LÝ BỆNH NHÂN";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(19, 78, 74);
            panelSidebar.Controls.Add(buttonQuanLyVaiTro);
            panelSidebar.Controls.Add(buttonQuanLyNguoiDung);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 64);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(190, 536);
            panelSidebar.TabIndex = 1;
            // 
            // buttonQuanLyVaiTro
            // 
            buttonQuanLyVaiTro.BackColor = Color.Transparent;
            buttonQuanLyVaiTro.FlatStyle = FlatStyle.Flat;
            buttonQuanLyVaiTro.ForeColor = SystemColors.Control;
            buttonQuanLyVaiTro.Location = new Point(0, 60);
            buttonQuanLyVaiTro.Name = "buttonQuanLyVaiTro";
            buttonQuanLyVaiTro.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyVaiTro.Size = new Size(190, 42);
            buttonQuanLyVaiTro.TabIndex = 2;
            buttonQuanLyVaiTro.Text = "Quản lý vai trò";
            buttonQuanLyVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyVaiTro.UseVisualStyleBackColor = false;
            buttonQuanLyVaiTro.Click += buttonQuanLyVaiTro_Click;
            // 
            // buttonQuanLyNguoiDung
            // 
            buttonQuanLyNguoiDung.BackColor = Color.Transparent;
            buttonQuanLyNguoiDung.FlatStyle = FlatStyle.Flat;
            buttonQuanLyNguoiDung.ForeColor = SystemColors.Control;
            buttonQuanLyNguoiDung.Location = new Point(0, 12);
            buttonQuanLyNguoiDung.Name = "buttonQuanLyNguoiDung";
            buttonQuanLyNguoiDung.Padding = new Padding(16, 0, 0, 0);
            buttonQuanLyNguoiDung.Size = new Size(190, 42);
            buttonQuanLyNguoiDung.TabIndex = 1;
            buttonQuanLyNguoiDung.Text = "Quản lý người dùng";
            buttonQuanLyNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            buttonQuanLyNguoiDung.UseVisualStyleBackColor = false;
            buttonQuanLyNguoiDung.Click += buttonQuanLyNguoiDung_Click;
            // 
            // panelNoiDung
            // 
            panelNoiDung.BackColor = Color.FromArgb(240, 240, 240);
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(190, 64);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Size = new Size(810, 536);
            panelNoiDung.TabIndex = 2;
            // 
            // TrangChuView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(panelNoiDung);
            Controls.Add(panelSidebar);
            Controls.Add(panelHeader);
            MinimumSize = new Size(900, 550);
            Name = "TrangChuView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý bệnh nhân";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTieuDe;
        private Panel panelSidebar;
        private Button buttonQuanLyVaiTro;
        private Button buttonQuanLyNguoiDung;
        private Panel panelNoiDung;
        private Label labelXinChao;
    }
}
