using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

/// <summary>Trang "Kho nguyên liệu": tồn kho NVL, định mức món ăn, nhà cung cấp, phiếu nhập kho, thẻ kho.</summary>
public class KhoPage : PageBase
{
    public override string Title => "Kho nguyên liệu";
    public override string Subtitle => "Tồn kho nguyên vật liệu · Định mức món ăn · Nhà cung cấp · Nhập kho · Thẻ kho";

    readonly List<PillButton> btns = new();
    readonly Panel host = new() { Dock = DockStyle.Fill, BackColor = Theme.Bg };
    readonly List<KhoTab> tabs = new();
    int cur;

    public KhoPage()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Bg };
        string[] names = { "Tồn kho NVL", "Định mức món ăn", "Nhà cung cấp", "Phiếu nhập kho", "Thẻ kho" };
        int x = 0;
        for (int i = 0; i < names.Length; i++)
        {
            var b = new PillButton { Text = names[i], Left = x, Top = 8, Width = 168, Height = 40, Radius = 20, Backdrop = Theme.Bg };
            int idx = i;
            b.Click += (s, e) => Select(idx);
            bar.Controls.Add(b); btns.Add(b); x += 176;
        }
        tabs.AddRange(new KhoTab[] { new TonKhoTab(), new DinhMucTab(), new NccTab(), new NhapKhoTab(), new TheKhoTab() });
        Controls.Add(host); Controls.Add(bar); host.BringToFront();
    }

    public override void OnShow()
    {
        if (!Db.HasObject("dbo.NGUYEN_LIEU") || !Db.HasObject("dbo.vw_GiaVonTheoDinhMuc"))
        {
            host.Controls.Clear();
            var l = Theme.Lbl("Chưa có bảng kho nguyên liệu trong CSDL.\r\nHãy chạy đoạn SQL \"nhà cung cấp – nguyên liệu – định mức\" rồi mở lại màn hình này.",
                Theme.H2, Theme.Muted, false);
            l.Dock = DockStyle.Fill; l.TextAlign = ContentAlignment.MiddleCenter;
            host.Controls.Add(l);
            return;
        }
        Select(cur);
    }

    void Select(int i)
    {
        cur = i;
        for (int k = 0; k < btns.Count; k++) btns[k].SetActive(k == i);
        host.Controls.Clear();
        host.Controls.Add(tabs[i]);
        try { tabs[i].Reload(); }
        catch (Exception ex) { Dialogs.Error("Không tải được dữ liệu kho: " + ex.Message); }
    }
}

public abstract class KhoTab : Panel
{
    protected KhoTab() { Dock = DockStyle.Fill; BackColor = Theme.Bg; DoubleBuffered = true; }
    public abstract void Reload();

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

    protected static (Color fg, Color bg) StatusColor(string v) => v switch
    {
        "Hết hàng" or "Ngừng hợp tác" or "Xuất bán" => (Theme.Red, Theme.RedTint),
        "Sắp hết" or "Kiểm kê" => (Color.FromArgb(160, 108, 0), Theme.GoldTint),
        "Đủ dùng" or "Đang hợp tác" or "Nhập kho" => (Theme.Green, Theme.GreenTint),
        "Hoàn kho (hủy)" => (Theme.Blue, Color.FromArgb(226, 236, 250)),
        _ => (Theme.Muted, Color.FromArgb(236, 240, 237))
    };

    protected static string Esc(string s) => (s ?? "").Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]");

    protected static void ExportCsv(DataGridView g)
    {
        DataTable dt = g.DataSource is DataView dv ? dv.ToTable() : g.DataSource as DataTable;
        if (dt == null || dt.Rows.Count == 0) { MainForm.Toast("Không có dữ liệu để xuất.", false); return; }
        using var sfd = new SaveFileDialog { Filter = "CSV (mở bằng Excel)|*.csv", FileName = "Kho_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try { Fmt.Csv(dt, sfd.FileName); MainForm.Toast("Đã xuất " + Path.GetFileName(sfd.FileName)); }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}

// =====================================================================================
//  1. TỒN KHO NGUYÊN VẬT LIỆU
// =====================================================================================
public class TonKhoTab : KhoTab
{
    readonly KpiCard k1 = new(), k2 = new(), k3 = new(), k4 = new();
    readonly TextBox txtQ = new() { Width = 220, PlaceholderText = "Tìm nguyên liệu…" };
    readonly ComboBox cboNcc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
    readonly ComboBox cboSt = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    readonly DataGridView grid = new();
    DataTable data = new();
    bool loading;

    public TonKhoTab()
    {
        k1.Title = "Số loại nguyên liệu"; k1.Icon = "box";
        k2.Title = "Giá trị tồn kho NVL"; k2.Icon = "money"; k2.Accent = Theme.Blue; k2.Tint = Color.FromArgb(226, 236, 250);
        k3.Title = "Cần nhập thêm"; k3.Icon = "alert"; k3.Accent = Theme.Red; k3.Tint = Theme.RedTint;
        k4.Title = "Nhà cung cấp"; k4.Icon = "truck"; k4.Accent = Color.FromArgb(120, 80, 170); k4.Tint = Color.FromArgb(240, 232, 250);
        var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 124, ColumnCount = 4, BackColor = Theme.Bg };
        var ks = new[] { k1, k2, k3, k4 };
        for (int i = 0; i < 4; i++)
        {
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            ks[i].Dock = DockStyle.Fill; ks[i].Margin = new Padding(i == 0 ? 0 : 7, 4, i == 3 ? 0 : 7, 8); kpis.Controls.Add(ks[i], i, 0);
        }

        var bar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Theme.Bg };
        txtQ.Left = 0; txtQ.Top = 14; txtQ.TextChanged += (s, e) => Apply();
        cboNcc.Left = 232; cboNcc.Top = 12; cboNcc.SelectedIndexChanged += (s, e) => Apply();
        cboSt.Items.AddRange(new object[] { "Tất cả tình trạng", "Hết hàng", "Sắp hết", "Đủ dùng" }); cboSt.SelectedIndex = 0;
        cboSt.Left = 474; cboSt.Top = 12; cboSt.SelectedIndexChanged += (s, e) => Apply();
        bar.Controls.AddRange(new Control[] { txtQ, cboNcc, cboSt });
        int x = 650;
        var write = Session.CanInventoryWrite;
        PillButton B(string t, int w, bool outline, Action a)
        {
            var b = new PillButton { Text = t, Left = x, Top = 8, Width = w, Height = 40, Outline = outline, Backdrop = Theme.Bg };
            b.Click += (s, e) => a(); bar.Controls.Add(b); x += w + 8; return b;
        }
        if (write)
        {
            B("+ Thêm NVL", 120, false, () => { if (NlDialog.Edit(FindForm(), null)) Reload(); });
            B("Sửa", 80, true, () => { var m = Cur(); if (m != null && NlDialog.Edit(FindForm(), m)) Reload(); });
            B("Nhập kho", 110, true, () => { var m = Cur(); using var d = new NhapKhoDialog(null, m); if (d.ShowDialog(FindForm()) == DialogResult.OK) Reload(); });
            B("Kiểm kê", 100, true, KiemKe);
        }
        B("Xuất CSV", 100, true, () => ExportCsv(grid));

        Theme.StyleGrid(grid);
        Theme.Badges(grid, "TinhTrang", StatusColor);
        var card = Card("", grid); card.Dock = DockStyle.Fill;
        Controls.Add(card); Controls.Add(bar); Controls.Add(kpis); card.BringToFront();
    }

    string Cur() => grid.CurrentRow == null ? null : Convert.ToString(grid.CurrentRow.Cells["MaNL"].Value);

    public override void Reload()
    {
        loading = true;
        data = Db.Query("SELECT MaNL, TenNL, NhomNL, DonViTinh, SoLuongTon, TonToiThieu, GiaVon, GiaTriTon, TenNCC, TinhTrang, MaNCC FROM dbo.vw_TonKhoNguyenLieu ORDER BY NhomNL, TenNL");
        var ncc = Db.Query("SELECT MaNCC, TenNCC FROM dbo.NHA_CUNG_CAP ORDER BY TenNCC");
        var keep = cboNcc.SelectedValue as string;
        var list = new DataTable(); list.Columns.Add("MaNCC"); list.Columns.Add("TenNCC");
        list.Rows.Add("", "Tất cả nhà cung cấp");
        foreach (DataRow r in ncc.Rows) list.Rows.Add(r["MaNCC"], r["TenNCC"]);
        cboNcc.DataSource = list; cboNcc.DisplayMember = "TenNCC"; cboNcc.ValueMember = "MaNCC";
        if (keep != null) cboNcc.SelectedValue = keep;
        loading = false;

        k1.Set(data.Rows.Count.ToString(), "đang quản lý trong kho");
        k2.Set(Fmt.Money(data.Rows.Cast<DataRow>().Sum(r => Fmt.D(r["GiaTriTon"]))), "theo giá bình quân gia quyền");
        int can = data.Rows.Cast<DataRow>().Count(r => (string)r["TinhTrang"] != "Đủ dùng");
        k3.Set(can.ToString(), can == 0 ? "Tồn kho ổn định" : "dưới mức tồn tối thiểu");
        k4.Set(Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM dbo.NHA_CUNG_CAP WHERE NgungHopTac=0")), "đang hợp tác");
        Apply();
    }

    void Apply()
    {
        if (loading) return;
        var v = new DataView(data);
        var f = new List<string>();
        string q = Esc(txtQ.Text.Trim());
        if (q.Length > 0) f.Add($"(TenNL LIKE '%{q}%' OR MaNL LIKE '%{q}%')");
        string n = Convert.ToString(cboNcc.SelectedValue);
        if (!string.IsNullOrEmpty(n)) f.Add($"MaNCC = '{Esc(n)}'");
        if (cboSt.SelectedIndex > 0) f.Add($"TinhTrang = '{cboSt.Text}'");
        v.RowFilter = string.Join(" AND ", f);
        grid.DataSource = v;
        Theme.Headers(grid, ("MaNL", "Mã"), ("TenNL", "Nguyên liệu"), ("NhomNL", "Nhóm"), ("DonViTinh", "ĐVT"), ("SoLuongTon", "Tồn kho"),
            ("TonToiThieu", "Tối thiểu"), ("GiaVon", "Giá vốn BQ"), ("GiaTriTon", "Giá trị tồn"), ("TenNCC", "Nhà cung cấp"), ("TinhTrang", "Tình trạng"));
        Theme.Hide(grid, "MaNCC");
        Theme.Qty(grid, "SoLuongTon", "TonToiThieu");
        Theme.Money(grid, "GiaVon", "GiaTriTon");
        if (grid.Columns.Contains("TenNL")) grid.Columns["TenNL"].FillWeight = 190;
        if (grid.Columns.Contains("TenNCC")) grid.Columns["TenNCC"].FillWeight = 200;
        if (grid.Columns.Contains("MaNL")) grid.Columns["MaNL"].FillWeight = 60;
        if (grid.Columns.Contains("DonViTinh")) grid.Columns["DonViTinh"].FillWeight = 50;
        if (grid.Columns.Contains("TinhTrang")) grid.Columns["TinhTrang"].FillWeight = 110;
    }

    void KiemKe()
    {
        var ma = Cur(); if (ma == null) return;
        var r = data.Select($"MaNL='{ma}'")[0];
        string ten = (string)r["TenNL"], dvt = (string)r["DonViTinh"]; decimal ton = Fmt.D(r["SoLuongTon"]);
        var s = Dialogs.Ask("Kiểm kê nguyên liệu", $"Nhập số lượng THỰC TẾ của \"{ten}\" ({dvt}).\r\nSố liệu hệ thống: {Fmt.Qty(ton)} {dvt}", Fmt.Qty(ton));
        if (s == null) return;
        var ly = Dialogs.Ask("Lý do điều chỉnh", "Nhập lý do chênh lệch kiểm kê (bắt buộc):", "Kiểm kê định kỳ");
        if (ly == null) return;
        try
        {
            Db.Exec("EXEC dbo.sp_KiemKeNguyenLieu @m, @sl, @nv, @ly", ("@m", ma), ("@sl", Fmt.ParseDec(s)), ("@nv", Session.MaNV), ("@ly", ly));
            MainForm.Toast("Đã ghi nhận kiểm kê " + ten); Reload();
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}

/// <summary>Thêm / sửa nguyên liệu.</summary>
public static class NlDialog
{
    public static bool Edit(IWin32Window owner, string ma)
    {
        bool editing = ma != null;
        DataRow row = editing ? Db.Query("SELECT * FROM dbo.NGUYEN_LIEU WHERE MaNL=@m", ("@m", ma)).Rows[0] : null;
        using var f = new Form
        {
            Text = editing ? "Sửa nguyên liệu" : "Thêm nguyên liệu", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White, ClientSize = new Size(560, 560),
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi
        };
        var fMa = new FieldBox("MÃ NGUYÊN LIỆU (VD: NL30)") { Left = 28, Top = 18, Width = 240 };
        var fDvt = new FieldBox("ĐƠN VỊ TÍNH (kg, lít, cái…)") { Left = 292, Top = 18, Width = 240 };
        var fTen = new FieldBox("TÊN NGUYÊN LIỆU") { Left = 28, Top = 90, Width = 504 };
        var fNhom = new FieldBox("NHÓM (Bột, Thịt, Hải sản, Rau củ…)") { Left = 28, Top = 162, Width = 240 };
        var lc = Theme.Lbl("NHÀ CUNG CẤP CHÍNH", Theme.Small, Theme.Muted); lc.Left = 292; lc.Top = 162;
        var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f), Left = 292, Top = 186, Width = 240 };
        var ncc = Db.Query("SELECT MaNCC, TenNCC FROM dbo.NHA_CUNG_CAP WHERE NgungHopTac=0 ORDER BY TenNCC");
        var nl = new DataTable(); nl.Columns.Add("MaNCC"); nl.Columns.Add("TenNCC"); nl.Rows.Add(DBNull.Value, "(Chưa chọn)");
        foreach (DataRow r in ncc.Rows) nl.Rows.Add(r["MaNCC"], r["TenNCC"]);
        cbo.DataSource = nl; cbo.DisplayMember = "TenNCC"; cbo.ValueMember = "MaNCC";
        var fMin = new FieldBox("TỒN TỐI THIỂU (cảnh báo khi ≤)") { Left = 28, Top = 244, Width = 240 };
        var fGia = new FieldBox(editing ? "GIÁ VỐN BÌNH QUÂN (tự cập nhật khi nhập kho)" : "GIÁ NHẬP / ĐƠN VỊ (VND)") { Left = 292, Top = 244, Width = 240 };
        var fTon = new FieldBox(editing ? "TỒN KHO (chỉ đổi bằng Nhập kho / Kiểm kê)" : "TỒN KHO BAN ĐẦU") { Left = 28, Top = 316, Width = 504 };
        foreach (var fb in new[] { fMin, fGia, fTon })
            fb.Box.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true; };
        if (editing)
        {
            fMa.Box.Text = ma; fMa.Box.ReadOnly = true; fTen.Box.Text = (string)row["TenNL"]; fDvt.Box.Text = (string)row["DonViTinh"];
            fNhom.Box.Text = Convert.ToString(row["NhomNL"]); fMin.Box.Text = Fmt.Qty(Fmt.D(row["TonToiThieu"]));
            fGia.Box.Text = Fmt.Num(Fmt.D(row["GiaVon"])); fTon.Box.Text = Fmt.Qty(Fmt.D(row["SoLuongTon"]));
            fGia.Box.ReadOnly = true; fTon.Box.ReadOnly = true;
            if (row["MaNCC"] != DBNull.Value) cbo.SelectedValue = (string)row["MaNCC"];
        }
        else { fMin.Box.Text = "0"; fGia.Box.Text = "0"; fTon.Box.Text = "0"; }

        var ok = new PillButton { Text = "Lưu", Left = 28, Top = 470, Width = 246, Height = 50 };
        var cancel = new PillButton { Text = "Hủy", Left = 286, Top = 470, Width = 246, Height = 50, Outline = true };
        cancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            string m = fMa.Box.Text.Trim().ToUpper(), t = fTen.Box.Text.Trim(), d = fDvt.Box.Text.Trim();
            if (m.Length == 0 || m.Length > 10 || t.Length == 0 || d.Length == 0) { Dialogs.Error("Mã (tối đa 10 ký tự), tên và đơn vị tính không được để trống."); return; }
            object c = cbo.SelectedValue is string sv ? (object)sv : DBNull.Value;
            try
            {
                if (editing)
                    Db.Exec("UPDATE dbo.NGUYEN_LIEU SET TenNL=@t, DonViTinh=@d, NhomNL=@n, MaNCC=@c, TonToiThieu=@min WHERE MaNL=@m",
                        ("@t", t), ("@d", d), ("@n", fNhom.Box.Text.Trim()), ("@c", c), ("@min", Fmt.ParseDec(fMin.Box.Text)), ("@m", m));
                else
                    Db.Exec("SET XACT_ABORT ON; BEGIN TRAN; " +
                            "INSERT dbo.NGUYEN_LIEU(MaNL,TenNL,DonViTinh,NhomNL,SoLuongTon,TonToiThieu,GiaVon,MaNCC) VALUES(@m,@t,@d,@n,@s,@min,@g,@c); " +
                            "IF @s > 0 INSERT dbo.NHAT_KY_KHO_NL(MaNL,LoaiBienDong,SoLuong,MaNhanVien,GhiChu) VALUES(@m,'TON_DAU',@s,@nv,N'Tồn đầu khi khai báo'); COMMIT;",
                        ("@m", m), ("@t", t), ("@d", d), ("@n", fNhom.Box.Text.Trim()), ("@s", Fmt.ParseDec(fTon.Box.Text)),
                        ("@min", Fmt.ParseDec(fMin.Box.Text)), ("@g", Fmt.ParseMoney(fGia.Box.Text)), ("@c", c), ("@nv", Session.MaNV));
                f.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Dialogs.Error(ex.Message); }
        };
        f.Controls.AddRange(new Control[] { fMa, fDvt, fTen, fNhom, lc, cbo, fMin, fGia, fTon, ok, cancel });
        if (f.ShowDialog(owner) == DialogResult.OK) { MainForm.Toast("Đã lưu nguyên liệu."); return true; }
        return false;
    }
}

// =====================================================================================
//  2. ĐỊNH MỨC MÓN ĂN
// =====================================================================================
public class DinhMucTab : KhoTab
{
    class Bom { public string MaNL, TenNL, Dvt; public decimal SL, Gia, Ton; }

    readonly DataGridView gMon = new(), gBom = new();
    readonly Label lblMon = new(), lblSum = new();
    readonly ComboBox cboNl = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10.5f) };
    readonly TextBox txtSl = new() { Font = new Font("Segoe UI", 11f), PlaceholderText = "Số lượng / 1 phần" };
    readonly PillButton btnSave = new(), btnUndo = new(), btnAdd = new(), btnDel = new();
    readonly List<Bom> bom = new();
    DataTable nlTable = new();
    string curMon; decimal curGia; bool dirty, binding;

    public DinhMucTab()
    {
        Theme.StyleGrid(gMon); Theme.StyleGrid(gBom);
        Theme.Badges(gMon, "TyLe", v =>
        {
            if (v.StartsWith("Chưa")) return (Theme.Muted, Color.FromArgb(236, 240, 237));
            decimal p = Fmt.ParseDec(v.Replace("%", ""));
            return p < 35 ? (Theme.Green, Theme.GreenTint) : p < 45 ? (Color.FromArgb(160, 108, 0), Theme.GoldTint) : (Theme.Red, Theme.RedTint);
        });
        gMon.SelectionChanged += (s, e) => PickMon();

        gBom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gBom.Columns.Add("TenNL", "Nguyên liệu"); gBom.Columns.Add("Dvt", "ĐVT"); gBom.Columns.Add("SL", "Định mức / phần");
        gBom.Columns.Add("Gia", "Đơn giá"); gBom.Columns.Add("ChiPhi", "Chi phí"); gBom.Columns.Add("Ton", "Đang tồn");
        gBom.Columns["TenNL"].FillWeight = 190; gBom.Columns["Dvt"].FillWeight = 50;
        foreach (var c in new[] { "SL", "Gia", "ChiPhi", "Ton" })
        {
            gBom.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gBom.Columns[c].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        gBom.ReadOnly = false;
        foreach (DataGridViewColumn c in gBom.Columns) c.ReadOnly = c.Name != "SL";
        gBom.Columns["SL"].DefaultCellStyle.BackColor = Color.FromArgb(255, 252, 238);
        gBom.CellEndEdit += (s, e) => EditSl(e.RowIndex);

        // bên trái
        var left = Card("Món ăn & giá vốn theo định mức", gMon); left.Dock = DockStyle.Fill; left.Margin = new Padding(0, 0, 8, 0);

        // bên phải
        var right = new RoundPanel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 0) };
        lblMon.Font = Theme.H2; lblMon.ForeColor = Theme.Green; lblMon.Dock = DockStyle.Top; lblMon.Height = 34; lblMon.BackColor = Color.White; lblMon.UseMnemonic = false;
        var add = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
        cboNl.SetBounds(0, 8, 250, 30); txtSl.SetBounds(260, 8, 130, 30);
        txtSl.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true; };
        btnAdd.Text = "+ Thêm"; btnAdd.SetBounds(400, 4, 90, 38); btnAdd.Click += (s, e) => AddLine();
        btnDel.Text = "Xóa dòng"; btnDel.SetBounds(498, 4, 100, 38); btnDel.Outline = true; btnDel.Back = Theme.Red; btnDel.Click += (s, e) => DelLine();
        add.Controls.AddRange(new Control[] { cboNl, txtSl, btnAdd, btnDel });
        var foot = new Panel { Dock = DockStyle.Bottom, Height = 112, BackColor = Color.White };
        lblSum.SetBounds(0, 6, 600, 56); lblSum.Font = Theme.Bold; lblSum.ForeColor = Theme.Ink; lblSum.BackColor = Color.White; lblSum.UseMnemonic = false;
        btnSave.Text = "Lưu định mức"; btnSave.SetBounds(0, 64, 200, 42); btnSave.Click += (s, e) => Save();
        btnUndo.Text = "Hoàn tác"; btnUndo.SetBounds(210, 64, 130, 42); btnUndo.Outline = true; btnUndo.Click += (s, e) => LoadBom();
        foot.Controls.AddRange(new Control[] { lblSum, btnSave, btnUndo });
        right.Controls.Add(gBom); right.Controls.Add(foot); right.Controls.Add(add); right.Controls.Add(lblMon);
        gBom.Dock = DockStyle.Fill; gBom.BringToFront();

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Theme.Bg };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52)); split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        split.Controls.Add(left, 0, 0); split.Controls.Add(right, 1, 0);
        Controls.Add(split);

        bool w = Session.CanInventoryWrite;
        foreach (Control c in new Control[] { btnSave, btnUndo, btnAdd, btnDel, cboNl, txtSl }) c.Enabled = w;
        gBom.ReadOnly = !w;
    }

    public override void Reload()
    {
        nlTable = Db.Query("SELECT MaNL, TenNL, DonViTinh, GiaVon, SoLuongTon FROM dbo.NGUYEN_LIEU ORDER BY TenNL");
        var cbo = new DataTable(); cbo.Columns.Add("MaNL"); cbo.Columns.Add("Ten");
        foreach (DataRow r in nlTable.Rows) cbo.Rows.Add(r["MaNL"], $"{r["TenNL"]} ({r["DonViTinh"]})");
        cboNl.DataSource = cbo; cboNl.DisplayMember = "Ten"; cboNl.ValueMember = "MaNL";

        string keep = curMon;
        var dt = Db.Query(
            "SELECT g.MaMonAn, g.TenMonAn, l.TenLoai, g.DonGiaBan, g.ChiPhiNL, g.TyLeGiaVon, g.SoNL, g.SoPhanToiDa " +
            "FROM dbo.vw_GiaVonTheoDinhMuc g JOIN dbo.MON_AN m ON m.MaMonAn=g.MaMonAn JOIN dbo.LOAI_MON_AN l ON l.MaLoai=m.MaLoai ORDER BY m.MaLoai, g.MaMonAn");
        dt.Columns.Add("TyLe", typeof(string));
        foreach (DataRow r in dt.Rows)
            r["TyLe"] = Convert.ToInt32(r["SoNL"]) == 0 ? "Chưa có ĐM" : Fmt.D(r["TyLeGiaVon"]).ToString("0.0", Fmt.Culture) + "%";
        binding = true;
        gMon.DataSource = dt;
        Theme.Headers(gMon, ("MaMonAn", "Mã"), ("TenMonAn", "Món ăn"), ("TenLoai", "Nhóm"), ("DonGiaBan", "Giá bán"), ("ChiPhiNL", "Chi phí NL"),
            ("TyLe", "Tỷ lệ giá vốn"), ("SoNL", "Số NL"), ("SoPhanToiDa", "Làm tối đa"));
        Theme.Hide(gMon, "TyLeGiaVon", "TenLoai");
        Theme.Money(gMon, "DonGiaBan", "ChiPhiNL");
        gMon.Columns["TenMonAn"].FillWeight = 200; gMon.Columns["MaMonAn"].FillWeight = 55; gMon.Columns["SoNL"].FillWeight = 50;
        gMon.Columns["TyLe"].FillWeight = 105; gMon.Columns["SoPhanToiDa"].FillWeight = 70;
        binding = false;
        if (keep != null)
            foreach (DataGridViewRow r in gMon.Rows)
                if (Convert.ToString(r.Cells["MaMonAn"].Value) == keep) { gMon.CurrentCell = r.Cells["TenMonAn"]; break; }
        PickMon(true);
    }

    void PickMon(bool force = false)
    {
        if (binding || gMon.CurrentRow == null) return;
        string ma = Convert.ToString(gMon.CurrentRow.Cells["MaMonAn"].Value);
        if (!force && ma == curMon) return;
        if (dirty && !force && !Dialogs.Confirm("Định mức món đang sửa chưa lưu. Bỏ thay đổi và chuyển sang món khác?"))
        {
            binding = true;
            foreach (DataGridViewRow r in gMon.Rows) if (Convert.ToString(r.Cells["MaMonAn"].Value) == curMon) { gMon.CurrentCell = r.Cells["TenMonAn"]; break; }
            binding = false;
            return;
        }
        curMon = ma;
        curGia = Fmt.D(gMon.CurrentRow.Cells["DonGiaBan"].Value);
        lblMon.Text = $"{gMon.CurrentRow.Cells["TenMonAn"].Value}  ·  giá bán {Fmt.Money(curGia)}";
        LoadBom();
    }

    void LoadBom()
    {
        if (curMon == null) return;
        var dt = Db.Query("SELECT dm.MaNL, n.TenNL, n.DonViTinh, dm.SoLuong, n.GiaVon, n.SoLuongTon FROM dbo.DINH_MUC dm JOIN dbo.NGUYEN_LIEU n ON n.MaNL=dm.MaNL WHERE dm.MaMonAn=@m ORDER BY n.TenNL", ("@m", curMon));
        bom.Clear();
        foreach (DataRow r in dt.Rows)
            bom.Add(new Bom { MaNL = (string)r["MaNL"], TenNL = (string)r["TenNL"], Dvt = (string)r["DonViTinh"], SL = Fmt.D(r["SoLuong"]), Gia = Fmt.D(r["GiaVon"]), Ton = Fmt.D(r["SoLuongTon"]) });
        dirty = false; Render();
    }

    void Render()
    {
        gBom.Rows.Clear();
        foreach (var b in bom) gBom.Rows.Add(b.TenNL, b.Dvt, Fmt.Qty(b.SL), Fmt.Num(b.Gia), Fmt.Num(Math.Round(b.SL * b.Gia)), Fmt.Qty(b.Ton));
        decimal cost = bom.Sum(b => b.SL * b.Gia);
        decimal lai = curGia - cost;
        decimal pct = curGia > 0 ? cost * 100 / curGia : 0;
        int? max = bom.Count == 0 ? null : bom.Min(b => b.SL > 0 ? (int)Math.Floor(b.Ton / b.SL) : int.MaxValue);
        lblSum.Text = bom.Count == 0
            ? "Món này chưa có định mức – bán hàng sẽ không trừ nguyên liệu."
            : $"Chi phí nguyên liệu: {Fmt.Money(Math.Round(cost))}   ·   Lãi gộp: {Fmt.Money(Math.Round(lai))}\r\nTỷ lệ giá vốn: {pct.ToString("0.0", Fmt.Culture)}%   ·   Làm được tối đa: {max} phần";
        lblSum.ForeColor = pct >= 45 ? Theme.Red : Theme.Ink;
        btnSave.Enabled = Session.CanInventoryWrite && dirty;
    }

    void EditSl(int row)
    {
        if (row < 0 || row >= bom.Count) return;
        var v = Fmt.ParseDec(Convert.ToString(gBom.Rows[row].Cells["SL"].Value));
        if (v <= 0) { MainForm.Toast("Định mức phải lớn hơn 0.", false); Render(); return; }
        bom[row].SL = v; dirty = true; Render();
    }

    void AddLine()
    {
        if (curMon == null || cboNl.SelectedValue == null) return;
        decimal sl = Fmt.ParseDec(txtSl.Text);
        if (sl <= 0) { MainForm.Toast("Nhập định mức lớn hơn 0.", false); return; }
        string ma = cboNl.SelectedValue.ToString();
        var ex = bom.FirstOrDefault(b => b.MaNL == ma);
        if (ex != null) ex.SL = sl;
        else
        {
            var r = nlTable.Select($"MaNL='{ma}'")[0];
            bom.Add(new Bom { MaNL = ma, TenNL = (string)r["TenNL"], Dvt = (string)r["DonViTinh"], SL = sl, Gia = Fmt.D(r["GiaVon"]), Ton = Fmt.D(r["SoLuongTon"]) });
        }
        txtSl.Clear(); dirty = true; Render();
    }

    void DelLine()
    {
        if (gBom.CurrentRow == null || gBom.CurrentRow.Index >= bom.Count) return;
        bom.RemoveAt(gBom.CurrentRow.Index); dirty = true; Render();
    }

    void Save()
    {
        if (curMon == null) return;
        var tvp = new DataTable();
        tvp.Columns.Add("MaNL", typeof(string)); tvp.Columns.Add("SoLuong", typeof(decimal));
        foreach (var b in bom) tvp.Rows.Add(b.MaNL, b.SL);
        try
        {
            Db.ProcTvp("dbo.sp_LuuDinhMuc", "@DinhMuc", "dbo.tt_DinhMuc", tvp, null, 0, ("@MaMonAn", curMon), ("@MaNhanVien", Session.MaNV));
            MainForm.Toast("Đã lưu định mức món " + curMon);
            dirty = false; Reload();
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}

// =====================================================================================
//  3. NHÀ CUNG CẤP
// =====================================================================================
public class NccTab : KhoTab
{
    readonly DataGridView gNcc = new(), gNl = new(), gPn = new();

    public NccTab()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Bg };
        int x = 0;
        PillButton B(string t, int w, bool outline, Action a)
        {
            var b = new PillButton { Text = t, Left = x, Top = 8, Width = w, Height = 40, Outline = outline, Backdrop = Theme.Bg };
            b.Click += (s, e) => a(); bar.Controls.Add(b); x += w + 8; return b;
        }
        if (Session.CanInventoryWrite)
        {
            B("+ Thêm nhà cung cấp", 190, false, () => { if (NccDialog.Edit(FindForm(), null)) Reload(); });
            B("Sửa", 80, true, () => { var m = Cur(); if (m != null && NccDialog.Edit(FindForm(), m)) Reload(); });
            B("Ngừng / Mở hợp tác", 190, true, Toggle);
        }
        Theme.StyleGrid(gNcc); Theme.StyleGrid(gNl); Theme.StyleGrid(gPn);
        Theme.Badges(gNcc, "TinhTrang", StatusColor);
        Theme.Badges(gNl, "TinhTrang", StatusColor);
        gNcc.SelectionChanged += (s, e) => Detail();

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 2, BackColor = Theme.Bg };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 54)); split.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var c1 = Card("Danh sách nhà cung cấp", gNcc); c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, 0, 7);
        var c2 = Card("Nguyên liệu do nhà cung cấp này cung ứng", gNl); c2.Dock = DockStyle.Fill; c2.Margin = new Padding(0, 7, 7, 0);
        var c3 = Card("Phiếu nhập gần đây", gPn); c3.Dock = DockStyle.Fill; c3.Margin = new Padding(7, 7, 0, 0);
        split.Controls.Add(c1, 0, 0); split.SetColumnSpan(c1, 2);
        split.Controls.Add(c2, 0, 1); split.Controls.Add(c3, 1, 1);
        Controls.Add(split); Controls.Add(bar); split.BringToFront();
    }

    string Cur() => gNcc.CurrentRow == null ? null : Convert.ToString(gNcc.CurrentRow.Cells["MaNCC"].Value);

    public override void Reload()
    {
        string keep = Cur();
        gNcc.DataSource = Db.Query(
            "SELECT c.MaNCC, c.TenNCC, c.NguoiLienHe, c.DienThoai, c.Email, c.NhomHang, " +
            "(SELECT COUNT(*) FROM dbo.NGUYEN_LIEU n WHERE n.MaNCC=c.MaNCC) AS SoNL, " +
            "ISNULL((SELECT SUM(p.TongTien) FROM dbo.PHIEU_NHAP_KHO p WHERE p.MaNCC=c.MaNCC),0) AS TongMua, " +
            "CASE WHEN c.NgungHopTac=1 THEN N'Ngừng hợp tác' ELSE N'Đang hợp tác' END AS TinhTrang FROM dbo.NHA_CUNG_CAP c ORDER BY c.TenNCC");
        Theme.Headers(gNcc, ("MaNCC", "Mã"), ("TenNCC", "Nhà cung cấp"), ("NguoiLienHe", "Người liên hệ"), ("DienThoai", "Điện thoại"), ("Email", "Email"),
            ("NhomHang", "Nhóm hàng"), ("SoNL", "Số NVL"), ("TongMua", "Tổng đã nhập"), ("TinhTrang", "Tình trạng"));
        Theme.Money(gNcc, "TongMua");
        gNcc.Columns["TenNCC"].FillWeight = 210; gNcc.Columns["Email"].FillWeight = 150; gNcc.Columns["MaNCC"].FillWeight = 55; gNcc.Columns["SoNL"].FillWeight = 50;
        gNcc.Columns["TinhTrang"].FillWeight = 105;
        if (keep != null)
            foreach (DataGridViewRow r in gNcc.Rows)
                if (Convert.ToString(r.Cells["MaNCC"].Value) == keep) { gNcc.CurrentCell = r.Cells["TenNCC"]; break; }
        Detail();
    }

    void Detail()
    {
        var m = Cur(); if (m == null) return;
        gNl.DataSource = Db.Query("SELECT TenNL, DonViTinh, SoLuongTon, GiaVon, TinhTrang FROM dbo.vw_TonKhoNguyenLieu WHERE MaNCC=@m ORDER BY TenNL", ("@m", m));
        Theme.Headers(gNl, ("TenNL", "Nguyên liệu"), ("DonViTinh", "ĐVT"), ("SoLuongTon", "Tồn"), ("GiaVon", "Giá vốn BQ"), ("TinhTrang", "Tình trạng"));
        Theme.Qty(gNl, "SoLuongTon"); Theme.Money(gNl, "GiaVon");
        gNl.Columns["TenNL"].FillWeight = 180; gNl.Columns["DonViTinh"].FillWeight = 50;
        gPn.DataSource = Db.Query("SELECT TOP 20 MaPN, NgayNhap, TongTien FROM dbo.PHIEU_NHAP_KHO WHERE MaNCC=@m ORDER BY NgayNhap DESC", ("@m", m));
        Theme.Headers(gPn, ("MaPN", "Số phiếu"), ("NgayNhap", "Ngày nhập"), ("TongTien", "Giá trị"));
        Theme.Money(gPn, "TongTien"); Theme.Dates(gPn, "dd/MM/yyyy HH:mm", "NgayNhap");
    }

    void Toggle()
    {
        var m = Cur(); if (m == null) return;
        try { Db.Exec("UPDATE dbo.NHA_CUNG_CAP SET NgungHopTac = 1 - NgungHopTac WHERE MaNCC=@m", ("@m", m)); Reload(); }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}

public static class NccDialog
{
    public static bool Edit(IWin32Window owner, string ma)
    {
        bool editing = ma != null;
        DataRow row = editing ? Db.Query("SELECT * FROM dbo.NHA_CUNG_CAP WHERE MaNCC=@m", ("@m", ma)).Rows[0] : null;
        using var f = new Form
        {
            Text = editing ? "Sửa nhà cung cấp" : "Thêm nhà cung cấp", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White, ClientSize = new Size(580, 560),
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi
        };
        var fMa = new FieldBox("MÃ NHÀ CUNG CẤP (VD: NCC09)") { Left = 28, Top = 14, Width = 250 };
        var fMst = new FieldBox("MÃ SỐ THUẾ") { Left = 302, Top = 14, Width = 250 };
        var fTen = new FieldBox("TÊN NHÀ CUNG CẤP") { Left = 28, Top = 82, Width = 524 };
        var fLh = new FieldBox("NGƯỜI LIÊN HỆ") { Left = 28, Top = 150, Width = 250 };
        var fDt = new FieldBox("ĐIỆN THOẠI (chỉ số)") { Left = 302, Top = 150, Width = 250 };
        var fMail = new FieldBox("EMAIL") { Left = 28, Top = 218, Width = 524 };
        var fDc = new FieldBox("ĐỊA CHỈ") { Left = 28, Top = 286, Width = 524 };
        var fNh = new FieldBox("NHÓM HÀNG CUNG CẤP (Bột, Thịt, Hải sản…)") { Left = 28, Top = 354, Width = 524 };
        if (editing)
        {
            fMa.Box.Text = ma; fMa.Box.ReadOnly = true; fTen.Box.Text = (string)row["TenNCC"]; fMst.Box.Text = Convert.ToString(row["MaSoThue"]);
            fLh.Box.Text = Convert.ToString(row["NguoiLienHe"]); fDt.Box.Text = Convert.ToString(row["DienThoai"]); fMail.Box.Text = Convert.ToString(row["Email"]);
            fDc.Box.Text = Convert.ToString(row["DiaChi"]); fNh.Box.Text = Convert.ToString(row["NhomHang"]);
        }
        var ok = new PillButton { Text = "Lưu", Left = 28, Top = 470, Width = 256, Height = 50 };
        var cancel = new PillButton { Text = "Hủy", Left = 296, Top = 470, Width = 256, Height = 50, Outline = true };
        cancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            string m = fMa.Box.Text.Trim().ToUpper(), t = fTen.Box.Text.Trim();
            if (m.Length == 0 || m.Length > 10 || t.Length == 0) { Dialogs.Error("Mã (tối đa 10 ký tự) và tên nhà cung cấp không được để trống."); return; }
            object N(string v) => string.IsNullOrWhiteSpace(v) ? (object)DBNull.Value : v.Trim();
            try
            {
                if (editing)
                    Db.Exec("UPDATE dbo.NHA_CUNG_CAP SET TenNCC=@t, NguoiLienHe=@lh, DienThoai=@dt, Email=@em, DiaChi=@dc, MaSoThue=@mst, NhomHang=@nh WHERE MaNCC=@m",
                        ("@t", t), ("@lh", N(fLh.Box.Text)), ("@dt", N(fDt.Box.Text)), ("@em", N(fMail.Box.Text)), ("@dc", N(fDc.Box.Text)), ("@mst", N(fMst.Box.Text)), ("@nh", N(fNh.Box.Text)), ("@m", m));
                else
                    Db.Exec("INSERT dbo.NHA_CUNG_CAP(MaNCC,TenNCC,NguoiLienHe,DienThoai,Email,DiaChi,MaSoThue,NhomHang) VALUES(@m,@t,@lh,@dt,@em,@dc,@mst,@nh)",
                        ("@m", m), ("@t", t), ("@lh", N(fLh.Box.Text)), ("@dt", N(fDt.Box.Text)), ("@em", N(fMail.Box.Text)), ("@dc", N(fDc.Box.Text)), ("@mst", N(fMst.Box.Text)), ("@nh", N(fNh.Box.Text)));
                f.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Dialogs.Error(ex.Message); }
        };
        f.Controls.AddRange(new Control[] { fMa, fMst, fTen, fLh, fDt, fMail, fDc, fNh, ok, cancel });
        if (f.ShowDialog(owner) == DialogResult.OK) { MainForm.Toast("Đã lưu nhà cung cấp."); return true; }
        return false;
    }
}

// =====================================================================================
//  4. PHIẾU NHẬP KHO
// =====================================================================================
public class NhapKhoTab : KhoTab
{
    readonly DateTimePicker dtTu = new(), dtDen = new();
    readonly DataGridView gPn = new(), gCt = new();
    bool first = true;

    public NhapKhoTab()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Bg };
        var l1 = Theme.Lbl("Từ", Theme.Small, Theme.Muted); l1.Left = 0; l1.Top = 18;
        dtTu.Format = DateTimePickerFormat.Short; dtTu.SetBounds(30, 14, 120, 28);
        var l2 = Theme.Lbl("Đến", Theme.Small, Theme.Muted); l2.Left = 164; l2.Top = 18;
        dtDen.Format = DateTimePickerFormat.Short; dtDen.SetBounds(200, 14, 120, 28);
        var go = new PillButton { Text = "Lọc", Left = 334, Top = 8, Width = 80, Height = 40, Backdrop = Theme.Bg }; go.Click += (s, e) => Reload();
        bar.Controls.AddRange(new Control[] { l1, dtTu, l2, dtDen, go });
        if (Session.CanInventoryWrite)
        {
            var add = new PillButton { Text = "+ Lập phiếu nhập kho", Left = 428, Top = 8, Width = 210, Height = 40, Backdrop = Theme.Bg };
            add.Click += (s, e) => { using var d = new NhapKhoDialog(null, null); if (d.ShowDialog(FindForm()) == DialogResult.OK) Reload(); };
            bar.Controls.Add(add);
        }
        Theme.StyleGrid(gPn); Theme.StyleGrid(gCt);
        gPn.SelectionChanged += (s, e) => Detail();
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Theme.Bg };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 55)); split.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var c1 = Card("", gPn); c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, 0, 7);
        var c2 = Card("Chi tiết phiếu nhập đang chọn", gCt); c2.Dock = DockStyle.Fill; c2.Margin = new Padding(0, 7, 0, 0);
        split.Controls.Add(c1, 0, 0); split.Controls.Add(c2, 0, 1);
        Controls.Add(split); Controls.Add(bar); split.BringToFront();
    }

    public override void Reload()
    {
        if (first)
        {
            first = false;
            var r = Db.Query("SELECT MIN(NgayNhap) a, MAX(NgayNhap) b FROM dbo.PHIEU_NHAP_KHO").Rows[0];
            dtTu.Value = r["a"] == DBNull.Value ? DateTime.Today.AddDays(-60) : ((DateTime)r["a"]).Date;
            var b = r["b"] == DBNull.Value ? DateTime.Today : ((DateTime)r["b"]).Date;
            dtDen.Value = b > DateTime.Today ? b : DateTime.Today;
        }
        gPn.DataSource = Db.Query(
            "SELECT p.MaPN, p.NgayNhap, c.TenNCC, nv.TenNhanVien AS NguoiNhap, p.TongTien, ISNULL(p.GhiChu,N'') AS GhiChu " +
            "FROM dbo.PHIEU_NHAP_KHO p JOIN dbo.NHA_CUNG_CAP c ON c.MaNCC=p.MaNCC JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien=p.MaNhanVien " +
            "WHERE p.NgayNhap>=@tu AND p.NgayNhap<DATEADD(DAY,1,@den) ORDER BY p.NgayNhap DESC",
            ("@tu", dtTu.Value.Date), ("@den", dtDen.Value.Date));
        Theme.Headers(gPn, ("MaPN", "Số phiếu"), ("NgayNhap", "Ngày nhập"), ("TenNCC", "Nhà cung cấp"), ("NguoiNhap", "Người nhập"), ("TongTien", "Tổng giá trị"), ("GhiChu", "Ghi chú"));
        Theme.Money(gPn, "TongTien"); Theme.Dates(gPn, "dd/MM/yyyy HH:mm", "NgayNhap");
        gPn.Columns["TenNCC"].FillWeight = 220;
        Detail();
    }

    void Detail()
    {
        if (gPn.CurrentRow == null) { gCt.DataSource = null; return; }
        gCt.DataSource = Db.Query(
            "SELECT n.TenNL, n.DonViTinh, d.SoLuong, d.DonGia, d.ThanhTien FROM dbo.CHI_TIET_NHAP_KHO d JOIN dbo.NGUYEN_LIEU n ON n.MaNL=d.MaNL WHERE d.MaPN=@m ORDER BY n.TenNL",
            ("@m", Convert.ToString(gPn.CurrentRow.Cells["MaPN"].Value)));
        Theme.Headers(gCt, ("TenNL", "Nguyên liệu"), ("DonViTinh", "ĐVT"), ("SoLuong", "Số lượng"), ("DonGia", "Đơn giá"), ("ThanhTien", "Thành tiền"));
        Theme.Qty(gCt, "SoLuong"); Theme.Money(gCt, "DonGia", "ThanhTien");
        gCt.Columns["TenNL"].FillWeight = 200;
    }
}

public class NhapKhoDialog : Form
{
    class Ln { public string Ma, Ten, Dvt; public decimal SL, DG; }
    readonly ComboBox cboNcc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11f) };
    readonly ComboBox cboNl = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10.5f) };
    readonly CheckBox chkOnly = new() { Text = "Chỉ NVL của nhà cung cấp này", Checked = true, AutoSize = true, Font = Theme.Small };
    readonly TextBox txtSl = new() { Font = new Font("Segoe UI", 11f), PlaceholderText = "Số lượng" };
    readonly TextBox txtDg = new() { Font = new Font("Segoe UI", 11f), PlaceholderText = "Đơn giá" };
    readonly TextBox txtNote = new() { Font = new Font("Segoe UI", 10.5f), PlaceholderText = "Ghi chú (số hóa đơn NCC, người giao…)" };
    readonly DataGridView grid = new();
    readonly Label lblTotal = new();
    readonly List<Ln> lines = new();
    DataTable nl = new();
    bool loading;
    public string MaPN;

    public NhapKhoDialog(string preNcc, string preNl)
    {
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Lập phiếu nhập kho nguyên liệu"; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false; BackColor = Color.White; ClientSize = new Size(900, 650);

        var l1 = Theme.Lbl("NHÀ CUNG CẤP", Theme.Small, Theme.Muted); l1.Left = 24; l1.Top = 16;
        cboNcc.SetBounds(24, 40, 420, 30);
        var l2 = Theme.Lbl("GHI CHÚ", Theme.Small, Theme.Muted); l2.Left = 464; l2.Top = 16;
        txtNote.SetBounds(464, 40, 412, 30);
        var sep = new Panel { Left = 24, Top = 86, Width = 852, Height = 1, BackColor = Theme.Line };
        var l3 = Theme.Lbl("THÊM DÒNG NGUYÊN LIỆU", Theme.Small, Theme.Muted); l3.Left = 24; l3.Top = 98;
        chkOnly.Left = 690; chkOnly.Top = 98; chkOnly.BackColor = Color.White;
        cboNl.SetBounds(24, 122, 380, 30); txtSl.SetBounds(414, 122, 130, 30); txtDg.SetBounds(554, 122, 150, 30);
        var add = new PillButton { Text = "+ Thêm dòng", Left = 716, Top = 118, Width = 160, Height = 38 };
        foreach (var t in new[] { txtSl, txtDg })
            t.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true; };
        add.Click += (s, e) => AddLine();
        cboNcc.SelectedIndexChanged += (s, e) => FillNl();
        chkOnly.CheckedChanged += (s, e) => FillNl();
        cboNl.SelectedIndexChanged += (s, e) =>
        {
            if (loading || cboNl.SelectedValue == null) return;
            var r = nl.Select($"MaNL='{cboNl.SelectedValue}'");
            if (r.Length > 0) txtDg.Text = Fmt.Num(Fmt.D(r[0]["GiaVon"]));
        };

        Theme.StyleGrid(grid);
        grid.Columns.Add("Ten", "Nguyên liệu"); grid.Columns.Add("Dvt", "ĐVT"); grid.Columns.Add("SL", "Số lượng"); grid.Columns.Add("DG", "Đơn giá"); grid.Columns.Add("TT", "Thành tiền");
        grid.Columns["Ten"].FillWeight = 220; grid.Columns["Dvt"].FillWeight = 50;
        foreach (var c in new[] { "SL", "DG", "TT" }) { grid.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; grid.Columns[c].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight; }
        grid.SetBounds(24, 170, 852, 340);
        var del = new PillButton { Text = "Xóa dòng chọn", Left = 24, Top = 520, Width = 150, Height = 36, Outline = true, Back = Theme.Red };
        del.Click += (s, e) => { if (grid.CurrentRow != null && grid.CurrentRow.Index < lines.Count) { lines.RemoveAt(grid.CurrentRow.Index); Render(); } };
        lblTotal.SetBounds(400, 518, 476, 40); lblTotal.Font = new Font("Segoe UI Semibold", 16f); lblTotal.ForeColor = Theme.Green; lblTotal.TextAlign = ContentAlignment.MiddleRight; lblTotal.BackColor = Color.White;
        var ok = new PillButton { Text = "LƯU PHIẾU NHẬP KHO", Left = 24, Top = 576, Width = 420, Height = 52, Radius = 14 };
        var cancel = new PillButton { Text = "Hủy", Left = 456, Top = 576, Width = 420, Height = 52, Radius = 14, Outline = true };
        ok.Click += (s, e) => Save();
        cancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { l1, cboNcc, l2, txtNote, sep, l3, chkOnly, cboNl, txtSl, txtDg, add, grid, del, lblTotal, ok, cancel });

        loading = true;
        var ncc = Db.Query("SELECT MaNCC, TenNCC FROM dbo.NHA_CUNG_CAP WHERE NgungHopTac=0 ORDER BY TenNCC");
        cboNcc.DataSource = ncc; cboNcc.DisplayMember = "TenNCC"; cboNcc.ValueMember = "MaNCC";
        nl = Db.Query("SELECT MaNL, TenNL, DonViTinh, GiaVon, MaNCC FROM dbo.NGUYEN_LIEU ORDER BY TenNL");
        if (preNl != null)
        {
            var r = nl.Select($"MaNL='{preNl}'");
            if (r.Length > 0 && r[0]["MaNCC"] != DBNull.Value) preNcc = (string)r[0]["MaNCC"];
        }
        if (preNcc != null) cboNcc.SelectedValue = preNcc;
        loading = false;
        FillNl();
        if (preNl != null) cboNl.SelectedValue = preNl;
        Render();
    }

    void FillNl()
    {
        if (loading) return;
        loading = true;
        var v = new DataView(nl);
        if (chkOnly.Checked && cboNcc.SelectedValue is string n) v.RowFilter = $"MaNCC = '{n.Replace("'", "''")}'";
        var t = new DataTable(); t.Columns.Add("MaNL"); t.Columns.Add("Ten");
        foreach (DataRowView r in v) t.Rows.Add(r["MaNL"], $"{r["TenNL"]} ({r["DonViTinh"]})");
        cboNl.DataSource = t; cboNl.DisplayMember = "Ten"; cboNl.ValueMember = "MaNL";
        loading = false;
        if (cboNl.SelectedValue != null)
        {
            var r = nl.Select($"MaNL='{cboNl.SelectedValue}'");
            if (r.Length > 0) txtDg.Text = Fmt.Num(Fmt.D(r[0]["GiaVon"]));
        }
    }

    void AddLine()
    {
        if (cboNl.SelectedValue == null) { MainForm.Toast("Chọn nguyên liệu cần nhập.", false); return; }
        decimal sl = Fmt.ParseDec(txtSl.Text), dg = Fmt.ParseMoney(txtDg.Text);
        if (sl <= 0) { MainForm.Toast("Số lượng phải lớn hơn 0.", false); return; }
        string ma = cboNl.SelectedValue.ToString();
        var ex = lines.FirstOrDefault(x => x.Ma == ma);
        if (ex != null) { ex.SL += sl; ex.DG = dg; }
        else
        {
            var r = nl.Select($"MaNL='{ma}'")[0];
            lines.Add(new Ln { Ma = ma, Ten = (string)r["TenNL"], Dvt = (string)r["DonViTinh"], SL = sl, DG = dg });
        }
        txtSl.Clear(); Render();
    }

    void Render()
    {
        grid.Rows.Clear();
        foreach (var l in lines) grid.Rows.Add(l.Ten, l.Dvt, Fmt.Qty(l.SL), Fmt.Num(l.DG), Fmt.Num(Math.Round(l.SL * l.DG)));
        lblTotal.Text = "Tổng giá trị: " + Fmt.Money(Math.Round(lines.Sum(l => l.SL * l.DG)));
    }

    void Save()
    {
        if (cboNcc.SelectedValue == null) { Dialogs.Error("Hãy chọn nhà cung cấp."); return; }
        if (lines.Count == 0) { Dialogs.Error("Phiếu nhập chưa có dòng nguyên liệu nào."); return; }
        var tvp = new DataTable();
        tvp.Columns.Add("MaNL", typeof(string)); tvp.Columns.Add("SoLuong", typeof(decimal)); tvp.Columns.Add("DonGia", typeof(decimal));
        foreach (var l in lines) tvp.Rows.Add(l.Ma, l.SL, l.DG);
        try
        {
            MaPN = Db.ProcTvp("dbo.sp_NhapKhoNguyenLieu", "@ChiTiet", "dbo.tt_NhapKho", tvp, "@MaPN", 15,
                ("@MaNCC", cboNcc.SelectedValue.ToString()), ("@MaNhanVien", Session.MaNV),
                ("@GhiChu", string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()));
            MainForm.Toast("Đã lập phiếu nhập " + MaPN);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}

// =====================================================================================
//  5. THẺ KHO (nhật ký biến động nguyên liệu)
// =====================================================================================
public class TheKhoTab : KhoTab
{
    readonly ComboBox cboNl = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
    readonly DateTimePicker dtTu = new(), dtDen = new();
    readonly DataGridView grid = new();
    bool first = true, loading;

    public TheKhoTab()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Bg };
        cboNl.Left = 0; cboNl.Top = 14; cboNl.SelectedIndexChanged += (s, e) => { if (!loading) Reload(); };
        var l1 = Theme.Lbl("Từ", Theme.Small, Theme.Muted); l1.Left = 316; l1.Top = 18;
        dtTu.Format = DateTimePickerFormat.Short; dtTu.SetBounds(346, 14, 120, 28);
        var l2 = Theme.Lbl("Đến", Theme.Small, Theme.Muted); l2.Left = 480; l2.Top = 18;
        dtDen.Format = DateTimePickerFormat.Short; dtDen.SetBounds(516, 14, 120, 28);
        var go = new PillButton { Text = "Xem thẻ kho", Left = 650, Top = 8, Width = 130, Height = 40, Backdrop = Theme.Bg }; go.Click += (s, e) => Reload();
        var ex = new PillButton { Text = "Xuất CSV", Left = 790, Top = 8, Width = 110, Height = 40, Outline = true, Backdrop = Theme.Bg }; ex.Click += (s, e) => ExportCsv(grid);
        bar.Controls.AddRange(new Control[] { cboNl, l1, dtTu, l2, dtDen, go, ex });
        Theme.StyleGrid(grid);
        Theme.Badges(grid, "Loai", StatusColor);
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "SoLuong" || e.Value == null || e.Value == DBNull.Value) return;
            decimal v = Fmt.D(e.Value);
            e.CellStyle.ForeColor = v < 0 ? Theme.Red : Theme.Green; e.CellStyle.Font = Theme.Bold;
        };
        var card = Card("", grid); card.Dock = DockStyle.Fill;
        Controls.Add(card); Controls.Add(bar); card.BringToFront();
    }

    public override void Reload()
    {
        if (first)
        {
            first = false; loading = true;
            var l = Db.Query("SELECT MaNL, TenNL FROM dbo.NGUYEN_LIEU ORDER BY TenNL");
            var t = new DataTable(); t.Columns.Add("MaNL"); t.Columns.Add("TenNL"); t.Rows.Add("", "Tất cả nguyên liệu");
            foreach (DataRow r in l.Rows) t.Rows.Add(r["MaNL"], r["TenNL"]);
            cboNl.DataSource = t; cboNl.DisplayMember = "TenNL"; cboNl.ValueMember = "MaNL";
            var d = Db.Query("SELECT MIN(ThoiGian) a, MAX(ThoiGian) b FROM dbo.NHAT_KY_KHO_NL").Rows[0];
            dtTu.Value = d["a"] == DBNull.Value ? DateTime.Today.AddDays(-30) : ((DateTime)d["a"]).Date;
            var b = d["b"] == DBNull.Value ? DateTime.Today : ((DateTime)d["b"]).Date;
            dtDen.Value = b > DateTime.Today ? b : DateTime.Today;
            loading = false;
        }
        grid.DataSource = Db.Query(
            "SELECT TOP 1500 ThoiGian, MaNL, TenNL, Loai, SoLuong, SoDuSau, DonViTinh, MaHoaDon, MaPN, NguoiThucHien, GhiChu FROM (" +
            " SELECT l.MaLog, l.ThoiGian, l.MaNL, n.TenNL, n.DonViTinh," +
            "  CASE l.LoaiBienDong WHEN 'NHAP_KHO' THEN N'Nhập kho' WHEN 'XUAT_BAN' THEN N'Xuất bán' WHEN 'HOAN_HUY' THEN N'Hoàn kho (hủy)' WHEN 'KIEM_KE' THEN N'Kiểm kê' ELSE N'Tồn đầu' END AS Loai," +
            "  l.SoLuong, SUM(l.SoLuong) OVER (PARTITION BY l.MaNL ORDER BY l.MaLog ROWS UNBOUNDED PRECEDING) AS SoDuSau," +
            "  ISNULL(l.MaHoaDon,N'') AS MaHoaDon, ISNULL(l.MaPN,N'') AS MaPN, ISNULL(nv.TenNhanVien,N'Hệ thống') AS NguoiThucHien, ISNULL(l.GhiChu,N'') AS GhiChu" +
            " FROM dbo.NHAT_KY_KHO_NL l JOIN dbo.NGUYEN_LIEU n ON n.MaNL=l.MaNL LEFT JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien=l.MaNhanVien) x " +
            "WHERE (@nl=N'' OR MaNL=@nl) AND ThoiGian>=@tu AND ThoiGian<DATEADD(DAY,1,@den) ORDER BY MaLog DESC",
            ("@nl", Convert.ToString(cboNl.SelectedValue) ?? ""), ("@tu", dtTu.Value.Date), ("@den", dtDen.Value.Date));
        Theme.Headers(grid, ("ThoiGian", "Thời gian"), ("MaNL", "Mã"), ("TenNL", "Nguyên liệu"), ("Loai", "Nghiệp vụ"), ("SoLuong", "Biến động"),
            ("SoDuSau", "Tồn sau"), ("DonViTinh", "ĐVT"), ("MaHoaDon", "Hóa đơn"), ("MaPN", "Phiếu nhập"), ("NguoiThucHien", "Người thực hiện"), ("GhiChu", "Ghi chú"));
        Theme.Dates(grid, "dd/MM/yyyy HH:mm", "ThoiGian");
        Theme.Qty(grid, "SoLuong", "SoDuSau");
        grid.Columns["SoLuong"].DefaultCellStyle.Format = "+#,##0.###;-#,##0.###;0";
        grid.Columns["TenNL"].FillWeight = 160; grid.Columns["GhiChu"].FillWeight = 180; grid.Columns["MaNL"].FillWeight = 55; grid.Columns["DonViTinh"].FillWeight = 45;
        grid.Columns["Loai"].FillWeight = 115;
    }
}
