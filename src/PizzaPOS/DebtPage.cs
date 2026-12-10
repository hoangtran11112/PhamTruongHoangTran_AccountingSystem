using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

public class DebtPage : PageBase
{
    public override string Title => "Công nợ & Phiếu thu";
    public override string Subtitle => "Theo dõi dư nợ TK 131 từng đối tác, lập phiếu thu – chặn thu vượt số nợ";

    readonly KpiCard kTotal = new(), kCount = new(), kPaid = new();
    readonly DataGridView gDebt = new(), gPT = new();
    readonly Label lblPartner = new(), lblBalance = new(), lblWarn = new();
    readonly TextBox txtAmount = new() { Font = new Font("Segoe UI", 13f) };
    readonly ComboBox cboMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
    readonly PillButton btnAll = new(), btnSave = new();
    decimal balance;
    string maDT;

    public DebtPage()
    {
        kTotal.Title = "Tổng phải thu (TK 131)"; kTotal.Icon = "debt"; kTotal.Accent = Color.FromArgb(176, 118, 0); kTotal.Tint = Theme.GoldTint;
        kCount.Title = "Đối tác còn nợ"; kCount.Icon = "users"; kCount.Accent = Theme.Blue; kCount.Tint = Color.FromArgb(226, 236, 250);
        kPaid.Title = "Tổng đã thu hồi"; kPaid.Icon = "check";
        var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 124, ColumnCount = 3, BackColor = Theme.Bg };
        for (int i = 0; i < 3; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        var ks = new[] { kTotal, kCount, kPaid };
        for (int i = 0; i < 3; i++) { ks[i].Dock = DockStyle.Fill; ks[i].Margin = new Padding(i == 0 ? 0 : 7, 4, i == 2 ? 0 : 7, 8); kpis.Controls.Add(ks[i], i, 0); }

        Theme.StyleGrid(gDebt); Theme.StyleGrid(gPT);
        gDebt.SelectionChanged += (s, e) => PickPartner();

        // form lập phiếu thu
        var form = new RoundPanel { Dock = DockStyle.Right, Width = 410, Padding = new Padding(20) };
        var t = Theme.Lbl("Lập phiếu thu", Theme.H2, Theme.Ink); t.Left = 20; t.Top = 16;
        var l1 = Theme.Lbl("Đối tác / Khách hàng", Theme.Small, Theme.Muted); l1.Left = 20; l1.Top = 62;
        lblPartner.Font = Theme.H2; lblPartner.ForeColor = Theme.Green; lblPartner.SetBounds(20, 84, 370, 30); lblPartner.BackColor = Color.White;
        var l2 = Theme.Lbl("Số dư nợ hiện tại", Theme.Small, Theme.Muted); l2.Left = 20; l2.Top = 124;
        lblBalance.Font = new Font("Segoe UI Semibold", 18f); lblBalance.ForeColor = Theme.Ink; lblBalance.SetBounds(20, 146, 370, 38); lblBalance.BackColor = Color.White;
        var l3 = Theme.Lbl("Số tiền thu (VND)", Theme.Small, Theme.Muted); l3.Left = 20; l3.Top = 200;
        txtAmount.SetBounds(20, 224, 250, 32);
        txtAmount.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        txtAmount.TextChanged += (s, e) => Validate_();
        btnAll.Text = "Thu hết"; btnAll.SetBounds(282, 222, 108, 36); btnAll.Outline = true;
        btnAll.Click += (s, e) => txtAmount.Text = ((long)balance).ToString();
        lblWarn.SetBounds(20, 262, 370, 24); lblWarn.Font = Theme.Small; lblWarn.ForeColor = Theme.Red; lblWarn.BackColor = Color.White;
        var l4 = Theme.Lbl("Hình thức thu", Theme.Small, Theme.Muted); l4.Left = 20; l4.Top = 296;
        cboMethod.Items.AddRange(new object[] { "Chuyển khoản", "Tiền mặt" }); cboMethod.SelectedIndex = 0; cboMethod.SetBounds(20, 320, 370, 30);
        var note = Theme.Lbl("Định khoản tự động: Nợ TK 111 / 112 – Có TK 131 (chi tiết đối tác).", Theme.Small, Theme.Muted); note.Left = 20; note.Top = 366;
        btnSave.Text = "LẬP PHIẾU THU"; btnSave.SetBounds(20, 400, 370, 52); btnSave.Radius = 14;
        btnSave.Click += (s, e) => Save();
        form.Controls.AddRange(new Control[] { t, l1, lblPartner, l2, lblBalance, l3, txtAmount, btnAll, lblWarn, l4, cboMethod, note, btnSave });

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Theme.Bg, Padding = new Padding(0, 0, 14, 0) };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 52)); split.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        var c1 = Card("Dư nợ theo đối tác", gDebt); c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, 0, 7);
        var c2 = Card("Lịch sử phiếu thu", gPT); c2.Dock = DockStyle.Fill; c2.Margin = new Padding(0, 7, 0, 0);
        split.Controls.Add(c1, 0, 0); split.Controls.Add(c2, 0, 1);

        Controls.Add(split); Controls.Add(form); Controls.Add(kpis);
        split.BringToFront();
        btnSave.Enabled = Session.CanDebt;
    }

    public override void OnShow() => Reload();

    void Reload()
    {
        string keep = maDT;
        var dt = Db.Query("SELECT MaDoiTac, TenDoiTac, DienThoai, TietKhoanCongNo, DuNoDauKy, PhatSinhNo, PhatSinhCo, DuNoCuoiKy FROM dbo.vw_TongHopCongNo_1311 ORDER BY DuNoCuoiKy DESC");
        gDebt.DataSource = dt;
        Theme.Headers(gDebt, ("MaDoiTac", "Mã"), ("TenDoiTac", "Đối tác / Khách hàng"), ("DienThoai", "Điện thoại"), ("TietKhoanCongNo", "Tiết khoản"),
            ("DuNoDauKy", "Dư đầu kỳ"), ("PhatSinhNo", "PS Nợ"), ("PhatSinhCo", "PS Có"), ("DuNoCuoiKy", "Dư nợ hiện tại"));
        Theme.Money(gDebt, "DuNoDauKy", "PhatSinhNo", "PhatSinhCo", "DuNoCuoiKy");
        if (gDebt.Columns.Contains("TenDoiTac")) gDebt.Columns["TenDoiTac"].FillWeight = 190;
        if (gDebt.Columns.Contains("MaDoiTac")) gDebt.Columns["MaDoiTac"].FillWeight = 70;

        decimal total = dt.Rows.Cast<DataRow>().Sum(r => Fmt.D(r["DuNoCuoiKy"]));
        int cnt = dt.Rows.Cast<DataRow>().Count(r => Fmt.D(r["DuNoCuoiKy"]) > 0);
        kTotal.Set(Fmt.Money(total), "Công nợ chưa thu hồi");
        kCount.Set(cnt.ToString(), "trên tổng " + dt.Rows.Count + " đối tác");
        kPaid.Set(Fmt.Money(Fmt.D(Db.Scalar("SELECT ISNULL(SUM(SoTienThu),0) FROM dbo.PHIEU_THU"))), "Tổng số tiền các phiếu thu");

        gPT.DataSource = Db.Query(
            "SELECT TOP 200 p.MaPhieuThu, p.NgayThu, ISNULL(d.TenDoiTac,N'-') TenDoiTac, p.HinhThuc, p.SoTienThu, nv.TenNhanVien " +
            "FROM dbo.PHIEU_THU p LEFT JOIN dbo.KHACHHANG_DOITAC d ON d.MaDoiTac=p.MaDoiTac JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien=p.MaNhanVien ORDER BY p.NgayThu DESC");
        Theme.Headers(gPT, ("MaPhieuThu", "Số phiếu"), ("NgayThu", "Ngày thu"), ("TenDoiTac", "Đối tác"), ("HinhThuc", "Hình thức"), ("SoTienThu", "Số tiền"), ("TenNhanVien", "Người lập"));
        Theme.Money(gPT, "SoTienThu"); Theme.Dates(gPT, "dd/MM/yyyy HH:mm", "NgayThu");

        if (keep != null)
            foreach (DataGridViewRow r in gDebt.Rows)
                if (Convert.ToString(r.Cells["MaDoiTac"].Value) == keep) { gDebt.CurrentCell = r.Cells[1]; break; }
        PickPartner();
    }

    void PickPartner()
    {
        if (gDebt.CurrentRow == null) return;
        maDT = Convert.ToString(gDebt.CurrentRow.Cells["MaDoiTac"].Value);
        lblPartner.Text = Convert.ToString(gDebt.CurrentRow.Cells["TenDoiTac"].Value);
        balance = Fmt.D(gDebt.CurrentRow.Cells["DuNoCuoiKy"].Value);
        lblBalance.Text = Fmt.Money(balance);
        Validate_();
    }

    void Validate_()
    {
        decimal a = Fmt.ParseMoney(txtAmount.Text);
        if (a > balance) { lblWarn.Text = "⚠ Số tiền thu vượt quá số dư nợ hiện tại!"; btnSave.Enabled = false; }
        else { lblWarn.Text = ""; btnSave.Enabled = Session.CanDebt && a > 0; }
    }

    void Save()
    {
        decimal a = Fmt.ParseMoney(txtAmount.Text);
        if (maDT == null || a <= 0) return;
        if (!Dialogs.Confirm($"Lập phiếu thu {Fmt.Money(a)} từ {lblPartner.Text} ({cboMethod.Text})?")) return;
        try
        {
            string ma = Db.ProcOut("dbo.sp_LapPhieuThu", "@MaPhieuThu", 15,
                ("@MaNhanVien", Session.MaNV), ("@MaDoiTac", maDT), ("@SoTienThu", a), ("@HinhThuc", cboMethod.Text));
            MainForm.Toast("Đã lập phiếu thu " + ma);
            txtAmount.Clear();
            Reload();
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}
