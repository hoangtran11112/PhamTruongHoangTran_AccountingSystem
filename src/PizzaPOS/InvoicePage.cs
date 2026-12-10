using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

public class InvoicePage : PageBase
{
    public override string Title => "Hóa đơn";
    public override string Subtitle => Session.CanApprove
        ? "Tra cứu hóa đơn, in lại, duyệt hủy có lý do và dấu vết kiểm toán"
        : "Tra cứu hóa đơn do bạn lập – thu ngân không có quyền sửa hoặc hủy chứng từ";

    readonly DateTimePicker dtTu = new(), dtDen = new();
    readonly ComboBox cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    readonly TextBox txtQ = new() { Width = 150, PlaceholderText = "Số hóa đơn…" };
    readonly DataGridView grid = new(), detail = new();
    readonly PillButton btnCancel = new();
    bool first = true;

    public InvoicePage()
    {
        var bar = new RoundPanel { Dock = DockStyle.Top, Height = 66, Padding = new Padding(16, 10, 16, 10), Radius = 14 };
        var l1 = Theme.Lbl("Từ", Theme.Small, Theme.Muted); l1.Left = 16; l1.Top = 22;
        dtTu.Format = DateTimePickerFormat.Short; dtTu.SetBounds(42, 18, 120, 28);
        var l2 = Theme.Lbl("Đến", Theme.Small, Theme.Muted); l2.Left = 176; l2.Top = 22;
        dtDen.Format = DateTimePickerFormat.Short; dtDen.SetBounds(212, 18, 120, 28);
        cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán (Tiền mặt)", "Đã thanh toán (Chuyển khoản)", "Ghi nhận công nợ đối tác",
            "Đã đối soát công nợ", "Thanh toán một phần (50%)", "Đã tất toán công nợ", "Chờ thanh toán", "Đã hủy" });
        cboStatus.SelectedIndex = 0; cboStatus.Left = 346; cboStatus.Top = 18;
        txtQ.Left = 560; txtQ.Top = 18;
        var go = new PillButton { Text = "Lọc", Left = 724, Top = 12, Width = 90, Height = 40 };
        go.Click += (s, e) => Reload();
        bar.Controls.AddRange(new Control[] { l1, dtTu, l2, dtDen, cboStatus, txtQ, go });

        // hàng nút thao tác
        var actions = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.Bg };
        var btnPrint = new PillButton { Text = "🖨 In lại hóa đơn", Left = 0, Top = 10, Width = 170, Height = 38, Outline = true, Backdrop = Theme.Bg };
        btnPrint.Click += (s, e) => { var m = Cur(); if (m != null) Receipts.ShowInvoice(FindForm(), m); };
        btnCancel.Text = "Duyệt hủy hóa đơn"; btnCancel.SetBounds(182, 10, 190, 38); btnCancel.Back = Theme.Red; btnCancel.BackHover = Theme.Shade(Theme.Red, -0.15f); btnCancel.Backdrop = Theme.Bg;
        btnCancel.Click += (s, e) => Cancel();
        var btnLog = new PillButton { Text = "Nhật ký hủy hóa đơn", Left = 384, Top = 10, Width = 200, Height = 38, Outline = true, Backdrop = Theme.Bg };
        btnLog.Click += (s, e) => ShowLog();
        btnCancel.Visible = Session.CanApprove; btnLog.Visible = Session.CanApprove;
        var btnRdlc = new PillButton { Text = "Xem / Xuất Excel (RDLC)", Left = 596, Top = 10, Width = 240, Height = 38, Outline = true, Backdrop = Theme.Bg };
        btnRdlc.Click += (s, e) => { var m = Cur(); if (m != null) RdlcHelper.ShowInvoice(FindForm(), m); else MainForm.Toast("Hãy chọn một hóa đơn.", false); };
        actions.Controls.AddRange(new Control[] { btnPrint, btnCancel, btnLog, btnRdlc });

        Theme.StyleGrid(grid); Theme.StyleGrid(detail);
        grid.SelectionChanged += (s, e) => LoadDetail();
        grid.CellFormatting += Fmt_Cell;
        Theme.Badges(grid, "TrangThai", v => v == "Đã hủy" ? (Theme.Red, Theme.RedTint)
            : v.StartsWith("Đã thanh toán") || v.StartsWith("Đã tất toán") ? (Theme.Green, Theme.GreenTint)
            : v == "Chờ thanh toán" ? (Color.FromArgb(160, 108, 0), Theme.GoldTint)
            : (Theme.Blue, Color.FromArgb(226, 236, 250)));

        var split = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Theme.Bg };
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 64)); split.RowStyles.Add(new RowStyle(SizeType.Percent, 36));
        var c1 = Card("", grid); c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, 0, 6);
        var c2 = Card("Chi tiết hóa đơn đang chọn", detail); c2.Dock = DockStyle.Fill; c2.Margin = new Padding(0, 6, 0, 0);
        split.Controls.Add(c1, 0, 0); split.Controls.Add(c2, 0, 1);

        Controls.Add(split); Controls.Add(actions); Controls.Add(bar);
        split.BringToFront();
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

    string Cur() => grid.CurrentRow == null ? null : Convert.ToString(grid.CurrentRow.Cells["MaHoaDon"].Value);

    void Reload()
    {
        string tt = cboStatus.SelectedIndex <= 0 ? "" : cboStatus.Text;
        string own = Session.CanApprove ? "" : Session.MaNV;
        grid.DataSource = Db.Query(
            "SELECT TOP 800 MaHoaDon, NgayLap, TenNhanVien, MaCa, TenDoiTac, HinhThuc, TongTienHang, TienThue, TongThanhToan, TrangThai " +
            "FROM dbo.vw_HoaDonTong WHERE NgayLap>=@tu AND NgayLap<DATEADD(DAY,1,@den) " +
            "AND (@tt=N'' OR TrangThai=@tt) AND (@q=N'' OR MaHoaDon LIKE N'%'+@q+N'%') AND (@nv=N'' OR MaNhanVien=@nv) ORDER BY NgayLap DESC",
            ("@tu", dtTu.Value.Date), ("@den", dtDen.Value.Date), ("@tt", tt), ("@q", txtQ.Text.Trim()), ("@nv", own));
        Theme.Headers(grid, ("MaHoaDon", "Số HĐ"), ("NgayLap", "Ngày lập"), ("TenNhanVien", "Thu ngân"), ("MaCa", "Ca"), ("TenDoiTac", "Khách / Đối tác"),
            ("HinhThuc", "Hình thức"), ("TongTienHang", "Tiền hàng"), ("TienThue", "VAT"), ("TongThanhToan", "Thanh toán"), ("TrangThai", "Trạng thái"));
        Theme.Money(grid, "TongTienHang", "TienThue", "TongThanhToan");
        Theme.Dates(grid, "dd/MM/yyyy HH:mm", "NgayLap");
        if (grid.Columns.Contains("TrangThai")) grid.Columns["TrangThai"].FillWeight = 160;
        LoadDetail();
    }

    void Fmt_Cell(object s, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "TrangThai") return;
        string v = Convert.ToString(e.Value);
        e.CellStyle.Font = Theme.Bold;
        e.CellStyle.ForeColor = v == "Đã hủy" ? Theme.Red : v.StartsWith("Đã thanh toán") || v.StartsWith("Đã tất toán") ? Theme.Green
            : v == "Chờ thanh toán" ? Color.FromArgb(176, 118, 0) : Theme.Blue;
    }

    void LoadDetail()
    {
        var ma = Cur();
        if (ma == null) { detail.DataSource = null; return; }
        try { LoadDetailCore(ma); } catch (Exception ex) { MainForm.Toast("Không tải được chi tiết: " + ex.Message, false); }
    }

    void LoadDetailCore(string ma)
    {
        detail.DataSource = Db.Query(
            "SELECT m.TenMonAn, ct.SoLuong, ct.DonGia, ct.SoLuong*ct.DonGia AS ThanhTien FROM dbo.CHI_TIET_HOA_DON ct " +
            "JOIN dbo.MON_AN m ON m.MaMonAn=ct.MaMonAn WHERE ct.MaHoaDon=@m ORDER BY m.TenMonAn", ("@m", ma));
        Theme.Headers(detail, ("TenMonAn", "Món"), ("SoLuong", "SL"), ("DonGia", "Đơn giá"), ("ThanhTien", "Thành tiền"));
        Theme.Money(detail, "DonGia", "ThanhTien");
    }

    void Cancel()
    {
        var ma = Cur(); if (ma == null) { MainForm.Toast("Hãy chọn một hóa đơn.", false); return; }
        var reason = Dialogs.Ask("Duyệt hủy hóa đơn", $"Nhập LÝ DO hủy hóa đơn {ma} (bắt buộc).\r\nHệ thống sẽ hoàn kho, lập bút toán đảo và ghi nhật ký.");
        if (reason == null) return;
        try
        {
            Db.Exec("EXEC dbo.sp_DuyetHuyHoaDon @m, @u, @l", ("@m", ma), ("@u", Session.MaNV), ("@l", reason));
            MainForm.Toast("Đã hủy hóa đơn " + ma);
            Reload();
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }

    void ShowLog()
    {
        var dt = Db.Query("SELECT l.ThoiGianHuy, l.MaHoaDon, nv.TenNhanVien AS NguoiHuy, l.LyDo, l.SoTienHuy FROM dbo.NHAT_KY_HUY_HD l " +
                          "JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien=l.MaNguoiHuy ORDER BY l.ThoiGianHuy DESC");
        using var f = new Form
        {
            Text = "Nhật ký hủy hóa đơn", StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(900, 480), ShowInTaskbar = false,
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi, BackColor = Theme.Bg
        };
        var g = new DataGridView { Dock = DockStyle.Fill };
        Theme.StyleGrid(g);
        f.Controls.Add(g);
        g.DataSource = dt;
        Theme.Headers(g, ("ThoiGianHuy", "Thời gian"), ("MaHoaDon", "Số HĐ"), ("NguoiHuy", "Người duyệt hủy"), ("LyDo", "Lý do"), ("SoTienHuy", "Giá trị"));
        Theme.Money(g, "SoTienHuy"); Theme.Dates(g, "dd/MM/yyyy HH:mm", "ThoiGianHuy");
        f.ShowDialog(FindForm());
    }
}
