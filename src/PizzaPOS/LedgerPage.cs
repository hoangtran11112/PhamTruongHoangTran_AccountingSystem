using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
namespace PizzaPOS;

public class LedgerPage : PageBase
{
    public override string Title => "Sổ sách kế toán";
    public override string Subtitle => "Sổ Nhật ký chung · Nhật ký bán hàng · Sổ chi tiết TK 131 · Bảng cân đối số phát sinh";

    readonly DateTimePicker dtTu = new(), dtDen = new();
    readonly ComboBox cboPartner = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
    readonly DataGridView grid = new();
    readonly KpiCard k1 = new(), k2 = new(), k3 = new(), k4 = new();
    readonly TableLayoutPanel kpis = new() { Dock = DockStyle.Top, Height = 0, ColumnCount = 4, BackColor = Theme.Bg, Visible = false };
    readonly List<PillButton> tabs = new();
    int tab;
    bool first = true;
    readonly Label lblTotal = new();

    public LedgerPage()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Bg };
        string[] names = { "Nhật ký chung", "Nhật ký bán hàng", "Sổ chi tiết TK 131", "Cân đối phát sinh" };
        int x = 0;
        for (int i = 0; i < names.Length; i++)
        {
            var b = new PillButton { Text = names[i], Left = x, Top = 8, Width = 170, Height = 40, Radius = 20, Backdrop = Theme.Bg };
            int idx = i;
            b.Click += (s, e) => { tab = idx; UpdateTabs(); Reload(); };
            bar.Controls.Add(b); tabs.Add(b); x += 178;
        }
        var filter = new RoundPanel { Dock = DockStyle.Top, Height = 62, Padding = new Padding(16, 10, 16, 10), Radius = 14 };
        var l1 = Theme.Lbl("Từ ngày", Theme.Small, Theme.Muted); l1.Left = 16; l1.Top = 22;
        dtTu.Format = DateTimePickerFormat.Short; dtTu.SetBounds(76, 18, 120, 28);
        var l2 = Theme.Lbl("Đến ngày", Theme.Small, Theme.Muted); l2.Left = 212; l2.Top = 22;
        dtDen.Format = DateTimePickerFormat.Short; dtDen.SetBounds(282, 18, 120, 28);
        cboPartner.Left = 420; cboPartner.Top = 18;
        var go = new PillButton { Text = "Xem sổ", Left = 696, Top = 10, Width = 110, Height = 40 };
        go.Click += (s, e) => Reload();
        var ex = new PillButton { Text = "Lưu sổ Excel", Left = 818, Top = 10, Width = 170, Height = 40, Outline = true };
        ex.Click += (s, e) => LuuSoExcel();
        var btnInSo = new PillButton
        {
            Text = "In sổ",
            Left = 1000,
            Top = 10,
            Width = 110,
            Height = 40,
            Outline = true
        };

        btnInSo.Click += (_, _) =>
        {
            try
            {
                InSoRdlc();
            }
            catch (Exception ex)
            {
                Dialogs.Error(ex.ToString());
            }
        };

        filter.Controls.Add(btnInSo);
        filter.Controls.AddRange(new Control[] { l1, dtTu, l2, dtDen, cboPartner, go, ex });

        k1.Title = "Dư đầu kỳ"; k1.Icon = "book"; k2.Title = "Phát sinh Nợ"; k2.Icon = "up"; k2.Accent = Theme.Blue; k2.Tint = Color.FromArgb(226, 236, 250);
        k3.Title = "Phát sinh Có"; k3.Icon = "down"; k3.Accent = Color.FromArgb(176, 118, 0); k3.Tint = Theme.GoldTint;
        k4.Title = "Dư cuối kỳ"; k4.Icon = "flag"; k4.Accent = Theme.Red; k4.Tint = Theme.RedTint;
        for (int i = 0; i < 4; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        var ks = new[] { k1, k2, k3, k4 };
        for (int i = 0; i < 4; i++) { ks[i].Dock = DockStyle.Fill; ks[i].Margin = new Padding(i == 0 ? 0 : 6, 8, i == 3 ? 0 : 6, 4); kpis.Controls.Add(ks[i], i, 0); }

        Theme.StyleGrid(grid);
        lblTotal.Dock = DockStyle.Bottom; lblTotal.Height = 28; lblTotal.Font = Theme.Bold; lblTotal.ForeColor = Theme.Green; lblTotal.TextAlign = ContentAlignment.MiddleRight; lblTotal.BackColor = Color.White;
        var holder = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        holder.Controls.Add(grid); holder.Controls.Add(lblTotal); grid.Dock = DockStyle.Fill; grid.BringToFront();
        var card = Card("", holder); card.Dock = DockStyle.Fill; card.Margin = new Padding(0, 8, 0, 0);

        Controls.Add(card); Controls.Add(kpis); Controls.Add(filter); Controls.Add(bar);
        card.BringToFront();
        UpdateTabs();
    }

    void UpdateTabs()
    {
        for (int i = 0; i < tabs.Count; i++) tabs[i].SetActive(i == tab);
        cboPartner.Visible = tab == 2;
        kpis.Visible = tab == 2; kpis.Height = tab == 2 ? 124 : 0;
    }

    public override void OnShow()
    {
        if (first)
        {
            first = false;
            var r = Db.Query("SELECT MIN(NgayDK) a FROM dbo.SO_DU_DAU").Rows[0];
            dtTu.Value = r["a"] == DBNull.Value ? new DateTime(2026, 9, 28) : (DateTime)r["a"];
            var m = Db.Query("SELECT MAX(NgayCT) b FROM dbo.CHUNG_TU").Rows[0];
            DateTime b = m["b"] == DBNull.Value ? DateTime.Today : ((DateTime)m["b"]).Date;
            dtDen.Value = b > DateTime.Today ? b : DateTime.Today;
            var p = Db.Query("SELECT MaDoiTac, TenDoiTac FROM dbo.KHACHHANG_DOITAC ORDER BY TenDoiTac");
            cboPartner.DataSource = p; cboPartner.DisplayMember = "TenDoiTac"; cboPartner.ValueMember = "MaDoiTac";
        }
        Reload();
    }

    void Reload()
    {
        var tu = ("@tu", (object)dtTu.Value.Date);
        var den = ("@den", (object)dtDen.Value.Date);
        string rng = "NgayCT >= @tu AND NgayCT < DATEADD(DAY,1,@den)";
        lblTotal.Text = "";
        try
        {
            switch (tab)
            {
                case 0:
                    grid.DataSource = Db.Query($"SELECT NgayCT, MaCT, LoaiChungTu, DienGiai, TKNo, TKCo, SoTien FROM dbo.vw_SoNhatKyChung WHERE {rng} ORDER BY NgayCT, MaBT", tu, den);
                    Theme.Headers(grid, ("NgayCT", "Ngày CT"), ("MaCT", "Số CT"), ("LoaiChungTu", "Loại chứng từ"), ("DienGiai", "Diễn giải"), ("TKNo", "TK Nợ"), ("TKCo", "TK Có"), ("SoTien", "Số tiền"));
                    Theme.Money(grid, "SoTien"); Theme.Dates(grid, "dd/MM/yyyy HH:mm", "NgayCT");
                    if (grid.Columns.Contains("DienGiai")) grid.Columns["DienGiai"].FillWeight = 260;
                    lblTotal.Text = "Tổng phát sinh: " + Fmt.Money(SumCol("SoTien")) + "   (Nợ = Có)";
                    break;
                case 1:
                    grid.DataSource = Db.Query($"SELECT NgayCT, MaCT, DienGiai, TKNo, TKCo, DoanhThu, ThueGTGT FROM dbo.vw_SoNhatKyBanHang WHERE {rng} ORDER BY NgayCT, MaBT", tu, den);
                    Theme.Headers(grid, ("NgayCT", "Ngày CT"), ("MaCT", "Số CT"), ("DienGiai", "Diễn giải"), ("TKNo", "TK Nợ"), ("TKCo", "TK Có"), ("DoanhThu", "Doanh thu (511)"), ("ThueGTGT", "Thuế GTGT (33311)"));
                    Theme.Money(grid, "DoanhThu", "ThueGTGT"); Theme.Dates(grid, "dd/MM/yyyy HH:mm", "NgayCT");
                    if (grid.Columns.Contains("DienGiai")) grid.Columns["DienGiai"].FillWeight = 260;
                    lblTotal.Text = $"Doanh thu: {Fmt.Money(SumCol("DoanhThu"))}    Thuế GTGT: {Fmt.Money(SumCol("ThueGTGT"))}";
                    break;
                case 2:
                    if (cboPartner.SelectedValue == null) return;
                    var ds = Db.QuerySet("EXEC dbo.sp_SoChiTietCongNo @dt, @tu, @den", ("@dt", cboPartner.SelectedValue.ToString()), tu, den);
                    var s = ds.Tables[0].Rows[0];
                    k1.Set(Fmt.Money(Fmt.D(s["DuDauKy"])), "Theo sổ dư đầu kỳ + phát sinh trước kỳ");
                    k2.Set(Fmt.Money(Fmt.D(s["TongPhatSinhNo"])), "Bán hàng ghi nợ");
                    k3.Set(Fmt.Money(Fmt.D(s["TongPhatSinhCo"])), "Đối tác đã thanh toán");
                    k4.Set(Fmt.Money(Fmt.D(s["DuCuoiKy"])), "Số còn phải thu");
                    grid.DataSource = ds.Tables[1];
                    Theme.Headers(grid, ("NgayCT", "Ngày CT"), ("MaCT", "Số CT"), ("DienGiai", "Diễn giải"), ("PhatSinhNo", "PS Nợ"), ("PhatSinhCo", "PS Có"), ("SoDu", "Số dư lũy kế"));
                    Theme.Money(grid, "PhatSinhNo", "PhatSinhCo", "SoDu"); Theme.Dates(grid, "dd/MM/yyyy HH:mm", "NgayCT");
                    if (grid.Columns.Contains("DienGiai")) grid.Columns["DienGiai"].FillWeight = 260;
                    break;
                default:
                    grid.DataSource = Db.Query("EXEC dbo.sp_BangCanDoiPhatSinh @tu, @den", tu, den);
                    Theme.Headers(grid, ("MaTK3", "Tiết khoản"), ("TenTK3", "Tên tài khoản"), ("DuNoDau", "Dư Nợ đầu"), ("DuCoDau", "Dư Có đầu"),
                        ("PhatSinhNo", "PS Nợ"), ("PhatSinhCo", "PS Có"), ("DuNoCuoi", "Dư Nợ cuối"), ("DuCoCuoi", "Dư Có cuối"));
                    Theme.Money(grid, "DuNoDau", "DuCoDau", "PhatSinhNo", "PhatSinhCo", "DuNoCuoi", "DuCoCuoi");
                    if (grid.Columns.Contains("TenTK3")) grid.Columns["TenTK3"].FillWeight = 220;
                    decimal n = SumCol("DuNoCuoi"), c = SumCol("DuCoCuoi");
                    lblTotal.Text = $"Tổng Dư Nợ cuối: {Fmt.Money(n)}   |   Tổng Dư Có cuối: {Fmt.Money(c)}   |   PS Nợ = {Fmt.Money(SumCol("PhatSinhNo"))}, PS Có = {Fmt.Money(SumCol("PhatSinhCo"))}";
                    break;
            }
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }

    decimal SumCol(string col) => grid.DataSource is DataTable dt ? dt.Rows.Cast<DataRow>().Sum(r => Fmt.D(r[col])) : 0;
    /// <summary>Chuẩn bị mẫu RDLC + dữ liệu + tham số của sổ đang chọn (dùng chung cho In sổ và Lưu Excel).</summary>
    (string duongDan, string tieuDe, string soMau, List<ReportParameter> thamSo, DataTable data) ChuanBiRdlc()
    {
        DateTime tuNgay = dtTu.Value.Date;
        DateTime denNgay = dtDen.Value.Date;

        if (tuNgay > denNgay)
            throw new InvalidOperationException("Từ ngày phải trước hoặc bằng Đến ngày.");

        var tu = ("@tu", (object)tuNgay);
        var den = ("@den", (object)denNgay);

        var thamSo = new List<ReportParameter>
    {
        new ReportParameter("DonVi", "The Pizza Company (dữ liệu minh họa)"),
        new ReportParameter("DiaChi", ""),
        new ReportParameter("KyBaoCao",
            $"Từ ngày {tuNgay:dd/MM/yyyy} đến ngày {denNgay:dd/MM/yyyy}"),
        new ReportParameter("NgayLap", $"Ngày lập: {DateTime.Today:dd/MM/yyyy}"),
        new ReportParameter("NguoiGhiSo", Session.TenNV ?? ""),
        new ReportParameter("KeToanTruong", ""),
        new ReportParameter("NguoiDaiDien", "")
    };

        string mau;
        string tieuDe;
        string soMau;
        string phuDe = "";
        DataTable data;

        switch (tab)
        {
            case 0:
                mau = "NhatKyChung.rdlc";
                tieuDe = "SỔ NHẬT KÝ CHUNG";
                soMau = "S03a-DN";
                data = Db.Query("EXEC dbo.sp_RPT_NhatKyChung @tu, @den", tu, den);
                break;

            case 1:
                mau = "NhatKyBanHang.rdlc";
                tieuDe = "SỔ NHẬT KÝ BÁN HÀNG";
                soMau = "S03a4-DN";
                data = Db.Query("EXEC dbo.sp_RPT_NhatKyBanHang @tu, @den", tu, den);
                break;

            case 2:
                {
                    mau = "SoTaiKhoan.rdlc";
                    tieuDe = "SỔ CHI TIẾT THANH TOÁN VỚI NGƯỜI MUA";
                    soMau = "S31-DN";

                    string maDoiTac = Convert.ToString(cboPartner.SelectedValue);
                    if (string.IsNullOrWhiteSpace(maDoiTac))
                        throw new InvalidOperationException("Hãy chọn đối tác cần in sổ.");

                    var doiTac = Db.Query(
                        "SELECT MaTK3, TenDoiTac FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @ma",
                        ("@ma", maDoiTac));

                    if (doiTac.Rows.Count != 1)
                        throw new InvalidOperationException("Không tìm thấy đối tác đã chọn.");

                    var khach = doiTac.Rows[0];
                    string tk = Convert.ToString(khach["MaTK3"]);
                    phuDe = $"Đối tác: {khach["TenDoiTac"]} · Tài khoản: {tk}";

                    var ds = Db.QuerySet(
                        "EXEC dbo.sp_RPT_SoTaiKhoan @tk, @tu, @den",
                        ("@tk", tk), tu, den);

                    if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
                        throw new InvalidOperationException("SQL chưa trả đủ dữ liệu in sổ.");

                    var tong = ds.Tables[0].Rows[0];
                    decimal dau = Fmt.D(tong["DuDau"]);
                    decimal cuoi = Fmt.D(tong["DuCuoi"]);

                    thamSo.Add(new ReportParameter("DuDauNo", Fmt.Num(Math.Max(dau, 0m))));
                    thamSo.Add(new ReportParameter("DuDauCo", Fmt.Num(Math.Max(-dau, 0m))));
                    thamSo.Add(new ReportParameter("CuoiNo", Fmt.Num(Math.Max(cuoi, 0m))));
                    thamSo.Add(new ReportParameter("CuoiCo", Fmt.Num(Math.Max(-cuoi, 0m))));

                    data = ds.Tables[1];
                    break;
                }

            case 3:
                mau = "CanDoiPhatSinh.rdlc";
                tieuDe = "BẢNG CÂN ĐỐI SỐ PHÁT SINH";
                soMau = "S06-DN";
                data = Db.Query("EXEC dbo.sp_BangCanDoiPhatSinh @tu, @den", tu, den);
                break;

            default:
                throw new InvalidOperationException("Hãy chọn sổ cần in.");
        }

        thamSo.Add(new ReportParameter("MauSo", soMau));
        thamSo.Add(new ReportParameter("TieuDe", tieuDe));
        thamSo.Add(new ReportParameter("PhuDe", phuDe));

        string duongDan = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Reports", mau);

        if (!System.IO.File.Exists(duongDan))
            throw new System.IO.FileNotFoundException(
                "Không tìm thấy mẫu báo cáo: " + duongDan);

        return (duongDan, tieuDe, soMau, thamSo, data);
    }

    void InSoRdlc()
    {
        var (duongDan, tieuDe, soMau, thamSo, data) = ChuanBiRdlc();

        using var form = new Form
        {
            Text = tieuDe,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(1100, 760),
            ShowInTaskbar = false
        };

        var bar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.Bg };
        var btnXlsx = new PillButton { Text = "Lưu sổ Excel (.xlsx)", Left = 12, Top = 7, Width = 210, Height = 40, Backdrop = Theme.Bg };
        btnXlsx.Click += (_, _) => LuuExcel(duongDan, soMau, thamSo, data);
        bar.Controls.Add(btnXlsx);

        var viewer = new ReportViewer
        {
            Dock = DockStyle.Fill,
            ProcessingMode = ProcessingMode.Local,
            ShowParameterPrompts = false
        };

        form.Controls.Add(viewer);
        form.Controls.Add(bar);
        viewer.BringToFront();
        viewer.LocalReport.ReportPath = duongDan;
        viewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", data));
        viewer.LocalReport.SetParameters(thamSo);

        viewer.SetDisplayMode(DisplayMode.PrintLayout);
        viewer.RefreshReport();
        form.ShowDialog(FindForm());
    }

    /// <summary>Lưu thẳng mẫu sổ (đúng bố cục Thông tư 99) ra file Excel, không cần mở bản xem trước.</summary>
    void LuuSoExcel()
    {
        try
        {
            var (duongDan, _, soMau, thamSo, data) = ChuanBiRdlc();
            LuuExcel(duongDan, soMau, thamSo, data);
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }

    static void LuuExcel(string duongDan, string soMau, List<ReportParameter> thamSo, DataTable data)
    {
        try
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Lưu mẫu sổ ra Excel",
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = soMau + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var rpt = new LocalReport { ReportPath = duongDan };
            rpt.DataSources.Add(new ReportDataSource("DataSet1", data));
            rpt.SetParameters(thamSo);

            byte[] bytes;
            try { bytes = rpt.Render("EXCELOPENXML"); }
            catch { bytes = rpt.Render("Excel"); }

            File.WriteAllBytes(sfd.FileName, bytes);
            MainForm.Toast("Đã lưu " + Path.GetFileName(sfd.FileName));
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true }); } catch { }
        }
        catch (Exception ex) { Dialogs.Error("Không lưu được file Excel: " + ex.Message); }
    }
}
