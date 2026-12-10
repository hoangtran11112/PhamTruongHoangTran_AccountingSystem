using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PizzaPOS;

public class MainForm : Form
{
    public static MainForm Current;
    static readonly Font BrandFont = new("Segoe UI Semibold", 15f);
    static readonly Font SectionFont = new("Segoe UI Semibold", 8f);

    readonly Panel side = new(), body = new(), host = new(), header = new();
    readonly Label lblTitle = new(), lblSub = new(), toast = new(), lblClock = new();
    readonly PillButton btnShift = new();
    readonly StatusPill pillShift = new();
    readonly UserChip chip = new();
    readonly Dictionary<string, PageBase> pages = new();
    readonly List<(string key, NavButton btn)> navs = new();
    readonly System.Windows.Forms.Timer toastTimer = new() { Interval = 3200 };
    readonly System.Windows.Forms.Timer clockTimer = new() { Interval = 20000 };

    public MainForm()
    {
        Current = this;
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        Text = "The Pizza Company – Hệ thống quản lý bán hàng";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1440, 860); MinimumSize = new Size(1240, 740);
        BackColor = Theme.Bg; Font = Theme.Regular; DoubleBuffered = true;

        BuildSide(); BuildHeader();

        host.Dock = DockStyle.Fill; host.BackColor = Theme.Bg;
        body.Dock = DockStyle.Fill; body.BackColor = Theme.Bg;
        body.Controls.Add(host); body.Controls.Add(header); host.BringToFront();
        Controls.Add(body); Controls.Add(side); body.BringToFront();

        toast.AutoSize = false; toast.Size = new Size(400, 52); toast.Visible = false;
        toast.TextAlign = ContentAlignment.MiddleCenter; toast.Font = Theme.Bold; toast.ForeColor = Color.White;
        Controls.Add(toast); toast.BringToFront();
        toastTimer.Tick += (s, e) => { toast.Visible = false; toastTimer.Stop(); };

        clockTimer.Tick += (s, e) => UpdateClock();
        clockTimer.Start(); UpdateClock();

        RefreshShift();
        ShowPage(Session.CanDashboard ? "dash" : "pos");
    }

    void UpdateClock() => lblClock.Text = DateTime.Now.ToString("HH:mm  ·  dd/MM/yyyy");

    // ---------------- Thanh bên ----------------
    void BuildSide()
    {
        side.Dock = DockStyle.Left; side.Width = 268; side.BackColor = Theme.GreenDark;

        var brand = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Theme.GreenDark };
        brand.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.GreenDark);
            var plate = new RectangleF(20, 18, side.Width - 40, 88);
            using (var p = Theme.Round(plate, 16)) using (var b = new SolidBrush(Color.White)) g.FillPath(b, p);
            var logo = Branding.Logo;
            if (logo != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                float ar = (float)logo.Width / logo.Height, h = 72, w = h * ar;
                if (w > plate.Width - 20) { w = plate.Width - 20; h = w / ar; }
                g.DrawImage(logo, plate.X + (plate.Width - w) / 2, plate.Y + (plate.Height - h) / 2, w, h);
            }
            else
            {
                PizzaArt.Draw(g, 70, 62, 28);
                TextRenderer.DrawText(g, "The Pizza Company", BrandFont, new Point(104, 46), Theme.Green);
            }
            TextRenderer.DrawText(g, "HỆ THỐNG QUẢN LÝ BÁN HÀNG", SectionFont, new Rectangle(0, 116, side.Width, 20),
                Color.FromArgb(150, 205, 175), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        side.Controls.Add(brand);

        var groups = new List<(string title, List<(string key, string icon, string text, bool ok)> items)>
        {
            ("TỔNG QUAN", new() { ("dash", "dash", "Tổng quan", Session.CanDashboard) }),
            ("BÁN HÀNG", new() { ("pos", "pos", "Bán hàng", Session.CanSell), ("inv", "inv", "Hóa đơn", true) }),
            ("KẾ TOÁN", new() { ("debt", "debt", "Công nợ & Phiếu thu", Session.CanDebt), ("ledger", "ledger", "Sổ sách kế toán", Session.CanLedger) }),
            ("KHO & THỰC ĐƠN", new() { ("menu", "menu", "Thực đơn & Tồn kho", Session.CanMenu), ("kho", "kho", "Kho nguyên liệu", Session.CanInventory) })
        };
        int y = 156;
        foreach (var gr in groups)
        {
            if (!gr.items.Any(i => i.ok)) continue;
            var lb = new Label { Text = gr.title, Font = SectionFont, ForeColor = Color.FromArgb(120, 185, 150), AutoSize = true, Left = 28, Top = y + 6, BackColor = Theme.GreenDark, UseMnemonic = false };
            side.Controls.Add(lb); y += 28;
            foreach (var it in gr.items.Where(i => i.ok))
            {
                var b = new NavButton { Icon = it.icon, Caption = it.text, Left = 0, Top = y, Width = side.Width };
                string k = it.key;
                b.Click += (s, e) => ShowPage(k);
                side.Controls.Add(b); navs.Add((k, b));
                y += 48;
            }
            y += 6;
        }

        lblClock.Font = Theme.Small; lblClock.ForeColor = Color.FromArgb(150, 205, 175); lblClock.AutoSize = false;
        lblClock.Dock = DockStyle.Bottom; lblClock.Height = 30; lblClock.TextAlign = ContentAlignment.MiddleCenter; lblClock.BackColor = Theme.GreenDark;

        var logout = new NavButton { Icon = "logout", Caption = "Đăng xuất", Dock = DockStyle.Bottom };
        logout.Click += (s, e) =>
        {
            if (!Dialogs.Confirm("Đăng xuất khỏi hệ thống?")) return;
            Application.Restart();
            Environment.Exit(0);
        };
        side.Controls.Add(lblClock); side.Controls.Add(logout);
    }

    // ---------------- Thanh tiêu đề ----------------
    void BuildHeader()
    {
        header.Dock = DockStyle.Top; header.Height = 92; header.BackColor = Theme.Bg;
        lblTitle.UseMnemonic = false; lblSub.UseMnemonic = false;
        lblTitle.Font = Theme.H1; lblTitle.ForeColor = Theme.Ink; lblTitle.AutoSize = true; lblTitle.Left = 26; lblTitle.Top = 14;
        lblSub.Font = Theme.Regular; lblSub.ForeColor = Theme.Muted; lblSub.AutoSize = true; lblSub.Left = 28; lblSub.Top = 56;
        btnShift.Size = new Size(116, 38); btnShift.Backdrop = Theme.Bg; btnShift.Radius = 19; btnShift.Click += (s, e) => ShiftClick();
        header.Controls.AddRange(new Control[] { lblTitle, lblSub, pillShift, btnShift, chip });
        bool sell = Session.CanSell;
        pillShift.Visible = sell; btnShift.Visible = sell;
        header.Resize += (s, e) => LayoutHeader();
        LayoutHeader();
    }

    void LayoutHeader()
    {
        chip.Left = header.Width - chip.Width - 22; chip.Top = 20;
        btnShift.Left = chip.Left - btnShift.Width - 16; btnShift.Top = 27;
        pillShift.Left = btnShift.Left - pillShift.Width - 10; pillShift.Top = 28;
    }

    // ---------------- Điều hướng ----------------
    PageBase Make(string key) => key switch
    {
        "dash" => new DashboardPage(),
        "pos" => new PosPage(),
        "inv" => new InvoicePage(),
        "debt" => new DebtPage(),
        "ledger" => new LedgerPage(),
        "menu" => new MenuPage(),
        "kho" => new KhoPage(),
        _ => throw new ArgumentException(key)
    };

    public void ShowPage(string key)
    {
        if (!pages.TryGetValue(key, out var page)) { page = Make(key); pages[key] = page; }
        host.Controls.Clear();
        host.Controls.Add(page);
        lblTitle.Text = page.Title; lblSub.Text = page.Subtitle;
        foreach (var (k, b) in navs) { b.Selected = k == key; b.Invalidate(); }
        try { page.OnShow(); }
        catch (Exception ex) { Dialogs.Error("Không tải được dữ liệu: " + ex.Message); }
    }

    // ---------------- Ca làm việc ----------------
    public void RefreshShift()
    {
        if (!Session.CanSell) return;
        try
        {
            var dt = Db.Query("SELECT TOP 1 MaCa, ThoiGianMo FROM dbo.CA_LAM_VIEC WHERE MaNhanVien=@nv AND ThoiGianDong IS NULL ORDER BY ThoiGianMo DESC",
                ("@nv", Session.MaNV));
            if (dt.Rows.Count > 0)
            {
                Session.MaCa = (string)dt.Rows[0]["MaCa"];
                var t = (DateTime)dt.Rows[0]["ThoiGianMo"];
                pillShift.Text = $"Ca {Session.MaCa} · mở {t:HH:mm dd/MM}"; pillShift.Dot = Theme.GreenLight;
                btnShift.Text = "Chốt ca"; btnShift.Back = Theme.Red; btnShift.BackHover = Theme.Shade(Theme.Red, -0.15f);
            }
            else
            {
                Session.MaCa = null;
                pillShift.Text = "Chưa mở ca làm việc"; pillShift.Dot = Theme.Gold;
                btnShift.Text = "Mở ca"; btnShift.Back = Theme.Green; btnShift.BackHover = Theme.GreenDark;
            }
            btnShift.Invalidate(); pillShift.Invalidate();
        }
        catch { }
    }

    void ShiftClick()
    {
        if (Session.MaCa == null)
        {
            var s = Dialogs.Ask("Mở ca làm việc", "Nhập số tiền mặt đầu ca trong két (VND):", "2000000", true);
            if (s == null) return;
            try
            {
                Session.MaCa = Db.ProcOut("dbo.sp_MoCa", "@MaCa", 10, ("@MaNhanVien", Session.MaNV), ("@TienMatDauCa", Fmt.ParseMoney(s)));
                Toast("Đã mở ca " + Session.MaCa);
            }
            catch (Exception ex) { Dialogs.Error(ex.Message); }
            RefreshShift();
            return;
        }
        try
        {
            var pre = Db.Query("EXEC dbo.sp_ZReport @c", ("@c", Session.MaCa)).Rows[0];
            decimal lt = Fmt.D(pre["TienMatLyThuyet"]);
            var s = Dialogs.Ask("Chốt ca",
                $"Tiền mặt lý thuyết trong két: {Fmt.Money(lt)}\r\nNhập số tiền mặt THỰC ĐẾM được:", ((long)lt).ToString(), true);
            if (s == null) return;
            var z = Db.Query("EXEC dbo.sp_DongCa @c, @t", ("@c", Session.MaCa), ("@t", Fmt.ParseMoney(s))).Rows[0];
            RefreshShift();
            Receipts.ShowZReport(this, z);
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
        RefreshShift();
    }

    // ---------------- Thông báo nhanh ----------------
    public static void Toast(string msg, bool ok = true) => Current?.ShowToast(msg, ok);

    void ShowToast(string msg, bool ok)
    {
        toast.Text = msg;
        toast.BackColor = ok ? Theme.Green : Theme.Red;
        toast.Left = ClientSize.Width - toast.Width - 24;
        toast.Top = ClientSize.Height - toast.Height - 24;
        toast.Visible = true; toast.BringToFront();
        toastTimer.Stop(); toastTimer.Start();
    }
}
