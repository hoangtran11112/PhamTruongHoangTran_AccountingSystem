using System.Drawing;
using System.Drawing.Drawing2D;

namespace PizzaPOS;

/// <summary>Bộ biểu tượng vẽ bằng GDI+ (sắc nét ở mọi độ phân giải, không phụ thuộc font emoji).</summary>
public static class Icons
{
    static readonly HashSet<string> Known = new()
    {
        "dash", "pos", "inv", "debt", "ledger", "menu", "kho", "logout", "money", "alert", "check", "users", "book",
        "up", "down", "flag", "pizza", "bowl", "chicken", "leaf", "cup", "truck", "box", "clock", "recipe"
    };
    public static bool Has(string n) => n != null && Known.Contains(n);

    static void FillRound(Graphics g, Brush b, float x, float y, float w, float h, float rad)
    {
        using var p = Theme.Round(new RectangleF(x, y, w, h), rad);
        g.FillPath(b, p);
    }

    public static void Draw(Graphics g, string name, Rectangle r, Color color, float stroke = 1.9f)
    {
        var state = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Min(r.Width, r.Height) / 24f;
        g.TranslateTransform(r.X + (r.Width - 24 * s) / 2f, r.Y + (r.Height - 24 * s) / 2f);
        g.ScaleTransform(s, s);
        using var pen = new Pen(color, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using var br = new SolidBrush(color);
        void L(float x1, float y1, float x2, float y2) => g.DrawLine(pen, x1, y1, x2, y2);
        void E(float x, float y, float w, float h) => g.DrawEllipse(pen, x, y, w, h);
        void Poly(params float[] v)
        {
            var pts = new PointF[v.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new PointF(v[2 * i], v[2 * i + 1]);
            g.DrawPolygon(pen, pts);
        }

        switch (name)
        {
            case "dash":
                FillRound(g, br, 4, 12, 4, 8, 1.2f); FillRound(g, br, 10, 6, 4, 14, 1.2f); FillRound(g, br, 16, 3, 4, 17, 1.2f);
                break;
            case "pos":
            case "pizza":
                {
                    using var p = new GraphicsPath();
                    p.AddLine(12, 21, 3, 7); p.AddBezier(3, 7, 8, 3, 16, 3, 21, 7); p.AddLine(21, 7, 12, 21);
                    g.DrawPath(pen, p);
                    g.FillEllipse(br, 8.3f, 7.8f, 2.8f, 2.8f); g.FillEllipse(br, 13f, 8.8f, 2.8f, 2.8f); g.FillEllipse(br, 10.8f, 13f, 2.8f, 2.8f);
                    break;
                }
            case "inv":
                Poly(5, 3, 19, 3, 19, 21, 16.5f, 19, 14, 21, 11.5f, 19, 9, 21, 6.5f, 19, 5, 21);
                L(8.5f, 8, 15.5f, 8); L(8.5f, 12, 15.5f, 12); L(8.5f, 16, 12.5f, 16);
                break;
            case "debt":
                {
                    using var p = Theme.Round(new RectangleF(3, 5.5f, 18, 13), 2.5f);
                    g.DrawPath(pen, p);
                    g.FillRectangle(br, 3.5f, 9.5f, 17, 2.6f); L(6.5f, 15.5f, 10.5f, 15.5f);
                    break;
                }
            case "ledger":
            case "book":
                {
                    using var p = Theme.Round(new RectangleF(4, 3.5f, 16, 17), 2.2f);
                    g.DrawPath(pen, p);
                    L(9, 3.5f, 9, 20.5f); L(12.5f, 9, 17, 9); L(12.5f, 13, 17, 13);
                    break;
                }
            case "menu":
                E(4, 4, 16, 16); E(8.2f, 8.2f, 7.6f, 7.6f);
                break;
            case "recipe":
                {
                    using var p = Theme.Round(new RectangleF(5, 3, 14, 18), 2f);
                    g.DrawPath(pen, p);
                    L(8.5f, 8, 15.5f, 8); L(8.5f, 12, 15.5f, 12); L(8.5f, 16, 12, 16);
                    g.FillEllipse(br, 14.2f, 14.4f, 3.2f, 3.2f);
                    break;
                }
            case "kho":
            case "box":
                Poly(12, 3, 20, 7.5f, 20, 16.5f, 12, 21, 4, 16.5f, 4, 7.5f);
                L(4, 7.5f, 12, 12); L(12, 12, 20, 7.5f); L(12, 12, 12, 21);
                break;
            case "logout":
                L(10, 4, 5, 4); L(5, 4, 5, 20); L(5, 20, 10, 20);
                L(9, 12, 20, 12); L(16, 8, 20, 12); L(16, 16, 20, 12);
                break;
            case "money":
                E(3, 3, 18, 18); L(8, 9.5f, 16, 9.5f); L(8, 14.5f, 16, 14.5f); L(12, 6.5f, 12, 17.5f);
                break;
            case "alert":
                Poly(12, 3.5f, 21.5f, 20, 2.5f, 20); L(12, 9.5f, 12, 14); g.FillEllipse(br, 11f, 16f, 2f, 2f);
                break;
            case "check":
                E(3, 3, 18, 18); L(7.5f, 12.5f, 10.5f, 15.5f); L(10.5f, 15.5f, 16.5f, 9);
                break;
            case "users":
                E(8.5f, 3.5f, 7, 7); g.DrawArc(pen, 4, 13, 16, 14, 180, 180);
                break;
            case "up":
                L(12, 20, 12, 5); L(6, 11, 12, 5); L(18, 11, 12, 5);
                break;
            case "down":
                L(12, 4, 12, 19); L(6, 13, 12, 19); L(18, 13, 12, 19);
                break;
            case "flag":
                L(6, 3, 6, 21); Poly(6, 4, 18, 4, 15, 8, 18, 12, 6, 12);
                break;
            case "bowl":
                {
                    using var p = new GraphicsPath();
                    p.AddArc(3, 7, 18, 14, 0, 180);
                    p.CloseFigure();
                    g.DrawPath(pen, p);
                    L(8, 3, 12.5f, 9.5f); L(11, 2.5f, 16, 9);
                    break;
                }
            case "chicken":
                E(7, 3.5f, 13, 11.5f); L(9.5f, 13, 5.5f, 18.5f); g.FillEllipse(br, 3.2f, 17.4f, 3f, 3f); g.FillEllipse(br, 5.8f, 19.6f, 3f, 3f);
                break;
            case "leaf":
                {
                    using var p = new GraphicsPath();
                    p.AddBezier(4, 20, 3, 10, 10, 4, 20, 4);
                    p.AddBezier(20, 4, 21, 14, 14, 21, 4, 20);
                    g.DrawPath(pen, p);
                    L(4, 20, 13.5f, 10.5f);
                    break;
                }
            case "cup":
                Poly(6, 8, 18, 8, 16, 21, 8, 21); L(13, 8, 15, 3); L(15, 3, 18.5f, 3);
                break;
            case "truck":
                {
                    using var p = Theme.Round(new RectangleF(2, 6.5f, 12.5f, 10), 1.5f);
                    g.DrawPath(pen, p);
                    Poly(14.5f, 10, 19, 10, 22, 13.2f, 22, 16.5f, 14.5f, 16.5f);
                    E(5, 16.5f, 3.6f, 3.6f); E(16, 16.5f, 3.6f, 3.6f);
                    break;
                }
            case "clock":
                E(3, 3, 18, 18); L(12, 7, 12, 12); L(12, 12, 16, 14.5f);
                break;
        }
        g.Restore(state);
    }
}
