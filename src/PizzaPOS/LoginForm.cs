using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PizzaPOS;

public class LoginForm : Form
{
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, int w, int l);

    readonly FieldBox fUser = new("MÃ NHÂN VIÊN");
    readonly FieldBox fPass = new("MẬT KHẨU", true);
    static readonly Font BrandFont = new("Segoe UI Semibold", 22f);
    readonly Label lblErr = new();
    readonly PillButton btn = new();

    public LoginForm()
    {
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(940, 580); BackColor = Color.White; DoubleBuffered = true;
        Text = "Đăng nhập - The Pizza Company";

        var left = new Panel { Dock = DockStyle.Left, Width = 470 };
        
        left.BackColor = Theme.GreenDark;

        var logo = new PictureBox
        {
            Left = 125,
            Top = 34,
            Width = 220,
            Height = 105,
            BackColor = Color.White,
            SizeMode = PictureBoxSizeMode.Zoom
        };

        var anhPizza = new PictureBox
        {
            Left = 36,
            Top = 162,
            Width = 398,
            Height = 340,
            SizeMode = PictureBoxSizeMode.Zoom
        };

        string thuMucAnh = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Assets");

        string fileLogo = System.IO.Path.Combine(thuMucAnh, "logo-tpc.png");
        string filePizza = System.IO.Path.Combine(thuMucAnh, "pizza-login.png");

        if (System.IO.File.Exists(fileLogo))
            logo.Image = Image.FromFile(fileLogo);

        if (System.IO.File.Exists(filePizza))
            anhPizza.Image = Image.FromFile(filePizza);

        logo.MouseDown += Drag;
        anhPizza.MouseDown += Drag;
        left.Controls.AddRange(new Control[] { logo, anhPizza });

        Disposed += (_, _) =>
        {
            logo.Image?.Dispose();
            anhPizza.Image?.Dispose();
        };
        left.MouseDown += Drag;

        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        right.MouseDown += Drag;
        Controls.Add(right); Controls.Add(left);

        var close = new Label { Text = "✕", Font = new Font("Segoe UI", 12f), ForeColor = Theme.Muted, AutoSize = true, Cursor = Cursors.Hand, Left = 418, Top = 14 };
        close.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        right.Controls.Add(close);

        var hello = Theme.Lbl("Chào mừng trở lại", Theme.H1, Theme.Ink);
        hello.Left = 64; hello.Top = 96;
        var sub = Theme.Lbl("Đăng nhập để bắt đầu ca làm việc", Theme.Regular, Theme.Muted);
        sub.Left = 66; sub.Top = 144;
        fUser.Left = 66; fUser.Top = 206; fUser.Width = 340;
        fPass.Left = 66; fPass.Top = 288; fPass.Width = 340;
        lblErr.AutoSize = false; lblErr.Left = 66; lblErr.Top = 366; lblErr.Width = 340; lblErr.Height = 40;
        lblErr.ForeColor = Theme.Red; lblErr.Font = Theme.Small; lblErr.BackColor = Color.White;
        btn.Text = "ĐĂNG NHẬP"; btn.Left = 66; btn.Top = 414; btn.Width = 340; btn.Height = 50; btn.Radius = 14;
        btn.Click += (s, e) => DoLogin();
        var hint = Theme.Lbl("Tài khoản mẫu: NV01 (Admin), NV04 (Kế toán),\nNV03 (Thu ngân)…  Xem mật khẩu trong script dữ liệu.", Theme.Small, Theme.Muted);
        hint.Left = 66; hint.Top = 490;

        right.Controls.AddRange(new Control[] { hello, sub, fUser, fPass, lblErr, btn, hint });
        AcceptButton = btn;
        Shown += (s, e) => fUser.Box.Focus();
    }

    void Drag(object s, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 0x2, 0);
    }

    void PaintLeft(object sender, PaintEventArgs e)
    {
        var p = (Panel)sender;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var b = new LinearGradientBrush(p.ClientRectangle, Theme.GreenDark, Theme.Green, 60f)) g.FillRectangle(b, p.ClientRectangle);
        using (var b = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
        {
            g.FillEllipse(b, -120, -120, 360, 360);
            g.FillEllipse(b, 260, 380, 360, 360);
        }
        PizzaArt.Draw(g, p.Width / 2f, 230, 132);
        TextRenderer.DrawText(g, "THE PIZZA COMPANY", BrandFont, new Rectangle(0, 396, p.Width, 44), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Hệ thống quản lý bán hàng", Theme.H2, new Rectangle(0, 442, p.Width, 28), Color.FromArgb(210, 240, 224),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Bán hàng · Thu tiền · Công nợ · Kiểm soát nội bộ", Theme.Small, new Rectangle(0, 476, p.Width, 24), Color.FromArgb(170, 214, 190),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    void DoLogin()
    {
        lblErr.Text = "";
        string u = fUser.Box.Text.Trim(), p = fPass.Box.Text;
        if (u == "" || p == "") { lblErr.Text = "Vui lòng nhập mã nhân viên và mật khẩu."; return; }
        try
        {
            btn.Enabled = false;
            var dt = Db.Query("EXEC dbo.sp_DangNhap @u, @p", ("@u", u), ("@p", p));
            if (dt.Rows.Count == 0) { lblErr.Text = "Sai mã nhân viên hoặc mật khẩu."; return; }
            var r = dt.Rows[0];
            Session.MaNV = (string)r["MaNhanVien"];
            Session.TenNV = (string)r["TenNhanVien"];
            Session.Quyen = (string)r["MaNhomQuyen"];
            Session.TenQuyen = (string)r["TenNhomQuyen"];
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblErr.Text = "Không kết nối được CSDL: " + ex.Message;
        }
        finally { btn.Enabled = true; }
    }
}
