using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PizzaPOS;

public static class Dialogs
{
    const string Cap = "The Pizza Company";
    public static void Info(string m) => MessageBox.Show(m, Cap, MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Error(string m) => MessageBox.Show(m, Cap, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Confirm(string m) => MessageBox.Show(m, Cap, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Hộp thoại nhập 1 giá trị. Trả về null nếu hủy.</summary>
    public static string Ask(string title, string prompt, string initial = "", bool numeric = false)
    {
        using var f = new Form
        {
            Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White,
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi, ClientSize = new Size(460, 250)
        };
        var lbl = new Label { Text = prompt, Font = Theme.Regular, ForeColor = Theme.Ink, Left = 24, Top = 20, Width = 412, Height = 80 };
        var box = new FieldBox("", false) { Left = 24, Top = 106, Width = 412 };
        box.Box.Text = initial;
        if (numeric)
            box.Box.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        var ok = new PillButton { Text = "Xác nhận", Left = 24, Top = 186, Width = 200 };
        var cancel = new PillButton { Text = "Hủy", Left = 236, Top = 186, Width = 200, Outline = true };
        ok.Click += (s, e) => { f.DialogResult = DialogResult.OK; };
        cancel.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; };
        f.Controls.AddRange(new Control[] { lbl, box, ok, cancel });
        f.AcceptButton = ok; f.CancelButton = cancel;
        f.Shown += (s, e) => { box.Box.Focus(); box.Box.SelectAll(); };
        return f.ShowDialog() == DialogResult.OK ? box.Box.Text.Trim() : null;
    }
}

/// <summary>Phiếu in kiểu biên lai (hóa đơn, Z-report) có xem trước và in.</summary>
public class ReceiptDialog : Form
{
    readonly string _title, _footer;
    readonly List<(string l, string r, bool bold)> _lines;
    readonly Panel _paper = new();

    public ReceiptDialog(string title, List<(string l, string r, bool bold)> lines, string footer)
    {
        _title = title; _lines = lines; _footer = footer;
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        Text = title; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false; BackColor = Theme.Bg;
        ClientSize = new Size(430, 720);

        var bar = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = Theme.Bg };
        var btnPrint = new PillButton { Text = "In / xem trước khi in", Left = 20, Top = 14, Width = 210, Backdrop = Theme.Bg };
        var btnClose = new PillButton { Text = "Đóng", Left = 244, Top = 14, Width = 166, Outline = true, Backdrop = Theme.Bg };
        btnPrint.Click += (s, e) => Print();
        btnClose.Click += (s, e) => Close();
        bar.Controls.Add(btnPrint); bar.Controls.Add(btnClose);

        var holder = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Bg };
        _paper.BackColor = Color.White;
        _paper.Left = 24; _paper.Top = 20; _paper.Width = 380;
        using (var bmp = new Bitmap(1, 1))
        using (var g = Graphics.FromImage(bmp))
            _paper.Height = (int)Render(g, 380) + 6;
        _paper.Paint += (s, e) => Render(e.Graphics, 380);
        holder.Controls.Add(_paper);
        Controls.Add(holder); Controls.Add(bar);
        holder.BringToFront();
        AcceptButton = btnClose;
    }

    float Render(Graphics g, float w)
    {
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        using var fT = new Font("Consolas", 13f, FontStyle.Bold);
        using var fN = new Font("Consolas", 10f);
        using var fB = new Font("Consolas", 10f, FontStyle.Bold);
        using var br = new SolidBrush(Color.Black);
        using var gray = new SolidBrush(Color.FromArgb(110, 110, 110));
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        using var left = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        using var dash = new Pen(Color.FromArgb(150, 150, 150)) { DashStyle = DashStyle.Dash };
        float x = 16, iw = w - 32, y = 18;
        g.DrawString("THE PIZZA COMPANY", fT, br, new RectangleF(0, y, w, 26), center); y += 28;
        g.DrawString(_title, fB, br, new RectangleF(0, y, w, 22), center); y += 26;
        g.DrawLine(dash, x, y, x + iw, y); y += 10;
        foreach (var (l, r, b) in _lines)
        {
            if (l == "-") { g.DrawLine(dash, x, y + 4, x + iw, y + 4); y += 12; continue; }
            var f = b ? fB : fN;
            g.DrawString(l, f, br, new RectangleF(x, y, iw * 0.64f, 22), left);
            g.DrawString(r, f, br, new RectangleF(x, y, iw, 22), right);
            y += 23;
        }
        y += 6;
        g.DrawLine(dash, x, y, x + iw, y); y += 10;
        g.DrawString(_footer, fN, gray, new RectangleF(0, y, w, 22), center); y += 26;
        return y;
    }

    void Print()
    {
        var pd = new PrintDocument();
        pd.PrintPage += (s, e) =>
        {
            e.Graphics.TranslateTransform(40, 30);
            Render(e.Graphics, 300);
        };
        using var dlg = new PrintPreviewDialog { Document = pd, Width = 900, Height = 820 };
        dlg.ShowDialog(this);
    }
}

public static class Receipts
{
    public static void ShowInvoice(IWin32Window owner, string maHD)
    {
        var h = Db.Query("SELECT * FROM dbo.vw_HoaDonTong WHERE MaHoaDon=@m", ("@m", maHD));
        if (h.Rows.Count == 0) return;
        var r = h.Rows[0];
        var items = Db.Query(
            "SELECT m.TenMonAn, ct.SoLuong, ct.DonGia FROM dbo.CHI_TIET_HOA_DON ct " +
            "JOIN dbo.MON_AN m ON m.MaMonAn=ct.MaMonAn WHERE ct.MaHoaDon=@m ORDER BY m.TenMonAn", ("@m", maHD));

        var lines = new List<(string l, string r, bool bold)>
        {
            ("Số HĐ", (string)r["MaHoaDon"], true),
            ("Ngày", ((DateTime)r["NgayLap"]).ToString("dd/MM/yyyy HH:mm"), false),
            ("Thu ngân", (string)r["TenNhanVien"], false),
            ("Ca", (string)r["MaCa"], false),
            ("Khách/Đối tác", (string)r["TenDoiTac"], false),
            ("-", "", false)
        };
        foreach (DataRow i in items.Rows)
        {
            int sl = Convert.ToInt32(i["SoLuong"]); decimal dg = Fmt.D(i["DonGia"]);
            lines.Add(($"{sl} x {i["TenMonAn"]}", Fmt.Num(sl * dg), false));
        }
        lines.Add(("-", "", false));
        lines.Add(("Cộng tiền hàng", Fmt.Num(Fmt.D(r["TongTienHang"])), false));
        lines.Add(("Thuế GTGT 8%", Fmt.Num(Fmt.D(r["TienThue"])), false));
        lines.Add(("TỔNG THANH TOÁN", Fmt.Num(Fmt.D(r["TongThanhToan"])), true));
        lines.Add(("Hình thức", (string)r["HinhThuc"], false));
        lines.Add(("Trạng thái", (string)r["TrangThai"], false));
        using var dlg = new ReceiptDialog("HÓA ĐƠN BÁN HÀNG", lines, "Cảm ơn quý khách!");
        dlg.ShowDialog(owner);
    }

    public static void ShowZReport(IWin32Window owner, DataRow z)
    {
        string T(object o) => o == DBNull.Value ? "-" : ((DateTime)o).ToString("dd/MM/yyyy HH:mm");
        string N(object o) => o == DBNull.Value ? "-" : Fmt.Num(Convert.ToDecimal(o));
        var lines = new List<(string l, string r, bool bold)>
        {
            ("Ca làm việc", (string)z["MaCa"], true),
            ("Nhân viên", (string)z["TenNhanVien"], false),
            ("Mở ca", T(z["ThoiGianMo"]), false),
            ("Chốt ca", T(z["ThoiGianDong"]), false),
            ("-", "", false),
            ("Số hóa đơn", N(z["SoHoaDon"]), false),
            ("Số hóa đơn hủy", N(z["SoHoaDonHuy"]), false),
            ("Doanh thu chưa thuế", N(z["DoanhThuChuaThue"]), false),
            ("Thuế GTGT đầu ra", N(z["ThueGTGT"]), false),
            ("-", "", false),
            ("Thu tiền mặt", N(z["TienMat"]), false),
            ("Thu chuyển khoản/QR", N(z["ChuyenKhoan"]), false),
            ("Ghi công nợ (TK 131)", N(z["CongNo"]), false),
            ("-", "", false),
            ("Tiền đầu ca", N(z["TienMatDauCa"]), false),
            ("Tiền mặt lý thuyết", N(z["TienMatLyThuyet"]), true),
            ("Tiền mặt thực đếm", N(z["TienThucDem"]), true),
            ("CHÊNH LỆCH KIỂM KÊ", N(z["ChenhLech"]), true)
        };
        using var dlg = new ReceiptDialog("BÁO CÁO CHỐT CA (Z-REPORT)", lines, "Chuyển Kế toán đối chiếu");
        dlg.ShowDialog(owner);
    }
}
