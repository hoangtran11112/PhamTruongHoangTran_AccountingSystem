using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

public class PosPage : PageBase
{
    public override string Title => "Bán hàng";
    public override string Subtitle => "Chọn món, tính tiền, thanh toán – hệ thống tự định khoản và trừ kho";

    class Line { public string Ma, Ten; public decimal Gia; public int SL, Ton; }

    readonly List<Line> cart = new();
    DataTable menu = new();
    string filter = "ALL";
    string method = "Tiền mặt";
    const decimal VAT = 0.08m;

    readonly FlowLayoutPanel flow = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Bg, Padding = new Padding(0, 8, 0, 0) };
    readonly FlowLayoutPanel chips = new() { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Bg, WrapContents = false };
    readonly TextBox txtSearch = new() { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11f), PlaceholderText = "Tìm món ăn…" };
    readonly DataGridView grid = new();
    readonly Label lblSub = new(), lblVat = new(), lblTotal = new(), lblChange = new();
    readonly TextBox txtGiven = new() { Font = new Font("Segoe UI", 12f), PlaceholderText = "Tiền khách đưa (tùy chọn)" };
    readonly ComboBox cboPartner = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
    readonly Panel pnlCash = new() { BackColor = Color.White }, pnlDebt = new() { BackColor = Color.White };
    readonly PillButton btnCash = new(), btnBank = new(), btnDebt = new(), btnPay = new();
    readonly Dictionary<string, PillButton> chipBtns = new();

    public PosPage()
    {
        // ---------- Bên trái: thực đơn ----------
        var left = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, Padding = new Padding(0, 0, 16, 0) };

        var searchWrap = new RoundPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(16, 12, 16, 8), Radius = 14 };
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.TextChanged += (s, e) => BuildCards();
        searchWrap.Controls.Add(txtSearch);

        foreach (var (k, t) in new[] { ("ALL", "Tất cả"), ("PIZZA", "🍕 Pizza"), ("MI", "🍝 Mì & Cơm"), ("KV", "🍗 Khai vị"), ("SALAD", "🥗 Salad"), ("NUOC", "🥤 Thức uống") })
        {
            var b = new PillButton { Text = t, Width = 118, Height = 38, Radius = 19, Backdrop = Theme.Bg, Margin = new Padding(0, 4, 10, 0) };
            string key = k;
            b.Click += (s, e) => { filter = key; UpdateChips(); BuildCards(); };
            chips.Controls.Add(b); chipBtns[k] = b;
        }

        var gap = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Theme.Bg };
        left.Controls.Add(flow); left.Controls.Add(chips); left.Controls.Add(gap); left.Controls.Add(searchWrap);
        flow.BringToFront();

        // ---------- Bên phải: giỏ hàng ----------
        var right = new RoundPanel { Dock = DockStyle.Right, Width = 440, Padding = new Padding(18, 16, 18, 16) };

        var title = Theme.Lbl("Đơn hàng hiện tại", Theme.H2, Theme.Ink, false);
        title.Dock = DockStyle.Top; title.Height = 34;

        Theme.StyleGrid(grid);
        grid.Dock = DockStyle.Fill;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        grid.RowTemplate.Height = 40;
        grid.Columns.Add("Ten", "Món"); grid.Columns.Add("SL", "SL"); grid.Columns.Add("Gia", "Đơn giá"); grid.Columns.Add("TT", "Thành tiền");
        grid.Columns["Ten"].Width = 150; grid.Columns["SL"].Width = 44; grid.Columns["Gia"].Width = 82; grid.Columns["TT"].Width = 96;
        grid.Columns["Ten"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        foreach (var c in new[] { "SL", "Gia", "TT" }) { grid.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; grid.Columns[c].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight; }
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 424, BackColor = Color.White };
        const int W = 400;
        int y = 8;
        var bMinus = new PillButton { Text = "−", Left = 0, Top = y, Width = 56, Height = 38, Outline = true };
        var bPlus = new PillButton { Text = "+", Left = 64, Top = y, Width = 56, Height = 38, Outline = true };
        var bDel = new PillButton { Text = "Xóa món", Left = 128, Top = y, Width = 100, Height = 38, Outline = true, Back = Theme.Red };
        var bClear = new PillButton { Text = "Xóa hết", Left = 236, Top = y, Width = 100, Height = 38, Outline = true, Back = Theme.Muted };
        bMinus.Click += (s, e) => Change(-1); bPlus.Click += (s, e) => Change(1);
        bDel.Click += (s, e) => { var l = Sel(); if (l != null) { cart.Remove(l); RefreshCart(); } };
        bClear.Click += (s, e) => { cart.Clear(); RefreshCart(); };

        y = 62;
        AddRow(bottom, ref y, "Tạm tính", lblSub, Theme.Regular, Theme.Ink, W);
        AddRow(bottom, ref y, "Thuế GTGT 8%", lblVat, Theme.Regular, Theme.Ink, W);
        y += 2;
        var cap = Theme.Lbl("TỔNG THANH TOÁN", Theme.Bold, Theme.Muted); cap.Left = 0; cap.Top = y + 10; bottom.Controls.Add(cap);
        lblTotal.Font = new Font("Segoe UI Semibold", 20f); lblTotal.ForeColor = Theme.Green; lblTotal.AutoSize = false;
        lblTotal.Left = 150; lblTotal.Top = y; lblTotal.Width = W - 150; lblTotal.Height = 44; lblTotal.TextAlign = ContentAlignment.MiddleRight; lblTotal.BackColor = Color.White;
        bottom.Controls.Add(lblTotal);
        y += 56;

        btnCash.Text = btnCash.Text = "Tiền mặt";
        btnBank.Text = "Chuyển khoản";
        btnDebt.Text = "Ghi công nợ";
        int bw = (W - 16) / 3;
        int x = 0;
        foreach (var (b, m) in new[] { (btnCash, "Tiền mặt"), (btnBank, "Chuyển khoản"), (btnDebt, "Công nợ đối tác") })
        {
            b.Left = x; b.Top = y; b.Width = bw; b.Height = 42; b.Radius = 12; x += bw + 8;
            string mm = m;
            b.Click += (s, e) => { method = mm; UpdateMethod(); };
            bottom.Controls.Add(b);
        }
        y += 54;

        pnlCash.SetBounds(0, y, W, 84); pnlDebt.SetBounds(0, y, W, 84);
        txtGiven.SetBounds(0, 4, W, 30);
        txtGiven.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        txtGiven.TextChanged += (s, e) => UpdateChange();
        lblChange.SetBounds(0, 42, W, 30); lblChange.Font = Theme.Bold; lblChange.ForeColor = Theme.Muted; lblChange.BackColor = Color.White;
        pnlCash.Controls.Add(txtGiven); pnlCash.Controls.Add(lblChange);
        cboPartner.SetBounds(0, 4, W, 30);
        var hint = Theme.Lbl("Công nợ được ghi tăng vào TK 131 của đối tác đã chọn.", Theme.Small, Theme.Muted); hint.Left = 0; hint.Top = 44;
        pnlDebt.Controls.Add(cboPartner); pnlDebt.Controls.Add(hint);
        y += 92;

        btnPay.Text = "THANH TOÁN"; btnPay.SetBounds(0, y, W, 56); btnPay.Radius = 16; btnPay.Font = new Font("Segoe UI Semibold", 13f);
        btnPay.Click += (s, e) => Pay();
        bottom.Controls.AddRange(new Control[] { bMinus, bPlus, bDel, bClear, pnlCash, pnlDebt, btnPay });

        right.Controls.Add(grid); right.Controls.Add(bottom); right.Controls.Add(title);
        grid.BringToFront();

        Controls.Add(left); Controls.Add(right);
        left.BringToFront();
        UpdateChips(); UpdateMethod(); RefreshCart();
    }

    static void AddRow(Panel p, ref int y, string cap, Label val, Font f, Color c, int w)
    {
        var l = Theme.Lbl(cap, Theme.Regular, Theme.Muted); l.Left = 0; l.Top = y; p.Controls.Add(l);
        val.Font = f; val.ForeColor = c; val.AutoSize = false; val.Left = 150; val.Top = y - 2; val.Width = w - 150; val.Height = 26;
        val.TextAlign = ContentAlignment.MiddleRight; val.BackColor = Color.White;
        p.Controls.Add(val);
        y += 28;
    }

    public override void OnShow()
    {
        var partners = Db.Query("SELECT MaDoiTac, TenDoiTac FROM dbo.KHACHHANG_DOITAC ORDER BY TenDoiTac");
        cboPartner.DataSource = partners; cboPartner.DisplayMember = "TenDoiTac"; cboPartner.ValueMember = "MaDoiTac";
        LoadMenu();
    }

    // ---------- Thực đơn ----------
    void LoadMenu()
    {
        // Nếu đã có định mức nguyên liệu: số phần bán được = min(tồn thành phẩm, số phần làm được theo nguyên liệu)
        if (Db.HasObject("dbo.vw_GiaVonTheoDinhMuc"))
            menu = Db.Query("SELECT m.MaMonAn, m.TenMonAn, m.DonGiaBan, m.MaLoai, " +
                            "CASE WHEN g.SoPhanToiDa IS NULL OR g.SoPhanToiDa >= m.SoLuongTon THEN m.SoLuongTon ELSE g.SoPhanToiDa END AS SoLuongTon " +
                            "FROM dbo.MON_AN m LEFT JOIN dbo.vw_GiaVonTheoDinhMuc g ON g.MaMonAn = m.MaMonAn ORDER BY m.MaLoai, m.TenMonAn");
        else
            menu = Db.Query("SELECT m.MaMonAn, m.TenMonAn, m.DonGiaBan, m.SoLuongTon, m.MaLoai FROM dbo.MON_AN m ORDER BY m.MaLoai, m.TenMonAn");
        // đồng bộ tồn kho cho các dòng trong giỏ
        foreach (var l in cart.ToList())
        {
            var r = menu.Select("MaMonAn='" + l.Ma + "'").FirstOrDefault();
            if (r == null) { cart.Remove(l); continue; }
            l.Ton = Convert.ToInt32(r["SoLuongTon"]);
            if (l.Ton <= 0) cart.Remove(l); else if (l.SL > l.Ton) l.SL = l.Ton;
        }
        BuildCards(); RefreshCart();
    }

    bool Match(string maLoai) => filter switch
    {
        "PIZZA" => maLoai.StartsWith("PIZZA"),
        "MI" => maLoai.StartsWith("MIY"),
        "KV" => maLoai.StartsWith("KHAIVI"),
        "SALAD" => maLoai.StartsWith("SALAD"),
        "NUOC" => maLoai.StartsWith("THUCUONG"),
        _ => true
    };

    void BuildCards()
    {
        string q = txtSearch.Text.Trim().ToLower();
        flow.SuspendLayout();
        foreach (Control c in flow.Controls.Cast<Control>().ToList()) { flow.Controls.Remove(c); c.Dispose(); }
        foreach (DataRow r in menu.Rows)
        {
            string ma = (string)r["MaLoai"], ten = (string)r["TenMonAn"];
            if (!Match(ma)) continue;
            if (q.Length > 0 && !ten.ToLower().Contains(q)) continue;
            var card = new MenuCard { Ma = (string)r["MaMonAn"], Ten = ten, MaLoai = ma, Gia = Fmt.D(r["DonGiaBan"]), Ton = Convert.ToInt32(r["SoLuongTon"]) };
            card.InCart = cart.FirstOrDefault(x => x.Ma == card.Ma)?.SL ?? 0;
            card.Click += (s, e) => AddToCart(card);
            flow.Controls.Add(card);
        }
        flow.ResumeLayout();
    }

    void UpdateChips()
    {
        foreach (var (k, b) in chipBtns) b.SetActive(k == filter);
    }

    // ---------- Giỏ hàng ----------
    void AddToCart(MenuCard c)
    {
        if (!c.Available) { MainForm.Toast($"{c.Ten} đã hết món.", false); return; }
        var l = cart.FirstOrDefault(x => x.Ma == c.Ma);
        if (l == null) cart.Add(new Line { Ma = c.Ma, Ten = c.Ten, Gia = c.Gia, SL = 1, Ton = c.Ton });
        else if (l.SL < l.Ton) l.SL++;
        else MainForm.Toast($"Chỉ còn {c.Ton} phần {c.Ten}.", false);
        RefreshCart();
    }

    Line Sel() => grid.CurrentRow != null && grid.CurrentRow.Index < cart.Count ? cart[grid.CurrentRow.Index] : null;

    void Change(int d)
    {
        var l = Sel(); if (l == null) return;
        int idx = grid.CurrentRow.Index;
        if (d > 0 && l.SL >= l.Ton) { MainForm.Toast($"Chỉ còn {l.Ton} phần {l.Ten}.", false); return; }
        l.SL += d;
        if (l.SL <= 0) cart.Remove(l);
        RefreshCart(idx);
    }

    void RefreshCart(int keep = -1)
    {
        grid.Rows.Clear();
        foreach (var l in cart) grid.Rows.Add(l.Ten, l.SL, Fmt.Num(l.Gia), Fmt.Num(l.Gia * l.SL));
        if (keep >= 0 && grid.Rows.Count > 0) grid.CurrentCell = grid.Rows[Math.Min(keep, grid.Rows.Count - 1)].Cells[0];
        decimal sub = cart.Sum(l => l.Gia * l.SL);
        foreach (var mc in flow.Controls.OfType<MenuCard>())
        {
            mc.InCart = cart.FirstOrDefault(x => x.Ma == mc.Ma)?.SL ?? 0;
            mc.Invalidate();
        }
        decimal vat = Math.Round(sub * VAT, 0, MidpointRounding.AwayFromZero);
        lblSub.Text = Fmt.Money(sub); lblVat.Text = Fmt.Money(vat); lblTotal.Text = Fmt.Money(sub + vat);
        UpdateChange();
    }

    decimal Total()
    {
        decimal sub = cart.Sum(l => l.Gia * l.SL);
        return sub + Math.Round(sub * VAT, 0, MidpointRounding.AwayFromZero);
    }

    void UpdateChange()
    {
        decimal given = Fmt.ParseMoney(txtGiven.Text), t = Total();
        if (txtGiven.Text.Length == 0) { lblChange.Text = ""; return; }
        if (given >= t) { lblChange.Text = "Tiền thừa trả khách: " + Fmt.Money(given - t); lblChange.ForeColor = Theme.Green; }
        else { lblChange.Text = "Còn thiếu: " + Fmt.Money(t - given); lblChange.ForeColor = Theme.Red; }
    }

    void UpdateMethod()
    {
        btnCash.SetActive(method == "Tiền mặt"); btnBank.SetActive(method == "Chuyển khoản"); btnDebt.SetActive(method == "Công nợ đối tác");
        pnlCash.Visible = method == "Tiền mặt"; pnlDebt.Visible = method == "Công nợ đối tác";
    }

    // ---------- Thanh toán ----------
    void Pay()
    {
        if (cart.Count == 0) { MainForm.Toast("Giỏ hàng đang trống.", false); return; }
        if (string.IsNullOrEmpty(Session.MaCa)) { MainForm.Toast("Bạn chưa mở ca. Bấm 'Mở ca' ở góc trên bên phải.", false); return; }
        string partner = null;
        if (method == "Công nợ đối tác")
        {
            if (cboPartner.SelectedValue == null) { MainForm.Toast("Hãy chọn khách hàng/đối tác ghi công nợ.", false); return; }
            partner = cboPartner.SelectedValue.ToString();
        }
        decimal total = Total();
        if (method == "Tiền mặt" && txtGiven.Text.Length > 0 && Fmt.ParseMoney(txtGiven.Text) < total)
        { MainForm.Toast("Tiền khách đưa chưa đủ.", false); return; }

        var tvp = new DataTable();
        tvp.Columns.Add("MaMonAn", typeof(string)); tvp.Columns.Add("SoLuong", typeof(int));
        foreach (var l in cart) tvp.Rows.Add(l.Ma, l.SL);
        try
        {
            btnPay.Enabled = false;
            string ma = Db.BanHang(Session.MaNV, Session.MaCa, method, partner, tvp);
            cart.Clear(); txtGiven.Clear();
            LoadMenu();
            MainForm.Toast("Đã lập hóa đơn " + ma);
            Receipts.ShowInvoice(FindForm(), ma);
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); LoadMenu(); }
        finally { btnPay.Enabled = true; }
    }
}
