using System.Windows.Forms;

namespace PizzaPOS;

public abstract class PageBase : UserControl
{
    public abstract string Title { get; }
    public abstract string Subtitle { get; }
    public virtual void OnShow() { }

    protected PageBase()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Bg;
        Padding = new Padding(26, 6, 26, 22);
        DoubleBuffered = true;
    }

    /// <summary>Tạo thẻ trắng có tiêu đề + nội dung (Fill) bên trong.</summary>
    protected static RoundPanel Card(string title, Control content)
    {
        var p = new RoundPanel();
        content.Dock = DockStyle.Fill;
        p.Controls.Add(content);
        if (!string.IsNullOrEmpty(title))
        {
            var t = Theme.Lbl(title, Theme.H2, Theme.Ink, false);
            t.Dock = DockStyle.Top; t.Height = 34;
            p.Controls.Add(t);
        }
        content.BringToFront();
        return p;
    }
}
