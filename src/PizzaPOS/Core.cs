using System.Data;
using System.Globalization;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;

namespace PizzaPOS;

/// <summary>Kết nối SQL Server. Sửa ConnStr nếu tên instance/database khác.</summary>
public static class Db
{
    public static string ConnStr =
        @"Server=.\SQLEXPRESS;Database=KLTN_PhamTruongHoangTran;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=8";

    static SqlCommand Make(SqlConnection c, string sql, (string, object)[] ps)
    {
        var cmd = new SqlCommand(sql, c) { CommandTimeout = 30 };
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        return cmd;
    }

    public static DataTable Query(string sql, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        using var cmd = Make(c, sql, ps);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataSet QuerySet(string sql, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        using var cmd = Make(c, sql, ps);
        using var da = new SqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public static int Exec(string sql, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        c.Open();
        using var cmd = Make(c, sql, ps);
        return cmd.ExecuteNonQuery();
    }

    public static object Scalar(string sql, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        c.Open();
        using var cmd = Make(c, sql, ps);
        return cmd.ExecuteScalar();
    }

    /// <summary>Gọi stored procedure có 1 tham số OUTPUT kiểu varchar.</summary>
    public static string ProcOut(string proc, string outName, int size, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        c.Open();
        using var cmd = new SqlCommand(proc, c) { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        var o = cmd.Parameters.Add(outName, SqlDbType.VarChar, size);
        o.Direction = ParameterDirection.Output;
        cmd.ExecuteNonQuery();
        return Convert.ToString(o.Value);
    }

    /// <summary>sp_BanHang: lập hóa đơn + trừ kho + thanh toán + định khoản trong 1 giao dịch.</summary>
    public static string BanHang(string nv, string ca, string hinhThuc, string doiTac, DataTable chiTiet)
    {
        using var c = new SqlConnection(ConnStr);
        c.Open();
        using var cmd = new SqlCommand("dbo.sp_BanHang", c) { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
        cmd.Parameters.AddWithValue("@MaNhanVien", nv);
        cmd.Parameters.AddWithValue("@MaCa", ca);
        cmd.Parameters.AddWithValue("@HinhThuc", hinhThuc);
        cmd.Parameters.AddWithValue("@MaDoiTac", (object)doiTac ?? DBNull.Value);
        var tvp = cmd.Parameters.AddWithValue("@ChiTiet", chiTiet);
        tvp.SqlDbType = SqlDbType.Structured;
        tvp.TypeName = "dbo.tt_ChiTietHD";
        var o = cmd.Parameters.Add("@MaHoaDon", SqlDbType.VarChar, 15);
        o.Direction = ParameterDirection.Output;
        cmd.ExecuteNonQuery();
        return Convert.ToString(o.Value);
    }

    static readonly Dictionary<string, bool> _has = new();
    /// <summary>Kiểm tra đối tượng SQL (bảng/view/thủ tục) đã tồn tại chưa. Kết quả được nhớ lại.</summary>
    public static bool HasObject(string name)
    {
        if (_has.TryGetValue(name, out var v)) return v;
        bool ok;
        try { var o = Scalar("SELECT OBJECT_ID(@n)", ("@n", name)); ok = o != null && o != DBNull.Value; }
        catch { ok = false; }
        if (ok) _has[name] = true;
        return ok;
    }

    /// <summary>Gọi thủ tục có tham số bảng (TVP), tùy chọn 1 tham số OUTPUT varchar (outName = null nếu không cần).</summary>
    public static string ProcTvp(string proc, string tvpParam, string tvpType, DataTable table,
                                 string outName, int outSize, params (string, object)[] ps)
    {
        using var c = new SqlConnection(ConnStr);
        c.Open();
        using var cmd = new SqlCommand(proc, c) { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        var t = cmd.Parameters.AddWithValue(tvpParam, table);
        t.SqlDbType = SqlDbType.Structured; t.TypeName = tvpType;
        SqlParameter o = null;
        if (outName != null) { o = cmd.Parameters.Add(outName, SqlDbType.VarChar, outSize); o.Direction = ParameterDirection.Output; }
        cmd.ExecuteNonQuery();
        return o == null ? null : Convert.ToString(o.Value);
    }
}

/// <summary>Logo thương hiệu (Assets/logo-tpc.png) dùng chung cho thanh bên, hóa đơn...</summary>
public static class Branding
{
    static Image _logo; static bool _tried;
    public static Image Logo
    {
        get
        {
            if (_tried) return _logo;
            _tried = true;
            try
            {
                var p = Path.Combine(AppContext.BaseDirectory, "Assets", "logo-tpc.png");
                if (File.Exists(p)) { using var img = Image.FromFile(p); _logo = new Bitmap(img); }
            }
            catch { }
            return _logo;
        }
    }
}

/// <summary>Thông tin người dùng đang đăng nhập + phân quyền.</summary>
public static class Session
{
    public static string MaNV, TenNV, Quyen, TenQuyen, MaCa;

    static bool In(params string[] q) => q.Contains(Quyen);
    public static bool CanSell => In("THUNGAN", "GIAMSAT", "ADMIN");
    public static bool CanDashboard => In("ADMIN", "GIAMSAT", "KETOAN");
    public static bool CanApprove => In("ADMIN", "GIAMSAT", "KETOAN");
    public static bool CanDebt => In("ADMIN", "KETOAN");
    public static bool CanLedger => In("ADMIN", "KETOAN");
    public static bool CanMenu => In("ADMIN", "GIAMSAT");
    public static bool CanInventory => In("ADMIN", "GIAMSAT", "KETOAN");       // xem kho nguyên liệu
    public static bool CanInventoryWrite => In("ADMIN", "GIAMSAT");            // nhập kho, kiểm kê, sửa định mức
}

public static class Fmt
{
    static readonly CultureInfo VN = new("vi-VN");
    public static CultureInfo Culture => VN;
    public static string Num(decimal v) => v.ToString("N0", VN);
    public static string Money(decimal v) => v.ToString("N0", VN) + " ₫";

    public static string Short(decimal v)
    {
        if (v >= 1_000_000m) return (v / 1_000_000m).ToString("0.#", VN) + " tr";
        if (v >= 1_000m) return (v / 1_000m).ToString("0.#", VN) + "k";
        return v.ToString("0", VN);
    }

    public static decimal ParseMoney(string s)
    {
        var digits = new string((s ?? "").Where(char.IsDigit).ToArray());
        if (digits.Length == 0 || digits.Length > 15) return 0;
        return decimal.Parse(digits);
    }

    /// <summary>Đọc số thập phân người dùng gõ (chấp nhận 0,25 hoặc 0.25).</summary>
    public static decimal ParseDec(string s)
    {
        s = (s ?? "").Trim().Replace(" ", "");
        if (s.Length == 0) return 0;
        if (s.Contains(',') && s.Contains('.')) s = s.Replace(".", "");
        s = s.Replace(',', '.');
        return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : 0;
    }
    public static string Qty(decimal v) => v.ToString("#,##0.###", VN);

    static readonly string[] Dg = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
    static string Ba(int n, bool full)
    {
        int tr = n / 100, ch = n / 10 % 10, dv = n % 10;
        var sb = new StringBuilder();
        if (full || tr > 0) { sb.Append(Dg[tr]).Append(" trăm"); if (ch == 0 && dv > 0) sb.Append(" lẻ"); }
        if (ch > 1) { sb.Append(' ').Append(Dg[ch]).Append(" mươi"); if (dv == 1) sb.Append(" mốt"); else if (dv == 5) sb.Append(" lăm"); else if (dv > 0) sb.Append(' ').Append(Dg[dv]); }
        else if (ch == 1) { sb.Append(" mười"); if (dv == 5) sb.Append(" lăm"); else if (dv > 0) sb.Append(' ').Append(Dg[dv]); }
        else if (dv > 0) sb.Append(' ').Append(Dg[dv]);
        return sb.ToString().Trim();
    }
    /// <summary>Số tiền bằng chữ (VD: 388.800 -> "Ba trăm tám mươi tám nghìn tám trăm đồng chẵn").</summary>
    public static string ToWords(decimal amount)
    {
        long n = (long)Math.Round(amount);
        if (n <= 0) return "Không đồng";
        string[] unit = { "", " nghìn", " triệu", " tỷ" };
        var g = new List<int>();
        while (n > 0) { g.Add((int)(n % 1000)); n /= 1000; }
        var parts = new List<string>();
        for (int i = Math.Min(g.Count - 1, 3); i >= 0; i--)
        {
            if (g[i] == 0) continue;
            bool top = parts.Count == 0;
            parts.Add(Ba(g[i], !top) + unit[i]);
        }
        var r = string.Join(" ", parts).Trim();
        return char.ToUpper(r[0]) + r.Substring(1) + " đồng chẵn";
    }

    public static decimal D(object o) => o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);

    /// <summary>Xuất DataTable ra CSV (UTF-8 có BOM) để Excel mở đúng tiếng Việt.</summary>
    public static void Csv(DataTable dt, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => Q(c.ColumnName))));
        foreach (DataRow r in dt.Rows)
            sb.AppendLine(string.Join(",", r.ItemArray.Select(v =>
                v is DateTime d ? Q(d.ToString("dd/MM/yyyy HH:mm")) : Q(Convert.ToString(v, CultureInfo.InvariantCulture)))));
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }
    static string Q(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
}
