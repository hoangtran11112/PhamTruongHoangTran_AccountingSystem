using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PizzaPOS;

/// <summary>Thẻ bo góc có bóng đổ nhẹ.</summary>
public class RoundPanel : Panel
{
    public int Radius { get; set; } = 18;
    public Color Fill { get; set; } = Color.White;
    public bool Shadow { get; set; } = true;

    public RoundPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Bg;
        Padding = new Padding(18);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var body = new RectangleF(3, 2, Width - 7, Height - 7);
        if (Shadow)
        {
            for (int i = 5; i >= 1; i--)
            {
                var r = RectangleF.Inflate(body, i, i);
                r.Offset(0, 2);
                using var sp = Theme.Round(r, Radius + i);
                using var sb = new SolidBrush(Color.FromArgb(7, 30, 45, 35));
                g.FillPath(sb, sp);
            }
        }
        using var path = Theme.Round(body, Radius);
        using var fill = new SolidBrush(Fill);
        g.FillPath(fill, path);
        using var pen = new Pen(Theme.Line);
        g.DrawPath(pen, path);
    }
}

/// <summary>Nút bo tròn: đặc, viền (Outline) hoặc chip chọn (Active).</summary>
public class PillButton : Button
{
    public Color Back = Theme.Green;
    public Color BackHover = Theme.GreenDark;
    public Color TextColor = Color.White;
    public Color Backdrop = Color.White;
    public int Radius = 12;
    public bool Outline;
    bool _hover, _down;

    public PillButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.Bold;
        Height = 42;
        TabStop = false;
    }

    public void SetActive(bool active) { Outline = !active; Invalidate(); }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Backdrop);
        var r = new RectangleF(0.5f, 0.5f, Width - 2, Height - 2);
        using var path = Theme.Round(r, Radius);
        Color fill, fore;
        if (!Enabled) { fill = Color.FromArgb(226, 230, 227); fore = Theme.Muted; }
        else if (Outline) { fill = _hover ? Theme.GreenTint : Backdrop; fore = Back; }
        else { fill = _down ? Theme.Shade(Back, -0.18f) : _hover ? BackHover : Back; fore = TextColor; }
        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
        if (Outline && Enabled) using (var p = new Pen(Back, 1.5f)) g.DrawPath(p, path);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

/// <summary>Thẻ chỉ số (KPI) trên dashboard. Icon là tên biểu tượng vector (xem Icons.cs) hoặc emoji.</summary>
public class KpiCard : RoundPanel
{
    public string Title = "", Value = "-", Sub = "", Icon = "";
    public Color Accent = Theme.Green, Tint = Theme.GreenTint, SubColor = Theme.Muted;

    public void Set(string value, string sub)
    {
        Value = value; Sub = sub; Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int d = 46;
        var ic = new Rectangle(Width - d - 22, 22, d, d);
        using (var b = new SolidBrush(Tint)) g.FillEllipse(b, ic);
        if (Icons.Has(Icon))
            Icons.Draw(g, Icon, new Rectangle(ic.X + 11, ic.Y + 11, 24, 24), Accent);
        else
            TextRenderer.DrawText(g, Icon, Theme.EmojiS, ic, Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        using (var bar = new SolidBrush(Accent)) g.FillRectangle(bar, 3, 26, 4, 30);
        TextRenderer.DrawText(g, Title, Theme.Small, new Point(22, 20), Theme.Muted, TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Value, Theme.Kpi, new Point(20, 42), Theme.Ink, TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Sub, Theme.Small, new Point(22, Height - 36), SubColor, TextFormatFlags.NoPrefix);
    }
}

/// <summary>Ô nhập liệu gạch chân (màn hình đăng nhập, hộp thoại).</summary>
public class FieldBox : Panel
{
    public readonly TextBox Box = new();
    readonly Label cap = new();

    public FieldBox(string caption, bool password = false)
    {
        Height = 62;
        BackColor = Color.White;
        cap.Text = caption; cap.Font = Theme.Small; cap.ForeColor = Theme.Muted; cap.AutoSize = true; cap.Location = new Point(0, 0);
        Box.BorderStyle = BorderStyle.None; Box.Font = new Font("Segoe UI", 12f); Box.ForeColor = Theme.Ink;
        Box.Location = new Point(0, 24); Box.Width = 200; Box.UseSystemPasswordChar = password; Box.BackColor = Color.White;
        Controls.Add(cap); Controls.Add(Box);
        Box.GotFocus += (s, e) => Invalidate();
        Box.LostFocus += (s, e) => Invalidate();
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); Box.Width = Math.Max(20, Width); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Box.Focused ? Theme.Green : Theme.Line, Box.Focused ? 2f : 1f);
        e.Graphics.DrawLine(pen, 0, Height - 3, Width, Height - 3);
    }
}

/// <summary>Mục menu bên trái (icon vector + chữ).</summary>
public class NavButton : Control
{
    public string Icon = "", Caption = "";
    public bool Selected;
    bool _hover;

    public NavButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = 46; Cursor = Cursors.Hand; BackColor = Theme.GreenDark;
    }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.GreenDark);
        if (Selected || _hover)
        {
            using var b = new SolidBrush(Color.FromArgb(Selected ? 46 : 20, 255, 255, 255));
            using var p = Theme.Round(new RectangleF(12, 2, Width - 24, Height - 4), 12);
            g.FillPath(b, p);
        }
        if (Selected)
        {
            using var b = new SolidBrush(Theme.Gold);
            using var p = Theme.Round(new RectangleF(0, 11, 5, Height - 22), 2.5f);
            g.FillPath(b, p);
        }
        var col = Selected ? Color.White : Color.FromArgb(190, 226, 208);
        Icons.Draw(g, Icon, new Rectangle(26, (Height - 22) / 2, 22, 22), col, 1.8f);
        TextRenderer.DrawText(g, Caption, Theme.Bold, new Rectangle(62, 0, Width - 70, Height), col,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

/// <summary>Thẻ món ăn trên màn hình bán hàng (tự khóa khi hết món, hiện số phần đã chọn).</summary>
public class MenuCard : Control
{
    public string Ma = "", Ten = "", MaLoai = "";
    public decimal Gia;
    public int Ton;          // số phần còn bán được (đã xét tồn thành phẩm và nguyên liệu)
    public int InCart;       // số phần đang nằm trong giỏ
    bool _hover;
    public bool Available => Ton > 0;

    public MenuCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(190, 134);
        Margin = new Padding(0, 0, 14, 14);
        BackColor = Theme.Bg;
        Cursor = Cursors.Hand;
    }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    string IconName()
    {
        if (MaLoai.StartsWith("PIZZA")) return "pizza";
        if (MaLoai.StartsWith("MIY")) return "bowl";
        if (MaLoai.StartsWith("KHAIVI")) return "chicken";
        if (MaLoai.StartsWith("SALAD")) return "leaf";
        return "cup";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Bg);
        var rc = new RectangleF(2, 2, Width - 5, Height - 5);
        bool hot = _hover && Available;
        if (hot)
        {
            using var sh = new SolidBrush(Color.FromArgb(30, 11, 107, 58));
            using var sp = Theme.Round(new RectangleF(rc.X - 1, rc.Y + 1, rc.Width + 2, rc.Height + 3), 16);
            g.FillPath(sh, sp);
        }
        using (var path = Theme.Round(rc, 14))
        {
            using var fill = new SolidBrush(Color.White);
            g.FillPath(fill, path);
            using var pen = new Pen(InCart > 0 ? Theme.Green : hot ? Theme.GreenLight : Theme.Line, InCart > 0 || hot ? 1.8f : 1f);
            g.DrawPath(pen, path);
        }
        var circ = new Rectangle(14, 14, 44, 44);
        using (var b = new SolidBrush(Available ? Theme.GreenTint : Color.FromArgb(235, 237, 235))) g.FillEllipse(b, circ);
        Icons.Draw(g, IconName(), new Rectangle(circ.X + 10, circ.Y + 10, 24, 24), Available ? Theme.Green : Theme.Muted);

        int rem = Ton - InCart;
        string stock; Color sc;
        if (Ton <= 0) { stock = "Hết món"; sc = Theme.Red; }
        else if (rem <= 0) { stock = "Đã chọn hết"; sc = Theme.Red; }
        else if (rem <= 30) { stock = "Sắp hết · " + rem; sc = Color.FromArgb(176, 118, 0); }
        else { stock = "Còn " + rem; sc = Theme.Muted; }
        TextRenderer.DrawText(g, stock, Theme.Small, new Rectangle(60, 16, Width - 74, 22), sc,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        TextRenderer.DrawText(g, Ten, Theme.Bold, new Rectangle(14, 64, Width - 28, 40), Theme.Ink,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Fmt.Num(Gia) + " ₫", Theme.Bold, new Point(14, Height - 32), Theme.Green);

        if (InCart > 0)
        {
            var bd = new Rectangle(Width - 46, Height - 36, 32, 24);
            using var bp = Theme.Round(bd, 12);
            using var bb = new SolidBrush(Theme.Green);
            g.FillPath(bb, bp);
            TextRenderer.DrawText(g, "×" + InCart, Theme.Bold, bd, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        if (!Available)
        {
            using var ov = new SolidBrush(Color.FromArgb(150, 255, 255, 255));
            using var op = Theme.Round(rc, 14);
            g.FillPath(ov, op);
        }
    }
}

/// <summary>Biểu đồ cột doanh thu theo ngày (có tooltip khi rê chuột).</summary>
public class BarChart : Control
{
    string[] _labels = Array.Empty<string>();
    decimal[] _vals = Array.Empty<decimal>();
    int _hover = -1;

    public BarChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    public void SetData(string[] labels, decimal[] values) { _labels = labels; _vals = values; _hover = -1; Invalidate(); }

    Rectangle Plot() => new Rectangle(58, 10, Math.Max(10, Width - 68), Math.Max(10, Height - 10 - 28));

    static decimal Nice(decimal m)
    {
        if (m <= 0) return 1;
        double e = Math.Pow(10, Math.Floor(Math.Log10((double)m)));
        double f = (double)m / e;
        double n = f <= 1 ? 1 : f <= 2 ? 2 : f <= 2.5 ? 2.5 : f <= 5 ? 5 : 10;
        return (decimal)(n * e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_vals.Length == 0) return;
        var p = Plot();
        int i = (int)((e.X - p.Left) / (p.Width / (float)_vals.Length));
        if (i < 0 || i >= _vals.Length || e.X < p.Left) i = -1;
        if (i != _hover) { _hover = i; Invalidate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        if (_vals.Length == 0)
        {
            TextRenderer.DrawText(g, "Chưa có dữ liệu", Theme.Regular, ClientRectangle, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        var p = Plot();
        decimal max = Nice(Math.Max(_vals.Max(), 1));
        using (var pen = new Pen(Theme.Line))
        {
            for (int i = 0; i <= 4; i++)
            {
                int y = p.Bottom - (int)(p.Height * i / 4f);
                g.DrawLine(pen, p.Left, y, p.Right, y);
                TextRenderer.DrawText(g, Fmt.Short(max * i / 4), Theme.Small, new Rectangle(0, y - 9, p.Left - 6, 18), Theme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
        float slot = p.Width / (float)_vals.Length;
        float bw = Math.Max(3f, slot * 0.62f);
        int step = Math.Max(1, (int)Math.Ceiling(_vals.Length / 12.0));
        for (int i = 0; i < _vals.Length; i++)
        {
            float h = (float)(_vals[i] / max) * p.Height;
            float x = p.Left + slot * i + (slot - bw) / 2f;
            if (h >= 1f)
            {
                var rc = new RectangleF(x, p.Bottom - h, bw, h);
                var col = i == _hover ? Theme.Gold : Theme.Green;
                using var br = new LinearGradientBrush(new RectangleF(rc.X, rc.Y - 1, rc.Width, rc.Height + 2), Theme.Shade(col, 0.28f), col, 90f);
                using var path = Theme.Round(rc, Math.Min(4f, bw / 2f));
                g.FillPath(br, path);
            }
            if (i % step == 0)
                TextRenderer.DrawText(g, _labels[i], Theme.Small, new Rectangle((int)(p.Left + slot * i - 10), p.Bottom + 4, (int)slot + 20, 20), Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }
        if (_hover >= 0)
        {
            string t = _labels[_hover] + "  ·  " + Fmt.Money(_vals[_hover]);
            var sz = TextRenderer.MeasureText(t, Theme.Small);
            float tx = Math.Min(Math.Max(p.Left, p.Left + slot * _hover - sz.Width / 2f), Width - sz.Width - 20);
            var tr = new RectangleF(tx, 2, sz.Width + 16, 26);
            using var bp = Theme.Round(tr, 8);
            using var bb = new SolidBrush(Theme.Ink);
            g.FillPath(bb, bp);
            TextRenderer.DrawText(g, t, Theme.Small, Rectangle.Round(tr), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Biểu đồ vành khuyên + chú giải.</summary>
public class DonutChart : Control
{
    readonly List<(string label, decimal value)> _items = new();
    static readonly Color[] Pal = { Theme.Green, Theme.Gold, Theme.Red, Theme.GreenLight, Theme.Blue, Color.FromArgb(150, 110, 70) };

    public DonutChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    public void SetData(IEnumerable<(string, decimal)> items)
    {
        _items.Clear();
        _items.AddRange(items.Where(i => i.Item2 > 0));
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        decimal total = _items.Sum(i => i.value);
        if (total <= 0)
        {
            TextRenderer.DrawText(g, "Chưa có dữ liệu", Theme.Regular, ClientRectangle, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        int thick = 26;
        int size = Math.Min((int)(Width * 0.5f), Height) - 16;
        if (size < 60) size = 60;
        var rect = new Rectangle(8 + thick / 2, (Height - size) / 2 + thick / 2, size - thick, size - thick);
        float start = -90f;
        for (int i = 0; i < _items.Count; i++)
        {
            float sweep = (float)(_items[i].value / total) * 360f;
            using var pen = new Pen(Pal[i % Pal.Length], thick);
            g.DrawArc(pen, rect, start, Math.Max(0.5f, sweep - 1.2f));
            start += sweep;
        }
        var center = new Rectangle(rect.X, rect.Y + rect.Height / 2 - 22, rect.Width, 28);
        TextRenderer.DrawText(g, Fmt.Short(total), Theme.H2, center, Theme.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Tổng", Theme.Small, new Rectangle(rect.X, center.Bottom - 2, rect.Width, 20), Theme.Muted, TextFormatFlags.HorizontalCenter);

        int lx = size + 24, ly = Math.Max(8, (Height - _items.Count * 30) / 2);
        for (int i = 0; i < _items.Count; i++)
        {
            using (var b = new SolidBrush(Pal[i % Pal.Length])) g.FillEllipse(b, lx, ly + 7, 12, 12);
            string t = _items[i].label + "  " + (_items[i].value / total * 100m).ToString("0.#", Fmt.Culture) + "%";
            TextRenderer.DrawText(g, t, Theme.Small, new Rectangle(lx + 20, ly, Math.Max(10, Width - lx - 24), 26), Theme.Ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            ly += 30;
        }
    }
}

/// <summary>Vẽ chiếc pizza bằng GDI+ (trang trí màn hình đăng nhập).</summary>
public static class PizzaArt
{
    public static void Draw(Graphics g, float cx, float cy, float r)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var sb = new SolidBrush(Color.FromArgb(46, 0, 0, 0))) g.FillEllipse(sb, cx - r + 8, cy - r + 16, 2 * r, 2 * r);
        using (var b = new SolidBrush(Color.FromArgb(224, 162, 86))) g.FillEllipse(b, cx - r, cy - r, 2 * r, 2 * r);
        float r2 = r * 0.9f;
        using (var b = new SolidBrush(Color.FromArgb(200, 58, 44))) g.FillEllipse(b, cx - r2, cy - r2, 2 * r2, 2 * r2);
        float r3 = r * 0.86f;
        using (var b = new SolidBrush(Color.FromArgb(250, 214, 108))) g.FillEllipse(b, cx - r3, cy - r3, 2 * r3, 2 * r3);
        var rnd = new Random(11);
        using (var b = new SolidBrush(Color.FromArgb(255, 230, 150)))
            for (int i = 0; i < 16; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, d = r3 * 0.78 * Math.Sqrt(rnd.NextDouble());
                float br = r * (0.1f + (float)rnd.NextDouble() * 0.1f);
                g.FillEllipse(b, cx + (float)(Math.Cos(a) * d) - br, cy + (float)(Math.Sin(a) * d) - br, br * 2, br * 2);
            }
        using (var b = new SolidBrush(Color.FromArgb(178, 36, 36)))
        using (var dot = new SolidBrush(Color.FromArgb(120, 20, 20)))
            for (int i = 0; i < 9; i++)
            {
                double a = i * (Math.PI * 2 / 9) + 0.3, d = r3 * (i % 2 == 0 ? 0.62 : 0.3);
                float pr = r * 0.115f, px = cx + (float)(Math.Cos(a) * d), py = cy + (float)(Math.Sin(a) * d);
                g.FillEllipse(b, px - pr, py - pr, pr * 2, pr * 2);
                g.FillEllipse(dot, px - pr * 0.3f, py - pr * 0.3f, pr * 0.6f, pr * 0.6f);
            }
        using (var b = new SolidBrush(Color.FromArgb(46, 139, 87)))
            for (int i = 0; i < 8; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, d = r3 * 0.8 * Math.Sqrt(rnd.NextDouble());
                g.TranslateTransform(cx + (float)(Math.Cos(a) * d), cy + (float)(Math.Sin(a) * d));
                g.RotateTransform((float)(rnd.NextDouble() * 180));
                g.FillEllipse(b, -r * 0.04f, -r * 0.09f, r * 0.08f, r * 0.18f);
                g.ResetTransform();
            }
        using var pen = new Pen(Color.FromArgb(130, 160, 100, 40), 2f);
        for (int k = 0; k < 8; k++)
        {
            double a = k * Math.PI / 4;
            g.DrawLine(pen, cx, cy, cx + (float)(Math.Cos(a) * r * 0.97), cy + (float)(Math.Sin(a) * r * 0.97));
        }
    }
}

/// <summary>Chip người dùng ở góc phải thanh tiêu đề.</summary>
public class UserChip : Control
{
    public UserChip()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Size = new Size(250, 52);
        BackColor = Theme.Bg;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Bg);
        using (var b = new LinearGradientBrush(new Rectangle(0, 6, 40, 40), Theme.GreenLight, Theme.GreenDark, 60f))
            g.FillEllipse(b, 0, 6, 40, 40);
        string ini = string.IsNullOrEmpty(Session.TenNV) ? "?" : Session.TenNV.Trim().Split(' ').Last().Substring(0, 1).ToUpper();
        TextRenderer.DrawText(g, ini, Theme.H2, new Rectangle(0, 6, 40, 40), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, Session.TenNV ?? "", Theme.Bold, new Rectangle(50, 6, Width - 52, 22), Theme.Ink,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, (Session.TenQuyen ?? "") + " · " + (Session.MaNV ?? ""), Theme.Small, new Rectangle(50, 27, Width - 52, 20), Theme.Muted,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
}

/// <summary>Viên thuốc trạng thái có chấm màu (hiện trạng thái ca làm việc trên thanh tiêu đề).</summary>
public class StatusPill : Control
{
    public Color Dot = Theme.Muted;
    public StatusPill()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Size = new Size(260, 36); BackColor = Theme.Bg;
    }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Bg);
        using var p = Theme.Round(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 18);
        using (var b = new SolidBrush(Color.White)) g.FillPath(b, p);
        using (var pen = new Pen(Theme.Line)) g.DrawPath(pen, p);
        using (var d = new SolidBrush(Dot)) g.FillEllipse(d, 14, Height / 2 - 5, 10, 10);
        TextRenderer.DrawText(g, Text, Theme.Small, new Rectangle(32, 0, Width - 40, Height), Theme.Ink,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
