using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Common
{
    /// <summary>
    /// Xử lý phím tắt dùng chung: Ctrl+S kích hoạt nút lưu, Esc đóng hộp thoại.
    /// </summary>
    internal sealed class FormShortcutMessageFilter : IMessageFilter
    {
        private const int WmKeyDown = 0x0100;
        private const int VkS = 0x53;
        private const int VkEscape = 0x1B;

        private static readonly string[] TenNutLuu =
        {
            "buttonLuu",
            "buttonXacNhan",
            "buttonDangNhap"
        };

        private static readonly string[] TenNutHuy =
        {
            "buttonHuy"
        };

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WmKeyDown)
            {
                return false;
            }

            int keyCode = m.WParam.ToInt32();
            Form? form = Form.ActiveForm;
            if (form is null || form.IsDisposed || !form.Visible)
            {
                return false;
            }

            if (keyCode == VkS && (Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                Button? nutLuu = TimNutTheoTen(form, TenNutLuu);
                if (nutLuu is not null && nutLuu.Enabled && nutLuu.Visible)
                {
                    nutLuu.PerformClick();
                    return true;
                }

                return false;
            }

            if (keyCode == VkEscape && form.Modal)
            {
                if (form.ActiveControl is ComboBox { DroppedDown: true })
                {
                    return false;
                }

                Button? nutHuy = form.CancelButton as Button ?? TimNutTheoTen(form, TenNutHuy);
                if (nutHuy is not null && nutHuy.Enabled && nutHuy.Visible)
                {
                    nutHuy.PerformClick();
                }
                else
                {
                    form.DialogResult = DialogResult.Cancel;
                    form.Close();
                }

                return true;
            }

            return false;
        }

        internal static Button? TimNutTheoTen(Control root, IEnumerable<string> tenNut)
        {
            HashSet<string> tenCanTim = new HashSet<string>(tenNut, StringComparer.Ordinal);
            return TimNut(root, tenCanTim);
        }

        private static Button? TimNut(Control root, HashSet<string> tenCanTim)
        {
            foreach (Control control in root.Controls)
            {
                if (control is Button button && tenCanTim.Contains(button.Name))
                {
                    return button;
                }

                Button? timThay = TimNut(control, tenCanTim);
                if (timThay is not null)
                {
                    return timThay;
                }
            }

            return null;
        }
    }
}
