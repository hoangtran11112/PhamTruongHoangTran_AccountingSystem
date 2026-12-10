using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace PizzaPOS;

/// <summary>Thông tin đơn vị in trên chứng từ, sổ sách. SỬA TẠI ĐÂY cho đúng đơn vị của bạn.</summary>
public static class Company
{
    public static string Name = "THE PIZZA COMPANY";
    public static string Address = "TP. Hồ Chí Minh";
    public static string TaxCode = "";
}

/// <summary>Mở báo cáo RDLC trong cửa sổ có nút xuất Excel (.xlsx) và PDF.</summary>
public static class RdlcHelper
{
    public static void Show(IWin32Window owner, string title, string rdlcFile, DataTable data, List<ReportParameter> prms, string exportName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Reports", rdlcFile);
        if (!File.Exists(path)) { Dialogs.Error("Không tìm thấy mẫu báo cáo: " + path); return; }

        using var f = new Form
        {
            Text = title, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(1100, 800), ShowInTaskbar = false,
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi, BackColor = Theme.Bg
        };
        var viewer = new ReportViewer { Dock = DockStyle.Fill, ProcessingMode = ProcessingMode.Local, ShowParameterPrompts = false };
        var bar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Theme.Bg };
        var bx = new PillButton { Text = "Xuất Excel (.xlsx)", Left = 14, Top = 9, Width = 190, Height = 40, Backdrop = Theme.Bg };
        var bp = new PillButton { Text = "Xuất PDF", Left = 214, Top = 9, Width = 130, Height = 40, Outline = true, Backdrop = Theme.Bg };
        bx.Click += (s, e) => Export(viewer, exportName, "EXCELOPENXML", "xlsx", "Excel (*.xlsx)|*.xlsx");
        bp.Click += (s, e) => Export(viewer, exportName, "PDF", "pdf", "PDF (*.pdf)|*.pdf");
        bar.Controls.Add(bx); bar.Controls.Add(bp);
        f.Controls.Add(viewer); f.Controls.Add(bar); viewer.BringToFront();

        viewer.LocalReport.ReportPath = path;
        viewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", data));
        viewer.LocalReport.SetParameters(prms);
        viewer.SetDisplayMode(DisplayMode.PrintLayout);
        viewer.RefreshReport();
        f.ShowDialog(owner);
    }

    static void Export(ReportViewer v, string name, string format, string ext, string filter)
    {
        using var sfd = new SaveFileDialog { Filter = filter, FileName = name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + "." + ext };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try
        {
            byte[] bytes;
            try { bytes = v.LocalReport.Render(format); }
            catch when (format == "EXCELOPENXML") { bytes = v.LocalReport.Render("Excel"); }
            File.WriteAllBytes(sfd.FileName, bytes);
            MainForm.Toast("Đã xuất " + Path.GetFileName(sfd.FileName));
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true }); } catch { }
        }
        catch (Exception ex) { Dialogs.Error("Không xuất được: " + ex.Message); }
    }

    /// <summary>Xem / xuất hóa đơn bán hàng theo mẫu RDLC (dữ liệu từ sp_RPT_HoaDon).</summary>
    public static void ShowInvoice(IWin32Window owner, string maHD)
    {
        try
        {
            var ds = Db.QuerySet("EXEC dbo.sp_RPT_HoaDon @m", ("@m", maHD));
            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0) { Dialogs.Error("Không tìm thấy hóa đơn " + maHD); return; }
            var h = ds.Tables[0].Rows[0];
            string M(string c) => Fmt.Num(Fmt.D(h[c]));
            decimal tong = Fmt.D(h["TongThanhToan"]);
            var p = new List<ReportParameter>
            {
                new("DonVi", Company.Name), new("DiaChi", Company.Address), new("MST", Company.TaxCode), new("MauSo", "HĐBH – nội bộ"),
                new("SoHD", maHD), new("NgayLap", ((DateTime)h["NgayLap"]).ToString("dd/MM/yyyy HH:mm")),
                new("ThuNgan", (string)h["TenNhanVien"]), new("Ca", (string)h["MaCa"]), new("KhachHang", (string)h["TenDoiTac"]),
                new("HinhThuc", (string)h["HinhThuc"]), new("TrangThai", (string)h["TrangThai"]),
                new("TongTienHang", M("TongTienHang")), new("TienThue", M("TienThue")), new("TongThanhToan", M("TongThanhToan")),
                new("BangChu", "Bằng chữ: " + Fmt.ToWords(tong)), new("NguoiLap", Session.TenNV ?? "")
            };
            Show(owner, "Hóa đơn " + maHD, "HoaDon.rdlc", ds.Tables[1], p, "HoaDon_" + maHD);
        }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}
