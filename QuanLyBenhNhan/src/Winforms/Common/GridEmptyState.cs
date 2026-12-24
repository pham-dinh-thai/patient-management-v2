using System.Drawing;
using System.Windows.Forms;

namespace QuanLyBenhNhan.Winforms.Common
{
    /// <summary>
    /// Hiển thị thông báo trạng thái rỗng trên DataGridView khi không có dòng dữ liệu.
    /// </summary>
    internal sealed class GridEmptyState
    {
        private readonly DataGridView _grid;
        private readonly Label _label;

        public GridEmptyState(DataGridView grid, string thongBao)
        {
            _grid = grid;
            _label = new Label
            {
                AutoSize = false,
                BackColor = grid.BackgroundColor,
                ForeColor = Color.FromArgb(110, 122, 120),
                Font = new Font("Segoe UI", 10F),
                Name = grid.Name + "EmptyState",
                Text = thongBao,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            _grid.Controls.Add(_label);
            _label.BringToFront();

            _grid.DataBindingComplete += (_, _) => CapNhat();
            _grid.RowsAdded += (_, _) => CapNhat();
            _grid.RowsRemoved += (_, _) => CapNhat();
            _grid.DataSourceChanged += (_, _) => CapNhat();
            _grid.Resize += (_, _) => CapNhat();
            CapNhat();
        }

        public void CapNhat()
        {
            if (_grid.IsDisposed)
            {
                return;
            }

            int soDong = 0;
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (!row.IsNewRow)
                {
                    soDong++;
                }
            }

            bool rong = soDong == 0;
            _label.Visible = rong;
            if (!rong)
            {
                return;
            }

            int header = _grid.ColumnHeadersVisible ? _grid.ColumnHeadersHeight : 0;
            _label.Bounds = new Rectangle(
                0,
                header,
                _grid.ClientSize.Width,
                System.Math.Max(0, _grid.ClientSize.Height - header));
            _label.BringToFront();
        }
    }
}
