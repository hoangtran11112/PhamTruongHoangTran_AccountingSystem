using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PizzaPOS;

/// <summary>Bảng màu, font và hàm dựng giao diện dùng chung (thương hiệu xanh lá + đỏ).</summary>
public static class Theme
{
    public static readonly Color Green = Color.FromArgb(11, 107, 58);
    public static readonly Color GreenDark = Color.FromArgb(7, 70, 38);
    public static readonly Color GreenLight = Color.FromArgb(46, 160, 98);
    public static readonly Color GreenTint = Color.FromArgb(226, 243, 233);
    public static readonly Color Red = Color.FromArgb(209, 35, 42);
    public static readonly Color RedTint = Color.FromArgb(252, 230, 231);
    public static readonly Color Gold = Color.FromArgb(242, 169, 0);
    public static readonly Color GoldTint = Color.FromArgb(255, 243, 211);
    public static readonly Color Blue = Color.FromArgb(52, 112, 196);
    public static readonly Color Bg = Color.FromArgb(241, 245, 242);
    public static readonly Color Ink = Color.FromArgb(28, 40, 33);
    public static readonly Color Muted = Color.FromArgb(118, 131, 124);
    public static readonly Color Line = Color.FromArgb(224, 231, 226);

    public static readonly Font Regular = new("Segoe UI", 10f);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font Bold = new("Segoe UI Semibold", 10f);
    public static readonly Font H1 = new("Segoe UI Semibold", 20f);
    public static readonly Font H2 = new("Segoe UI Semibold", 13f);
    public static readonly Font Kpi = new("Segoe UI Semibold", 20f);
    public static readonly Font Emoji = new("Segoe UI Emoji", 16f);
    public static readonly Font EmojiS = new("Segoe UI Emoji", 12f);

    static readonly Font BadgeFont = new("Segoe UI Semibold", 8.75f);

    /// <summary>Vẽ cột trạng thái dạng "huy hiệu" bo tròn có màu (như các ứng dụng quản trị hiện đại).</summary>
    public static void Badges(DataGridView g, string col, Func<string, (Color fg, Color bg)> map)
    {
        g.CellPainting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || g.Columns[e.ColumnIndex].Name != col) return;
            e.PaintBackground(e.CellBounds, true);
            string v = Convert.ToString(e.FormattedValue);
            if (!string.IsNullOrEmpty(v))
            {
                var (fg, bg) = map(v);
                var sz = TextRenderer.MeasureText(v, BadgeFont);
                int w = Math.Min(sz.Width + 24, e.CellBounds.Width - 12);
                var rc = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, w, 24);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var p = Round(rc, 12);
                using var b = new SolidBrush(bg);
                e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, v, BadgeFont, rc, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            e.Handled = true;
        };
    }

    public static void Qty(DataGridView g, params string[] cols)
    {
        foreach (var c in cols)
        {
            if (!g.Columns.Contains(c)) continue;
            var col = g.Columns[c];
            col.DefaultCellStyle.Format = "#,##0.###";
            col.DefaultCellStyle.FormatProvider = Fmt.Culture;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    public static GraphicsPath Round(RectangleF r, float rad)
    {
        var p = new GraphicsPath();
        float d = rad * 2;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        if (d <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static Color Shade(Color c, float f) =>
        Color.FromArgb(c.A,
            (int)Math.Clamp(c.R * (1 + f), 0f, 255f),
            (int)Math.Clamp(c.G * (1 + f), 0f, 255f),
            (int)Math.Clamp(c.B * (1 + f), 0f, 255f));

    public static Label Lbl(string text, Font f, Color c, bool autoSize = true) =>
        new Label { Text = text, Font = f, ForeColor = c, AutoSize = autoSize, BackColor = Color.Transparent, UseMnemonic = false };

    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.GridColor = Line;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 248);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        g.ColumnHeadersDefaultCellStyle.Font = Bold;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 250, 248);
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 38;
        g.DefaultCellStyle.Font = Regular;
        g.DefaultCellStyle.ForeColor = Ink;
        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.SelectionBackColor = GreenTint;
        g.DefaultCellStyle.SelectionForeColor = Ink;
        g.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 253, 251);
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void Headers(DataGridView g, params (string col, string text)[] map)
    {
        foreach (var (c, t) in map) if (g.Columns.Contains(c)) g.Columns[c].HeaderText = t;
    }

    public static void Money(DataGridView g, params string[] cols)
    {
        foreach (var c in cols)
        {
            if (!g.Columns.Contains(c)) continue;
            var col = g.Columns[c];
            col.DefaultCellStyle.Format = "N0";
            col.DefaultCellStyle.FormatProvider = Fmt.Culture;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    public static void Dates(DataGridView g, string fmt, params string[] cols)
    {
        foreach (var c in cols) if (g.Columns.Contains(c)) g.Columns[c].DefaultCellStyle.Format = fmt;
    }

    public static void Hide(DataGridView g, params string[] cols)
    {
        foreach (var c in cols) if (g.Columns.Contains(c)) g.Columns[c].Visible = false;
    }
}
