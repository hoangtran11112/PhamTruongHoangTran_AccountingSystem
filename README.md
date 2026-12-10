# 🍕 PizzaPOS – Sales Accounting Information System (Hệ thống thông tin kế toán bán hàng)

> Ứng dụng desktop quản lý bán hàng tại quầy (POS), công nợ, sổ sách kế toán và kho nguyên liệu cho một cửa hàng pizza.
> Đồ án khóa luận tốt nghiệp – \*\*Phạm Trương Hoàng Trân\*\*.

!\[Màn hình bán hàng](docs/screenshots/03-ban-hang.png)

## Điểm nổi bật

* **Bán hàng POS**: chọn món theo nhóm, thanh toán tiền mặt / chuyển khoản / ghi công nợ, in hóa đơn.
* **Hạch toán tự động**: mỗi hóa đơn sinh chứng từ và bút toán doanh thu, thuế GTGT 8%, giá vốn trong **một giao dịch** SQL.
* **Kiểm soát nội bộ tại tầng CSDL**: phân quyền 4 vai trò, mật khẩu băm SHA-256, chặn xóa hóa đơn/chứng từ, bút toán bất biến, hủy hóa đơn bằng bút toán đảo có nhật ký.
* **Quản lý ca \& Z-report**: mở ca, chốt ca, đối chiếu tiền mặt lý thuyết và thực đếm.
* **Công nợ phải thu**: theo dõi theo đối tác (GrabFood, ShopeeFood…) và khách doanh nghiệp, lập phiếu thu có chặn thu vượt dư nợ.
* **Sổ kế toán**: Nhật ký chung, Nhật ký bán hàng, Sổ chi tiết TK 131, Bảng cân đối phát sinh; in RDLC, xuất PDF/Excel.
* **Kho nguyên liệu**: định mức món ăn, trừ nguyên liệu tự động khi bán, nhập kho tính giá vốn bình quân gia quyền, kiểm kê, thẻ kho.
* **Dashboard**: doanh thu theo ngày, cơ cấu doanh thu, top món bán chạy, cảnh báo tồn kho.

## Công nghệ

|Thành phần|Công nghệ|
|-|-|
|Giao diện|C# · .NET 8 · Windows Forms (giao diện tự vẽ, không dùng thư viện UI bên ngoài)|
|Cơ sở dữ liệu|Microsoft SQL Server (T-SQL: stored procedure, trigger, view, table-valued parameter, sequence)|
|Truy cập dữ liệu|Microsoft.Data.SqlClient, truy vấn có tham số|
|Báo cáo|RDLC – ReportViewerCore.WinForms|

## Kiến trúc

```
Windows Forms (C#)  ──►  Stored Procedures / Views  ──►  Bảng dữ liệu
   - Kiểm tra nhập liệu      - Kiểm tra quyền, nghiệp vụ     - CHECK, FK, UNIQUE
   - Hiển thị theo quyền     - Ghi sổ trong 1 transaction    - Trigger chặn xóa/sửa
```

Nghiệp vụ ghi sổ được đặt trong stored procedure để quy tắc kế toán và kiểm soát nội bộ luôn được thực thi, kể cả khi thao tác trực tiếp trên CSDL.

## Ảnh chụp màn hình

|Đăng nhập|Tổng quan|
|-|-|
|!\[](docs/screenshots/01-dang-nhap.png)|!\[](docs/screenshots/02-tong-quan.png)|
|**Hóa đơn \& duyệt hủy**|**Công nợ \& phiếu thu**|
|!\[](docs/screenshots/04-hoa-don.png)|!\[](docs/screenshots/05-cong-no.png)|
|**Sổ sách kế toán**|**Kho nguyên liệu**|
|!\[](docs/screenshots/06-so-sach.png)|!\[](docs/screenshots/07-kho.png)|

## Cài đặt và chạy thử

**Yêu cầu:** Windows 10/11, Visual Studio 2022 (workload *.NET desktop development*), SQL Server Express + SSMS.

1. Clone repo:

```bash
   git clone https://github.com/hoangtran11112/PhamTruongHoangTran\_AccountingSystem.git
   ```

2. Mở SSMS, chạy file `database/PizzaPOS\_database.sql` để tạo CSDL `KLTN\_PhamTruongHoangTran` và dữ liệu mẫu.
3. Mở `src/PizzaPOS/Core.cs`, sửa chuỗi kết nối cho đúng tên SQL Server của máy:

```csharp
   public static string ConnStr =
       @"Server=.\\SQLEXPRESS;Database=KLTN\_PhamTruongHoangTran;Integrated Security=True;TrustServerCertificate=True";
   ```

4. Mở `src/PizzaPOS/PizzaPOS.slnx` bằng Visual Studio, nhấn **F5**.

### Tài khoản dùng thử

|Mã NV|Mật khẩu|Vai trò|
|-|-|-|
|NV01|Admin@2026|Quản lý (toàn quyền)|
|NV06|Sl@202601|Giám sát ca|
|NV04|Kt@202688|Kế toán|
|NV02|Pos@12345|Thu ngân|

## Cấu trúc thư mục

```
PhamTruongHoangTran\_AccountingSystem/
├── database/
│   └── PizzaPOS\_database.sql     # Tạo bảng, ràng buộc, trigger, thủ tục, dữ liệu mẫu
├── docs/
│   └── screenshots/              # Ảnh chụp màn hình
└── src/PizzaPOS/
    ├── Core.cs                   # Kết nối CSDL, phiên đăng nhập, định dạng
    ├── LoginForm.cs, MainForm.cs # Đăng nhập, khung chính, mở/chốt ca
    ├── PosPage.cs                # Bán hàng
    ├── InvoicePage.cs            # Hóa đơn, duyệt hủy
    ├── DebtPage.cs               # Công nợ, phiếu thu
    ├── LedgerPage.cs             # Sổ sách kế toán
    ├── MenuPage.cs, KhoPage.cs   # Thực đơn, kho nguyên liệu
    └── Reports/\*.rdlc            # Mẫu in hóa đơn, sổ kế toán
```

## Ghi chú

Đây là dự án học tập. Tên thương hiệu, đối tác và toàn bộ dữ liệu trong CSDL mẫu chỉ dùng để minh họa, không phải dữ liệu thật và không liên kết với bất kỳ doanh nghiệp nào.

## Tác giả

**Phạm Trương Hoàng Trân** – Sinh viên Khoa Khoa học Dữ liệu, Trường Đại học Tài chính – Marketing
Email: phamtruonghoangtran11@gmail.com 

