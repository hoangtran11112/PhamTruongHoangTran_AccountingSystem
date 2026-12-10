using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaPOS;

public class MenuPage : PageBase
{
    public override string Title => "Thực đơn & Tồn kho";
    public override string Subtitle => "Quản lý món ăn, giá bán và tồn kho thành phẩm (trừ kho tự động khi bán)";

    readonly DataGridView grid = new();
    readonly TextBox txtQ = new() { Width = 260, PlaceholderText = "Tìm món…" };
    DataTable data = new();

    public MenuPage()
    {
        var bar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Theme.Bg };
        txtQ.Left = 0; txtQ.Top = 14; txtQ.TextChanged += (s, e) => Filter();
        var add = new PillButton { Text = "+ Thêm món", Left = 280, Top = 8, Width = 130, Height = 40, Backdrop = Theme.Bg };
        var edit = new PillButton { Text = "Sửa món", Left = 422, Top = 8, Width = 120, Height = 40, Outline = true, Backdrop = Theme.Bg };
        var stock = new PillButton { Text = "Nhập kho", Left = 554, Top = 8, Width = 120, Height = 40, Outline = true, Backdrop = Theme.Bg };
        add.Click += (s, e) => Edit(false); edit.Click += (s, e) => Edit(true); stock.Click += (s, e) => Restock();
        bar.Controls.AddRange(new Control[] { txtQ, add, edit, stock });
        Theme.StyleGrid(grid);
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "SoLuongTon") return;
            int v = Convert.ToInt32(e.Value);
            e.CellStyle.Font = Theme.Bold;
            e.CellStyle.ForeColor = v <= 0 ? Theme.Red : v <= 30 ? Color.FromArgb(176, 118, 0) : Theme.Green;
        };
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Edit(true); };
        var card = Card("", grid); card.Dock = DockStyle.Fill;
        Controls.Add(card); Controls.Add(bar); card.BringToFront();
        bar.Visible = true;
    }

    public override void OnShow() => Reload();

    void Reload()
    {
        data = Db.Query("SELECT m.MaMonAn, m.TenMonAn, l.TenLoai, m.MaLoai, m.DonGiaBan, m.SoLuongTon FROM dbo.MON_AN m JOIN dbo.LOAI_MON_AN l ON l.MaLoai=m.MaLoai ORDER BY m.MaLoai, m.MaMonAn");
        Filter();
    }

    void Filter()
    {
        var v = new DataView(data);
        string q = txtQ.Text.Trim().Replace("'", "''");
        if (q.Length > 0) v.RowFilter = $"TenMonAn LIKE '%{q}%' OR MaMonAn LIKE '%{q}%'";
        grid.DataSource = v;
        Theme.Headers(grid, ("MaMonAn", "Mã món"), ("TenMonAn", "Tên món"), ("TenLoai", "Nhóm"), ("DonGiaBan", "Đơn giá bán"), ("SoLuongTon", "Tồn kho"));
        Theme.Hide(grid, "MaLoai");
        Theme.Money(grid, "DonGiaBan", "SoLuongTon");
        if (grid.Columns.Contains("TenMonAn")) grid.Columns["TenMonAn"].FillWeight = 220;
    }

    string CurMa() => grid.CurrentRow == null ? null : Convert.ToString(grid.CurrentRow.Cells["MaMonAn"].Value);

    void Edit(bool editing)
    {
        string ma = editing ? CurMa() : null;
        if (editing && ma == null) return;
        DataRow row = editing ? data.Select("MaMonAn='" + ma + "'")[0] : null;

        using var f = new Form
        {
            Text = editing ? "Sửa món ăn" : "Thêm món ăn", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, BackColor = Color.White, ClientSize = new Size(480, 520),
            AutoScaleDimensions = new SizeF(96F, 96F), AutoScaleMode = AutoScaleMode.Dpi
        };
        var fMa = new FieldBox("MÃ MÓN (VD: PZ08)") { Left = 28, Top = 18, Width = 424 };
        var fTen = new FieldBox("TÊN MÓN") { Left = 28, Top = 90, Width = 424 };
        var lc = Theme.Lbl("NHÓM MÓN", Theme.Small, Theme.Muted); lc.Left = 28; lc.Top = 164;
        var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12f), Left = 28, Top = 186, Width = 424 };
        cbo.DataSource = Db.Query("SELECT MaLoai, TenLoai FROM dbo.LOAI_MON_AN ORDER BY TenLoai"); cbo.DisplayMember = "TenLoai"; cbo.ValueMember = "MaLoai";
        var fGia = new FieldBox("ĐƠN GIÁ BÁN (VND)") { Left = 28, Top = 244, Width = 424 };
        var fTon = new FieldBox(editing ? "TỒN KHO HIỆN TẠI" : "TỒN KHO BAN ĐẦU") { Left = 28, Top = 318, Width = 424 };
        foreach (var fb in new[] { fGia, fTon })
            fb.Box.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        if (editing)
        {
            fMa.Box.Text = ma; fMa.Box.ReadOnly = true; fTen.Box.Text = (string)row["TenMonAn"];
            cbo.SelectedValue = (string)row["MaLoai"]; fGia.Box.Text = ((long)Fmt.D(row["DonGiaBan"])).ToString(); fTon.Box.Text = Convert.ToString(row["SoLuongTon"]);
        }
        else { fGia.Box.Text = "0"; fTon.Box.Text = "0"; }
        var ok = new PillButton { Text = "Lưu", Left = 28, Top = 420, Width = 206, Height = 48 };
        var cancel = new PillButton { Text = "Hủy", Left = 246, Top = 420, Width = 206, Height = 48, Outline = true };
        cancel.Click += (s, e) => f.DialogResult = DialogResult.Cancel;
        ok.Click += (s, e) =>
        {
            string m = fMa.Box.Text.Trim().ToUpper(), t = fTen.Box.Text.Trim();
            if (m.Length == 0 || m.Length > 10 || t.Length == 0) { Dialogs.Error("Mã món (tối đa 10 ký tự) và tên món không được để trống."); return; }
            try
            {
                if (editing)
                    Db.Exec("UPDATE dbo.MON_AN SET TenMonAn=@t, MaLoai=@l, DonGiaBan=@g, SoLuongTon=@s WHERE MaMonAn=@m",
                        ("@t", t), ("@l", cbo.SelectedValue.ToString()), ("@g", Fmt.ParseMoney(fGia.Box.Text)), ("@s", (int)Fmt.ParseMoney(fTon.Box.Text)), ("@m", m));
                else
                    Db.Exec("INSERT dbo.MON_AN(MaMonAn,TenMonAn,DonGiaBan,SoLuongTon,MaLoai) VALUES(@m,@t,@g,@s,@l)",
                        ("@m", m), ("@t", t), ("@g", Fmt.ParseMoney(fGia.Box.Text)), ("@s", (int)Fmt.ParseMoney(fTon.Box.Text)), ("@l", cbo.SelectedValue.ToString()));
                f.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Dialogs.Error(ex.Message); }
        };
        f.Controls.AddRange(new Control[] { fMa, fTen, lc, cbo, fGia, fTon, ok, cancel });
        if (f.ShowDialog(FindForm()) == DialogResult.OK) { MainForm.Toast("Đã lưu món ăn."); Reload(); }
    }

    void Restock()
    {
        var ma = CurMa(); if (ma == null) return;
        var s = Dialogs.Ask("Nhập kho", $"Nhập số lượng thêm vào tồn kho cho món {ma}:", "10", true);
        if (s == null) return;
        try { Db.Exec("EXEC dbo.sp_NhapKhoDauNgay @m, @q", ("@m", ma), ("@q", (int)Fmt.ParseMoney(s))); MainForm.Toast("Đã nhập kho."); Reload(); }
        catch (Exception ex) { Dialogs.Error(ex.Message); }
    }
}
