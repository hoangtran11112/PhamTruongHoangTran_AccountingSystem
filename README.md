# 🍕 PizzaPOS – Sales Accounting Information System (Hệ thống thông tin kế toán bán hàng)

> Ứng dụng desktop quản lý bán hàng tại quầy (POS), công nợ, sổ sách kế toán và kho nguyên liệu cho một cửa hàng pizza.
> Đồ án khóa luận tốt nghiệp – **Phạm Trương Hoàng Trân**.

![Tổng quan](docs/screenshots/GD%20T%E1%BB%95ng%20Quan.png)

## Điểm nổi bật

* **Bán hàng POS**: chọn món theo nhóm, thanh toán tiền mặt / chuyển khoản / ghi công nợ, in hóa đơn.
* **Hạch toán tự động**: mỗi hóa đơn sinh chứng từ và bút toán doanh thu, thuế GTGT 8%, giá vốn trong **một giao dịch** SQL.
* **Kiểm soát nội bộ tại tầng CSDL**: phân quyền 4 vai trò, mật khẩu băm SHA-256, chặn xóa hóa đơn/chứng từ, bút toán bất biến, hủy hóa đơn bằng bút toán đảo có nhật ký.
* **Quản lý ca & Z-report**: mở ca, chốt ca, đối chiếu tiền mặt lý thuyết và thực đếm.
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

| | |
|---|---|
| **Đăng nhập** | **Tổng quan (Dashboard)** |
| ![Đăng nhập](docs/screenshots/GD%20%C4%90%C4%83ng%20Nh%E1%BA%ADp.png) | ![Tổng quan (Dashboard)](docs/screenshots/GD%20T%E1%BB%95ng%20Quan.png) |
| **Hóa đơn & duyệt hủy** | **Phiếu hóa đơn sau thanh toán** |
| ![Hóa đơn & duyệt hủy](docs/screenshots/GD%20H%C3%B3a%20%C4%91%C6%A1n%20b%C3%A1n%20h%C3%A0ng.png) | ![Phiếu hóa đơn sau thanh toán](docs/screenshots/GD%20H%C3%B3a%20%C4%91%C6%A1n.png) |
| **Công nợ & phiếu thu** | **Sổ sách kế toán** |
| ![Công nợ & phiếu thu](docs/screenshots/GD%20C%C3%B4ng%20n%E1%BB%A3%2C%20Phi%E1%BA%BFu%20thu.png) | ![Sổ sách kế toán](docs/screenshots/GD%20S%E1%BB%95%20s%C3%A1ch%20k%E1%BA%BF%20to%C3%A1n.png) |
| **Thực đơn & tồn kho** | **Kho nguyên liệu – nhà cung cấp** |
| ![Thực đơn & tồn kho](docs/screenshots/GD%20Th%E1%BB%B1c%20%C4%91%C6%A1n%20m%C3%B3n.png) | ![Kho nguyên liệu – nhà cung cấp](docs/screenshots/GD%20Kho%20Nguy%C3%AAn%20Li%E1%BB%87u.png) |
| **Phiếu nhập kho** | **Thẻ kho** |
| ![Phiếu nhập kho](docs/screenshots/GD%20Phi%E1%BA%BFu%20Nh%E1%BA%ADp%20Kho.png) | ![Thẻ kho](docs/screenshots/GD%20Th%E1%BA%BB%20Kho.png) |
| **Hóa đơn in RDLC** | **Sổ Nhật ký chung (RDLC)** |
| ![Hóa đơn in RDLC](docs/screenshots/H%C3%B3a%20%C4%91%C6%A1n%20b%C3%A1n%20h%C3%A0ng%20RDLC.png) | ![Sổ Nhật ký chung (RDLC)](docs/screenshots/S%E1%BB%95%20NKC.png) |
| **Bảng cân đối số phát sinh** | **Sổ chi tiết TK 131 xuất Excel** |
| ![Bảng cân đối số phát sinh](docs/screenshots/B%E1%BA%A3ng%20CDPS.png) | ![Sổ chi tiết TK 131 xuất Excel](docs/screenshots/SO%20131.png) |

## Cài đặt và chạy thử

**Yêu cầu:** Windows 10/11, Visual Studio 2022 (workload *.NET desktop development*), SQL Server Express + SSMS.

1. Clone repo:

```bash
   git clone https://github.com/hoangtran11112/PhamTruongHoangTran_AccountingSystem.git
   ```

2. Mở SSMS, chạy file `database/PizzaPOS_database.sql` để tạo CSDL `KLTN_PhamTruongHoangTran` và dữ liệu mẫu.
3. Mở `src/PizzaPOS/Core.cs`, sửa chuỗi kết nối cho đúng tên SQL Server của máy:

```csharp
   public static string ConnStr =
       @"Server=.\SQLEXPRESS;Database=KLTN_PhamTruongHoangTran;Integrated Security=True;TrustServerCertificate=True";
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
PhamTruongHoangTran_AccountingSystem/
├── database/
│   └── PizzaPOS_database.sql     # Tạo bảng, ràng buộc, trigger, thủ tục, dữ liệu mẫu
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
    └── Reports/*.rdlc            # Mẫu in hóa đơn, sổ kế toán
```

## Ghi chú

Đây là dự án học tập. Tên thương hiệu, đối tác và toàn bộ dữ liệu trong CSDL mẫu chỉ dùng để minh họa, không phải dữ liệu thật và không liên kết với bất kỳ doanh nghiệp nào.

## Tác giả

**Phạm Trương Hoàng Trân** – Sinh viên Khoa Khoa học Dữ liệu, Trường Đại học Tài chính – Marketing
Email: phamtruonghoangtran11@gmail.com 

