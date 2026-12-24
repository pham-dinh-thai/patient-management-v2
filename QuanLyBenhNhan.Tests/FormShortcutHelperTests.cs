using System.Windows.Forms;
using QuanLyBenhNhan.Winforms.Common;

namespace QuanLyBenhNhan.Tests;

public class FormShortcutHelperTests
{
    [Fact]
    public void TimNutTheoTen_TimThayNutLuuTrongPanelLongNhau()
    {
        using Form form = new Form();
        Panel panel = new Panel();
        Button buttonLuu = new Button { Name = "buttonLuu" };
        panel.Controls.Add(buttonLuu);
        form.Controls.Add(panel);

        Button? timThay = FormShortcutMessageFilter.TimNutTheoTen(
            form, new[] { "buttonLuu", "buttonXacNhan" });

        Assert.Same(buttonLuu, timThay);
    }

    [Fact]
    public void TimNutTheoTen_KhongCoNutPhuHop_TraVeNull()
    {
        using Form form = new Form();
        form.Controls.Add(new Button { Name = "buttonHuy" });

        Button? timThay = FormShortcutMessageFilter.TimNutTheoTen(
            form, new[] { "buttonLuu" });

        Assert.Null(timThay);
    }
}
