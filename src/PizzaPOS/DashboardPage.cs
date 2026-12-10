using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

public class DashboardPage : PageBase
{
    public override string Title => "Tổng quan";
    public override string Subtitle => "Doanh thu, công nợ và cảnh báo tồn kho theo kỳ đã chọn";

    readonly DateTimePicker dtTu = new(), dtDen = new();
    readonly KpiCard kRev = new(), kInv = new(), kDebt = new(), kLow = new(), kNl = new();
    readonly BarChart bar = new();
    readonly DonutChart donut = new();
    readonly DataGridView gTop = new(), gDebt = new(), gLow = new();
    bool first = true;

    const string Ok = "TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy')";

    public DashboardPage()
    {
        // thanh lọc
        var filter = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.Bg };
        var l1 = Theme.Lbl("Từ ngày", Theme.Small, Theme.Muted); l1.Left = 0; l1.Top = 17;
        dtTu.Format = DateTimePickerFormat.Short; dtTu.Left = 62; dtTu.Top = 12; dtTu.Width = 130;
        var l2 = Theme.Lbl("Đến ngày", Theme.Small, Theme.Muted); l2.Left = 212; l2.Top = 17;
        dtDen.Format = DateTimePickerFormat.Short; dtDen.Left = 282; dtDen.Top = 12; dtDen.Width = 130;
        var go = new PillButton { Text = "Xem báo cáo", Left = 432, Top = 6, Width = 150, Height = 40, Backdrop = Theme.Bg };
        go.Click += (s, e) => Reload();
        filter.Controls.AddRange(new Control[] { l1, dtTu, l2, dtDen, go });

        // KPI
        kRev.Title = "Doanh thu (chưa VAT)"; kRev.Icon = "money";
        kInv.Title = "Số hóa đơn"; kInv.Icon = "inv"; kInv.Accent = Theme.Blue; kInv.Tint = Color.FromArgb(226, 236, 250);
        kDebt.Title = "Công nợ phải thu (TK 131)"; kDebt.Icon = "debt"; kDebt.Accent = Color.FromArgb(176, 118, 0); kDebt.Tint = Theme.GoldTint;
        kLow.Title = "Món sắp hết (≤ 30)"; kLow.Icon = "alert"; kLow.Accent = Theme.Red; kLow.Tint = Theme.RedTint;
        kNl.Title = "Nguyên liệu cần nhập"; kNl.Icon = "box"; kNl.Accent = Color.FromArgb(120, 80, 170); kNl.Tint = Color.FromArgb(240, 232, 250);
        bool hasNl = Db.HasObject("dbo.NGUYEN_LIEU");
        int nK = hasNl ? 5 : 4;
        var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 124, ColumnCount = nK, RowCount = 1, BackColor = Theme.Bg };
        for (int i = 0; i < nK; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / nK));
        var kList = hasNl ? new[] { kRev, kInv, kDebt, kLow, kNl } : new[] { kRev, kInv, kDebt, kLow };
        for (int i = 0; i < nK; i++)
        {
            var k = kList[i];
            k.Dock = DockStyle.Fill; k.Margin = new Padding(i == 0 ? 0 : 7, 4, i == nK - 1 ? 0 : 7, 8);
            kpis.Controls.Add(k, i, 0);
        }

        // biểu đồ
        var mid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Theme.Bg };
        mid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        mid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        mid.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        mid.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

        var c1 = Card("Doanh thu theo ngày", bar); c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, 7, 8);
        var c2 = Card("Cơ cấu doanh thu theo nhóm món", donut); c2.Dock = DockStyle.Fill; c2.Margin = new Padding(7, 0, 0, 8);
        mid.Controls.Add(c1, 0, 0); mid.Controls.Add(c2, 1, 0);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Theme.Bg };
        for (int i = 0; i < 3; i++) bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        foreach (var g in new[] { gTop, gDebt, gLow }) Theme.StyleGrid(g);
        var b1 = Card("Top món bán chạy", gTop); b1.Dock = DockStyle.Fill; b1.Margin = new Padding(0, 0, 7, 0);
        var b2 = Card("Công nợ cao nhất", gDebt); b2.Dock = DockStyle.Fill; b2.Margin = new Padding(7, 0, 7, 0);
        var b3 = Card("Cảnh báo tồn kho (món & nguyên liệu)", gLow); b3.Dock = DockStyle.Fill; b3.Margin = new Padding(7, 0, 0, 0);
        bottom.Controls.Add(b1, 0, 0); bottom.Controls.Add(b2, 1, 0); bottom.Controls.Add(b3, 2, 0);
        mid.Controls.Add(bottom, 0, 1); mid.SetColumnSpan(bottom, 2);

        Controls.Add(mid); Controls.Add(kpis); Controls.Add(filter);
        mid.BringToFront();
    }

    public override void OnShow()
    {
        if (first)
        {
            first = false;
            var r = Db.Query("SELECT MIN(CAST(NgayLap AS date)) a, MAX(CAST(NgayLap AS date)) b FROM dbo.HOA_DON").Rows[0];
            DateTime a = r["a"] == DBNull.Value ? DateTime.Today.AddDays(-30) : (DateTime)r["a"];
            DateTime b = r["b"] == DBNull.Value ? DateTime.Today : (DateTime)r["b"];
            dtTu.Value = a; dtDen.Value = b > DateTime.Today ? b : DateTime.Today;
        }
        Reload();
    }

    void Reload()
    {
        var tu = ("@tu", (object)dtTu.Value.Date);
        var den = ("@den", (object)dtDen.Value.Date);
        string rng = " AND NgayLap >= @tu AND NgayLap < DATEADD(DAY,1,@den)";

        // KPI
        var k = Db.Query($"SELECT ISNULL(SUM(TongTienHang),0) DoanhThu, COUNT(*) SoHD, ISNULL(SUM(TienThue),0) Thue FROM dbo.vw_HoaDonTong WHERE {Ok}{rng}", tu, den).Rows[0];
        kRev.Set(Fmt.Money(Fmt.D(k["DoanhThu"])), "VAT đầu ra: " + Fmt.Money(Fmt.D(k["Thue"])));
        int n = Convert.ToInt32(k["SoHD"]);
        decimal avg = n == 0 ? 0 : Fmt.D(k["DoanhThu"]) / n;
        kInv.Set(n.ToString(), "Trung bình " + Fmt.Money(Math.Round(avg)) + "/đơn");
        decimal debt = Fmt.D(Db.Scalar("SELECT ISNULL(SUM(DuNoCuoiKy),0) FROM dbo.vw_TongHopCongNo_1311"));
        int partners = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.vw_TongHopCongNo_1311 WHERE DuNoCuoiKy>0"));
        kDebt.Set(Fmt.Money(debt), partners + " đối tác còn nợ");
        int low = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.MON_AN WHERE SoLuongTon<=30"));
        kLow.Set(low.ToString(), low == 0 ? "Tồn kho ổn định" : "Cần nhập thêm hàng");

        // doanh thu theo ngày (lấp ngày trống = 0)
        var byDay = Db.Query($"SELECT CAST(NgayLap AS date) Ngay, SUM(TongTienHang) DT FROM dbo.vw_HoaDonTong WHERE {Ok}{rng} GROUP BY CAST(NgayLap AS date)", tu, den);
        var map = byDay.Rows.Cast<DataRow>().ToDictionary(r => ((DateTime)r["Ngay"]).Date, r => Fmt.D(r["DT"]));
        var labels = new List<string>(); var vals = new List<decimal>();
        for (var d = dtTu.Value.Date; d <= dtDen.Value.Date && labels.Count < 400; d = d.AddDays(1))
        {
            labels.Add(d.ToString("dd/MM")); vals.Add(map.TryGetValue(d, out var v) ? v : 0m);
        }
        bar.SetData(labels.ToArray(), vals.ToArray());

        // cơ cấu theo nhóm
        var grp = Db.Query(
            "SELECT l.TenLoai, SUM(ct.SoLuong*ct.DonGia) DT FROM dbo.CHI_TIET_HOA_DON ct " +
            "JOIN dbo.HOA_DON h ON h.MaHoaDon=ct.MaHoaDon JOIN dbo.MON_AN m ON m.MaMonAn=ct.MaMonAn " +
            "JOIN dbo.LOAI_MON_AN l ON l.MaLoai=m.MaLoai " +
            "WHERE h.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') AND h.NgayLap>=@tu AND h.NgayLap<DATEADD(DAY,1,@den) " +
            "GROUP BY l.TenLoai ORDER BY 2 DESC", tu, den);
        donut.SetData(grp.Rows.Cast<DataRow>().Select(r => ((string)r["TenLoai"], Fmt.D(r["DT"]))));

        // bảng
        gTop.DataSource = Db.Query(
            "SELECT TOP 6 m.TenMonAn, SUM(ct.SoLuong) SoLuong, SUM(ct.SoLuong*ct.DonGia) DoanhThu FROM dbo.CHI_TIET_HOA_DON ct " +
            "JOIN dbo.HOA_DON h ON h.MaHoaDon=ct.MaHoaDon JOIN dbo.MON_AN m ON m.MaMonAn=ct.MaMonAn " +
            "WHERE h.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') AND h.NgayLap>=@tu AND h.NgayLap<DATEADD(DAY,1,@den) " +
            "GROUP BY m.TenMonAn ORDER BY SUM(ct.SoLuong*ct.DonGia) DESC", tu, den);
        Theme.Headers(gTop, ("TenMonAn", "Món"), ("SoLuong", "SL"), ("DoanhThu", "Doanh thu"));
        Theme.Money(gTop, "DoanhThu");
        if (gTop.Columns.Contains("SoLuong")) gTop.Columns["SoLuong"].FillWeight = 30;

        gDebt.DataSource = Db.Query("SELECT TOP 6 TenDoiTac, DuNoCuoiKy FROM dbo.vw_TongHopCongNo_1311 WHERE DuNoCuoiKy>0 ORDER BY DuNoCuoiKy DESC");
        Theme.Headers(gDebt, ("TenDoiTac", "Đối tác / Khách hàng"), ("DuNoCuoiKy", "Dư nợ"));
        Theme.Money(gDebt, "DuNoCuoiKy");

        if (Db.HasObject("dbo.NGUYEN_LIEU"))
        {
            var nl = Db.Query("SELECT COUNT(CASE WHEN SoLuongTon<=TonToiThieu THEN 1 END) Can, ISNULL(SUM(SoLuongTon*GiaVon),0) GiaTri FROM dbo.NGUYEN_LIEU").Rows[0];
            int can = Convert.ToInt32(nl["Can"]);
            kNl.Set(can.ToString(), "Giá trị tồn NVL: " + Fmt.Money(Fmt.D(nl["GiaTri"])));
            gLow.DataSource = Db.Query(
                "SELECT TOP 8 Loai, Ten, Con FROM (" +
                "SELECT N'Món' AS Loai, TenMonAn AS Ten, CAST(SoLuongTon AS DECIMAL(18,3)) AS Con, CAST(SoLuongTon AS DECIMAL(18,3)) AS Xep FROM dbo.MON_AN WHERE SoLuongTon<=30 " +
                "UNION ALL SELECT N'NVL', TenNL, SoLuongTon, SoLuongTon / NULLIF(TonToiThieu,0) * 30 FROM dbo.NGUYEN_LIEU WHERE SoLuongTon<=TonToiThieu) x ORDER BY Xep");
            Theme.Headers(gLow, ("Loai", "Loại"), ("Ten", "Tên"), ("Con", "Còn"));
            Theme.Qty(gLow, "Con");
            if (gLow.Columns.Contains("Loai")) gLow.Columns["Loai"].FillWeight = 40;
            if (gLow.Columns.Contains("Con")) gLow.Columns["Con"].FillWeight = 40;
        }
        else
        {
            gLow.DataSource = Db.Query("SELECT TOP 6 TenMonAn, SoLuongTon FROM dbo.MON_AN WHERE SoLuongTon<=30 ORDER BY SoLuongTon");
            Theme.Headers(gLow, ("TenMonAn", "Món"), ("SoLuongTon", "Còn"));
            if (gLow.Columns.Contains("SoLuongTon")) gLow.Columns["SoLuongTon"].FillWeight = 30;
        }
    }
}
