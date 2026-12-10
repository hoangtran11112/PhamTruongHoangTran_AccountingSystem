
CREATE database KLTN_PhamTruongHoangTran
USE KLTN_PhamTruongHoangTran;
GO


-- =========================================================================
-- BƯỚC 1: TẠO 16 BẢNG CƠ SỞ DỮ LIỆU
-- =========================================================================

CREATE TABLE NHOM_QUYEN (
    MaNhomQuyen VARCHAR(10) PRIMARY KEY,
    TenNhomQuyen NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(200) NULL
);
GO

CREATE TABLE NHAN_VIEN (
    MaNhanVien VARCHAR(10) PRIMARY KEY,
    TenNhanVien NVARCHAR(100) NOT NULL,
    MatKhau VARCHAR(50) NOT NULL,
    MaNhomQuyen VARCHAR(10) NOT NULL,
    CONSTRAINT FK_NhanVien_NhomQuyen FOREIGN KEY (MaNhomQuyen) REFERENCES NHOM_QUYEN(MaNhomQuyen)
);
GO

CREATE TABLE CA_LAM_VIEC (
    MaCa VARCHAR(10) PRIMARY KEY,
    ThoiGianMo DATETIME NOT NULL DEFAULT GETDATE(),
    ThoiGianDong DATETIME NULL,
    TienMatDauCa DECIMAL(18, 2) NOT NULL DEFAULT 0 CHECK (TienMatDauCa >= 0),
    TongThuThucTe DECIMAL(18, 2) NULL CHECK (TongThuThucTe >= 0),
    MaNhanVien VARCHAR(10) NOT NULL,
    CONSTRAINT FK_CaLamViec_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NHAN_VIEN(MaNhanVien)
);
GO

CREATE TABLE LOAI_MON_AN (
    MaLoai VARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE MON_AN (
    MaMonAn VARCHAR(10) PRIMARY KEY,
    TenMonAn NVARCHAR(100) NOT NULL,
    DonGiaBan DECIMAL(18, 2) NOT NULL CHECK (DonGiaBan >= 0),
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    MaLoai VARCHAR(10) NOT NULL,
    CONSTRAINT FK_MonAn_LoaiMonAn FOREIGN KEY (MaLoai) REFERENCES LOAI_MON_AN(MaLoai)
);
GO

CREATE TABLE TAI_KHOAN (
    MaTK1 VARCHAR(10) PRIMARY KEY,
    TenTK1 NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE TIEU_KHOAN (
    MaTK2 VARCHAR(10) PRIMARY KEY,
    TenTK2 NVARCHAR(100) NOT NULL,
    MaTK1 VARCHAR(10) NOT NULL,
    CONSTRAINT FK_TieuKhoan_TaiKhoan FOREIGN KEY (MaTK1) REFERENCES TAI_KHOAN(MaTK1)
);
GO

CREATE TABLE TIET_KHOAN (
    MaTK3 VARCHAR(15) PRIMARY KEY,
    TenTK3 NVARCHAR(100) NOT NULL,
    MaTK2 VARCHAR(10) NOT NULL,
    CONSTRAINT FK_TietKhoan_TieuKhoan FOREIGN KEY (MaTK2) REFERENCES TIEU_KHOAN(MaTK2)
);
GO

CREATE TABLE SO_DU_DAU (
    NgayDK DATE NOT NULL,
    MaTK3 VARCHAR(15) NOT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    DuNo DECIMAL(18, 2) NOT NULL DEFAULT 0 CHECK (DuNo >= 0),
    DuCo DECIMAL(18, 2) NOT NULL DEFAULT 0 CHECK (DuCo >= 0),
    CONSTRAINT PK_SoDuDau PRIMARY KEY (NgayDK, MaTK3),
    CONSTRAINT FK_SoDuDau_TietKhoan FOREIGN KEY (MaTK3) REFERENCES TIET_KHOAN(MaTK3)
);
GO

CREATE TABLE KHACHHANG_DOITAC (
    MaDoiTac VARCHAR(10) PRIMARY KEY,
    TenDoiTac NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    MaTK3 VARCHAR(15) NOT NULL,
    CONSTRAINT FK_DoiTac_TietKhoan FOREIGN KEY (MaTK3) REFERENCES TIET_KHOAN(MaTK3)
);
GO

CREATE TABLE LOAI_CHUNG_TU (
    MaLCT VARCHAR(10) PRIMARY KEY,
    TenLCT NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE CHUNG_TU (
    MaCT VARCHAR(15) PRIMARY KEY,
    NgayCT DATETIME NOT NULL DEFAULT GETDATE(),
    NoiDung NVARCHAR(250) NULL,
    MaLCT VARCHAR(10) NOT NULL,
    CONSTRAINT FK_ChungTu_LoaiCT FOREIGN KEY (MaLCT) REFERENCES LOAI_CHUNG_TU(MaLCT)
);
GO

CREATE TABLE HOA_DON (
    MaHoaDon VARCHAR(15) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chờ thanh toán',
    MaNhanVien VARCHAR(10) NOT NULL,
    MaCa VARCHAR(10) NOT NULL,
    MaDoiTac VARCHAR(10) NULL,
    MaCT VARCHAR(15) NULL,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NHAN_VIEN(MaNhanVien),
    CONSTRAINT FK_HoaDon_CaLamViec FOREIGN KEY (MaCa) REFERENCES CA_LAM_VIEC(MaCa),
    CONSTRAINT FK_HoaDon_DoiTac FOREIGN KEY (MaDoiTac) REFERENCES KHACHHANG_DOITAC(MaDoiTac),
    CONSTRAINT FK_HoaDon_ChungTu FOREIGN KEY (MaCT) REFERENCES CHUNG_TU(MaCT)
);
GO

CREATE TABLE CHI_TIET_HOA_DON (
    MaHoaDon VARCHAR(15) NOT NULL,
    MaMonAn VARCHAR(10) NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHoaDon, MaMonAn),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HOA_DON(MaHoaDon),
    CONSTRAINT FK_CTHD_MonAn FOREIGN KEY (MaMonAn) REFERENCES MON_AN(MaMonAn)
);
GO

CREATE TABLE PHIEU_THU (
    MaPhieuThu VARCHAR(15) PRIMARY KEY,
    NgayThu DATETIME NOT NULL DEFAULT GETDATE(),
    SoTienThu DECIMAL(18, 2) NOT NULL CHECK (SoTienThu > 0),
    HinhThuc NVARCHAR(100) NOT NULL,
    MaNhanVien VARCHAR(10) NOT NULL,
    MaDoiTac VARCHAR(10) NULL,
    MaCT VARCHAR(15) NULL,
    CONSTRAINT FK_PhieuThu_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NHAN_VIEN(MaNhanVien),
    CONSTRAINT FK_PhieuThu_DoiTac FOREIGN KEY (MaDoiTac) REFERENCES KHACHHANG_DOITAC(MaDoiTac),
    CONSTRAINT FK_PhieuThu_ChungTu FOREIGN KEY (MaCT) REFERENCES CHUNG_TU(MaCT)
);
GO

CREATE TABLE BUT_TOAN (
    MaBT VARCHAR(15) PRIMARY KEY,
    DienGiai NVARCHAR(250) NULL,
    SoTien DECIMAL(18, 2) NOT NULL CHECK (SoTien > 0),
    TKNo VARCHAR(15) NOT NULL,
    TKCo VARCHAR(15) NOT NULL,
    MaCT VARCHAR(15) NOT NULL,
    CONSTRAINT FK_ButToan_TKNo FOREIGN KEY (TKNo) REFERENCES TIET_KHOAN(MaTK3),
    CONSTRAINT FK_ButToan_TKCo FOREIGN KEY (TKCo) REFERENCES TIET_KHOAN(MaTK3),
    CONSTRAINT FK_ButToan_ChungTu FOREIGN KEY (MaCT) REFERENCES CHUNG_TU(MaCT)
);
GO
CREATE TABLE dbo.NHA_CUNG_CAP (
    MaNCC       VARCHAR(10)   NOT NULL CONSTRAINT PK_NCC PRIMARY KEY,
    TenNCC      NVARCHAR(150) NOT NULL,
    NguoiLienHe NVARCHAR(100) NULL,
    DienThoai   VARCHAR(15)   NULL,
    Email       VARCHAR(100)  NULL,
    DiaChi      NVARCHAR(250) NULL,
    MaSoThue    VARCHAR(14)   NULL,
    NhomHang    NVARCHAR(100) NULL,
    NgungHopTac BIT NOT NULL CONSTRAINT DF_NCC_Ngung DEFAULT 0,
    CONSTRAINT CK_NCC_DT CHECK (DienThoai IS NULL OR (DienThoai NOT LIKE '%[^0-9]%' AND LEN(DienThoai) BETWEEN 8 AND 15)),
    CONSTRAINT CK_NCC_Email CHECK (Email IS NULL OR Email LIKE '%_@__%.__%')
);
CREATE TABLE dbo.NGUYEN_LIEU (
    MaNL        VARCHAR(10)   NOT NULL CONSTRAINT PK_NL PRIMARY KEY,
    TenNL       NVARCHAR(100) NOT NULL,
    DonViTinh   NVARCHAR(20)  NOT NULL,
    NhomNL      NVARCHAR(50)  NULL,
    SoLuongTon  DECIMAL(18,3) NOT NULL CONSTRAINT DF_NL_Ton DEFAULT 0 CONSTRAINT CK_NL_Ton CHECK (SoLuongTon >= 0),
    TonToiThieu DECIMAL(18,3) NOT NULL CONSTRAINT DF_NL_Min DEFAULT 0 CONSTRAINT CK_NL_Min CHECK (TonToiThieu >= 0),
    GiaVon      DECIMAL(18,2) NOT NULL CONSTRAINT DF_NL_Gia DEFAULT 0 CONSTRAINT CK_NL_Gia CHECK (GiaVon >= 0),  -- giá bình quân gia quyền / 1 đơn vị
    MaNCC       VARCHAR(10)   NULL CONSTRAINT FK_NL_NCC REFERENCES dbo.NHA_CUNG_CAP(MaNCC)                      -- nhà cung cấp chính
);
CREATE TABLE dbo.DINH_MUC (            -- lượng nguyên liệu cho 1 PHẦN món
    MaMonAn VARCHAR(10)   NOT NULL CONSTRAINT FK_DM_Mon REFERENCES dbo.MON_AN(MaMonAn),
    MaNL    VARCHAR(10)   NOT NULL CONSTRAINT FK_DM_NL  REFERENCES dbo.NGUYEN_LIEU(MaNL),
    SoLuong DECIMAL(18,4) NOT NULL CONSTRAINT CK_DM_SL CHECK (SoLuong > 0),
    CONSTRAINT PK_DM PRIMARY KEY (MaMonAn, MaNL)
);
CREATE TABLE dbo.PHIEU_NHAP_KHO (
    MaPN       VARCHAR(15)   NOT NULL CONSTRAINT PK_PN PRIMARY KEY,
    NgayNhap   DATETIME      NOT NULL CONSTRAINT DF_PN_Ngay DEFAULT GETDATE(),
    MaNCC      VARCHAR(10)   NOT NULL CONSTRAINT FK_PN_NCC REFERENCES dbo.NHA_CUNG_CAP(MaNCC),
    MaNhanVien VARCHAR(10)   NOT NULL CONSTRAINT FK_PN_NV  REFERENCES dbo.NHAN_VIEN(MaNhanVien),
    GhiChu     NVARCHAR(200) NULL,
    TongTien   DECIMAL(18,2) NOT NULL CONSTRAINT DF_PN_Tong DEFAULT 0
);
CREATE TABLE dbo.CHI_TIET_NHAP_KHO (
    MaPN      VARCHAR(15)   NOT NULL CONSTRAINT FK_CTPN_PN REFERENCES dbo.PHIEU_NHAP_KHO(MaPN),
    MaNL      VARCHAR(10)   NOT NULL CONSTRAINT FK_CTPN_NL REFERENCES dbo.NGUYEN_LIEU(MaNL),
    SoLuong   DECIMAL(18,3) NOT NULL CONSTRAINT CK_CTPN_SL CHECK (SoLuong > 0),
    DonGia    DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTPN_DG CHECK (DonGia >= 0),
    ThanhTien AS (SoLuong * DonGia) PERSISTED,
    CONSTRAINT PK_CTPN PRIMARY KEY (MaPN, MaNL)
);
CREATE TABLE dbo.NHAT_KY_KHO_NL (      -- thẻ kho: mọi biến động đều có dấu vết
    MaLog        BIGINT IDENTITY(1,1) CONSTRAINT PK_NK_KHO PRIMARY KEY,
    ThoiGian     DATETIME      NOT NULL CONSTRAINT DF_NK_TG DEFAULT GETDATE(),
    MaNL         VARCHAR(10)   NOT NULL CONSTRAINT FK_NK_NL REFERENCES dbo.NGUYEN_LIEU(MaNL),
    LoaiBienDong VARCHAR(20)   NOT NULL CONSTRAINT CK_NK_LOAI CHECK (LoaiBienDong IN ('TON_DAU','NHAP_KHO','XUAT_BAN','HOAN_HUY','KIEM_KE')),
    SoLuong      DECIMAL(18,4) NOT NULL,                       -- có dấu: nhập (+), xuất (-)
    MaHoaDon     VARCHAR(15)   NULL CONSTRAINT FK_NK_HD REFERENCES dbo.HOA_DON(MaHoaDon),
    MaPN         VARCHAR(15)   NULL CONSTRAINT FK_NK_PN REFERENCES dbo.PHIEU_NHAP_KHO(MaPN),
    MaNhanVien   VARCHAR(10)   NULL CONSTRAINT FK_NK_NV REFERENCES dbo.NHAN_VIEN(MaNhanVien),
    GhiChu       NVARCHAR(200) NULL
);
-- =========================================================================
-- BƯỚC 2: NHẬP DỮ LIỆU MẪU THỰC TẾ (28/09/2026 - 06/12/2026)
-- =========================================================================

INSERT INTO NHOM_QUYEN (MaNhomQuyen, TenNhomQuyen, MoTa) VALUES
('ADMIN',   N'Cửa hàng trưởng',          N'Toàn quyền quản trị hệ thống, cấu hình danh mục và phân quyền'),
('GIAMSAT', N'Giám sát ca (Shift Lead)', N'Quản lý mở/đóng ca làm việc và kiểm soát doanh thu ca'),
('THUNGAN', N'Nhân viên Thu ngân',       N'Lập đơn hàng POS, xuất hóa đơn và thu tiền tại quầy'),
('KETOAN',  N'Kế toán bán hàng',         N'Đối soát chứng từ, lập phiếu thu công nợ và kết xuất sổ sách');
GO

INSERT INTO NHAN_VIEN (MaNhanVien, TenNhanVien, MatKhau, MaNhomQuyen) VALUES
('NV01', N'Bùi Xuân Sơn',     'Admin@2026', 'ADMIN'),
('NV02', N'Phạm Trương Hoàng Trân',  'Pos@12345',  'THUNGAN'),
('NV03', N'Lê Hoàng Nam',         'Pos@12345',  'THUNGAN'),
('NV04', N'Đặng Ngọc Mai Anh',    'Kt@202688',  'KETOAN'),
('NV05', N'Võ Minh Tuấn',         'Pos@12345',  'THUNGAN'),
('NV06', N'Phạm Thị Hồng Nhung',  'Sl@202601',  'GIAMSAT'),
('NV07', N'Bùi Quốc Bảo',         'Pos@12345',  'THUNGAN');
GO

INSERT INTO CA_LAM_VIEC (MaCa, ThoiGianMo, ThoiGianDong, TienMatDauCa, TongThuThucTe, MaNhanVien) VALUES
('CA260928S', '2026-09-28 08:00:00', '2026-09-28 15:00:00', 2000000, 2388800, 'NV02'),
('CA260928C', '2026-09-28 15:00:00', '2026-09-28 22:30:00', 2000000, 2000000, 'NV03'),
('CA260930C', '2026-09-30 15:00:00', '2026-09-30 22:30:00', 2000000, 2000000, 'NV05'),
('CA261005S', '2026-10-05 08:00:00', '2026-10-05 15:00:00', 2000000, 2000000, 'NV02'),
('CA261012C', '2026-10-12 15:00:00', '2026-10-12 22:30:00', 2000000, 2669600, 'NV03'),
('CA261020S', '2026-10-20 08:00:00', '2026-10-20 15:00:00', 2000000, 2000000, 'NV02'),
('CA261020C', '2026-10-20 15:00:00', '2026-10-20 22:30:00', 2000000, 2540000, 'NV05'),
('CA261104S', '2026-11-04 08:00:00', '2026-11-04 15:00:00', 2000000, 2000000, 'NV07'),
('CA261111S', '2026-11-11 08:00:00', '2026-11-11 15:00:00', 2000000, 2000000, 'NV02'),
('CA261111C', '2026-11-11 15:00:00', '2026-11-11 22:30:00', 2000000, 2324000, 'NV03'),
('CA261120S', '2026-11-20 08:00:00', '2026-11-20 15:00:00', 2000000, 2000000, 'NV02'),
('CA261120C', '2026-11-20 15:00:00', '2026-11-20 22:30:00', 2000000, 2648000, 'NV05'),
('CA261128C', '2026-11-28 15:00:00', '2026-11-28 22:30:00', 2000000, 2000000, 'NV03'),
('CA261202S', '2026-12-02 08:00:00', '2026-12-02 15:00:00', 2000000, 2000000, 'NV02'),
('CA261205C', '2026-12-05 15:00:00', '2026-12-05 22:30:00', 2000000, 2000000, 'NV07'),
('CA261206S', '2026-12-06 08:00:00', NULL,                  2000000, NULL,    'NV02');
GO

INSERT INTO LOAI_MON_AN (MaLoai, TenLoai) VALUES
('PIZZA_HS', N'Pizza Hải Sản Cao Cấp'),
('PIZZA_TT', N'Pizza Truyền Thống & Thập Cẩm'),
('MIY_COM',  N'Mì Ý & Cơm Đút Lò'),
('KHAIVI',   N'Khai Vị & Gà Nướng'),
('SALAD',    N'Salad Tươi'),
('THUCUONG', N'Thức Uống Đóng Lon / Chai');
GO

INSERT INTO MON_AN (MaMonAn, TenMonAn, DonGiaBan, SoLuongTon, MaLoai) VALUES
('PZ01', N'Pizza Hải Sản Pesto Xanh (Cỡ Vừa)',        250000, 40,  'PIZZA_HS'),
('PZ02', N'Pizza Hải Sản Cocktail (Cỡ Lớn)',          320000, 32,  'PIZZA_HS'),
('PZ03', N'Pizza Hải Sản Cao Cấp (Cỡ Lớn)',           340000, 28,  'PIZZA_HS'),
('PZ04', N'Pizza Aloha (Cỡ Vừa)',                     200000, 45,  'PIZZA_TT'),
('PZ05', N'Pizza Thịt Nguội & Nấm (Cỡ Vừa)',          200000, 42,  'PIZZA_TT'),
('PZ06', N'Pizza Pepperoni (Cỡ Nhỏ)',                 150000, 48,  'PIZZA_TT'),
('PZ07', N'Pizza Phô Mai Hảo Hạng (Cỡ Vừa)',          190000, 38,  'PIZZA_TT'),
('MY01', N'Mì Ý Hải Sản Sốt Cà Chua',                 140000, 35,  'MIY_COM'),
('MY02', N'Mì Ý Cay Hải Sản',                         150000, 30,  'MIY_COM'),
('MY03', N'Mì Ý Thịt Bằm Sốt Cà Chua',                120000, 42,  'MIY_COM'),
('MY04', N'Cơm Đút Lò Hải Sản Phô Mai',               150000, 26,  'MIY_COM'),
('KV01', N'Cánh Gà Nướng BBQ (6 miếng)',              120000, 50,  'KHAIVI'),
('KV02', N'Gà Giòn Xốt Hàn Quốc (6 miếng)',           130000, 45,  'KHAIVI'),
('KV03', N'Khoai Tây Chiên Giòn',                      60000, 80,  'KHAIVI'),
('KV04', N'Bánh Mì Bơ Tỏi Nướng Giòn',                 45000, 85,  'KHAIVI'),
('KV05', N'Mực Vòng Chiên Giòn',                       95000, 38,  'KHAIVI'),
('SL01', N'Salad Da Cá Hồi Giòn',                     110000, 22,  'SALAD'),
('SL02', N'Salad Trộn Dầu Giấm',                       75000, 32,  'SALAD'),
('TU01', N'Pepsi Lon 320ml',                           25000, 220, 'THUCUONG'),
('TU02', N'7Up Lon 320ml',                             25000, 170, 'THUCUONG'),
('TU03', N'Mirinda Soda Kem Lon 320ml',                25000, 145, 'THUCUONG'),
('TU04', N'Trà Ô Long Tea+ Plus Chai 450ml',           30000, 150, 'THUCUONG'),
('TU05', N'Nước Tinh Khiết Aquafina Chai 500ml',       20000, 190, 'THUCUONG');
GO
INSERT INTO dbo.MON_AN (MaMonAn, TenMonAn, DonGiaBan, SoLuongTon, MaLoai)
SELECT m.MaMonAn, m.TenMonAn, m.DonGiaBan, m.SoLuongTon, m.MaLoai
FROM (VALUES
    -- PIZZA HẢI SẢN
    ('PZ08', N'Pizza Hải Sản Nhiệt Đới',                          175000, 30, 'PIZZA_HS'),
    ('PZ09', N'Pizza Tôm Bơ Tỏi',                                 175000, 28, 'PIZZA_HS'),
    ('PZ10', N'Pizza Croissant Hải Sản Pesto Xanh',                295000, 20, 'PIZZA_HS'),
    ('PZ11', N'Pizza Croissant Hải Sản Nhiệt Đới',                 285000, 20, 'PIZZA_HS'),

    -- PIZZA TRUYỀN THỐNG VÀ THẬP CẨM
    ('PZ12', N'Pizza Gà Nướng Dứa',                               145000, 35, 'PIZZA_TT'),
    ('PZ13', N'Pizza Xúc Xích Ý',                                 145000, 35, 'PIZZA_TT'),
    ('PZ14', N'Pizza Gà Nướng 3 Vị',                               165000, 28, 'PIZZA_TT'),
    ('PZ15', N'Pizza 5 Loại Thịt Đặc Biệt',                        165000, 26, 'PIZZA_TT'),

    -- MỲ Ý VÀ NUI BỎ LÒ
    ('MY05', N'Mỳ Ý Gà BBQ Hạt Điều Xốt Kem',                     145000, 26, 'MIY_COM'),
    ('MY06', N'Mỳ Ý Pesto',                                       155000, 24, 'MIY_COM'),
    ('MY07', N'Mỳ Ý Hải Sản Xốt Kem Chanh',                        155000, 22, 'MIY_COM'),
    ('MY08', N'Mỳ Ý Nghêu Xốt Cay',                               145000, 24, 'MIY_COM'),
    ('MY09', N'Mỳ Ý Cay Với Xúc Xích',                             135000, 30, 'MIY_COM'),
    ('MY10', N'Mỳ Ý Giăm Bông Và Nấm Với Xốt Kem',                  135000, 30, 'MIY_COM'),
    ('MY11', N'Mỳ Ý Tôm Xốt Kem Cà Chua',                          145000, 26, 'MIY_COM'),
    ('MY12', N'Mỳ Ý Chay Xốt Marinara',                           135000, 20, 'MIY_COM'),
    ('MY13', N'Nui Bỏ Lò Phô Mai Gà Bơ Tỏi Xốt Kem',                 90000, 24, 'MIY_COM'),
    ('MY14', N'Nui Bỏ Lò Phô Mai Rau Củ Xốt Kem',                    90000, 20, 'MIY_COM'),

    -- KHAI VỊ VÀ MÓN GÀ
    ('KV06', N'Khai Vị Tổng Hợp (Cánh Gà Nướng BBQ)',               185000, 28, 'KHAIVI'),
    ('KV07', N'Khai Vị Tổng Hợp (Cánh Gà Tẩm Bột Chiên Giòn)',       185000, 28, 'KHAIVI'),
    ('KV08', N'Cánh Gà Nướng BBQ (10 miếng)',                       205000, 24, 'KHAIVI'),
    ('KV09', N'Cánh Gà Tẩm Bột Chiên Giòn (6 miếng)',                155000, 35, 'KHAIVI'),
    ('KV10', N'Gà Giòn Xốt Bơ Tỏi (2 miếng)',                        135000, 30, 'KHAIVI'),
    ('KV11', N'Gà Giòn Xốt Tương Tỏi (5 miếng)',                     275000, 18, 'KHAIVI'),
    ('KV12', N'Gà Nướng BBQ Vắt Chanh (2 miếng)',                    135000, 28, 'KHAIVI'),
    ('KV13', N'Gà Popcorn',                                       105000, 36, 'KHAIVI'),
    ('KV14', N'Bánh Kẹp Nướng Mexico',                            135000, 24, 'KHAIVI'),
    ('KV15', N'Tôm Bơ Tỏi Và Bánh Mì Nướng',                       135000, 22, 'KHAIVI'),

    -- SALAD
    ('SL03', N'Salad Tôm Xốt Kem Chanh',                           105000, 18, 'SALAD'),
    ('SL04', N'Salad Gà Giòn Không Xương',                         105000, 22, 'SALAD'),
    ('SL05', N'Salad Đặc Sắc',                                     95000, 24, 'SALAD'),
    ('SL06', N'Salad Trộn Xốt Caesar',                             95000, 24, 'SALAD'),

    -- THỨC UỐNG
    ('TU06', N'Trà Chanh Yuzu TEA+ (Chai)',                         30000, 100, 'THUCUONG'),
    ('TU07', N'Pepsi Chai 1,5 Lít',                                50000,  60, 'THUCUONG'),
    ('TU08', N'7Up Chai 1,5 Lít',                                  50000,  55, 'THUCUONG'),
    ('TU09', N'Pepsi Không Đường',                                 30000, 100, 'THUCUONG'),
    ('TU10', N'Pepsi Không Đường Vị Chanh',                         30000,  90, 'THUCUONG')
) AS m (MaMonAn, TenMonAn, DonGiaBan, SoLuongTon, MaLoai)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.MON_AN AS a
    WHERE a.MaMonAn = m.MaMonAn
);


INSERT INTO TAI_KHOAN (MaTK1, TenTK1) VALUES
('111', N'Tiền mặt'),
('112', N'Tiền gửi Ngân hàng'),
('131', N'Phải thu của khách hàng'),
('155', N'Thành phẩm'),
('156', N'Hàng hóa'),
('333', N'Thuế và các khoản phải nộp Nhà nước'),
('511', N'Doanh thu bán hàng và cung cấp dịch vụ'),
('632', N'Giá vốn hàng bán');
GO

INSERT INTO TIEU_KHOAN (MaTK2, TenTK2, MaTK1) VALUES
('1111', N'Tiền Việt Nam tại quỹ',                    '111'),
('1121', N'Tiền Việt Nam tại ngân hàng',              '112'),
('1311', N'Phải thu khách hàng và đối tác giao hàng', '131'),
('1551', N'Thành phẩm món ăn chế biến tại bếp',       '155'),
('1561', N'Hàng hóa đồ uống đóng gói sẵn',            '156'),
('3331', N'Thuế giá trị gia tăng phải nộp',           '333'),
('5111', N'Doanh thu bán hàng hóa, thành phẩm',       '511'),
('6321', N'Giá vốn hàng hóa, thành phẩm đã bán',      '632');
GO

INSERT INTO TIET_KHOAN (MaTK3, TenTK3, MaTK2) VALUES
('1111-TMAT',     N'Tiền mặt tại quỹ cửa hàng',                  '1111'),
('1121-VCB',      N'Tiền gửi NH Vietcombank - CN TP.HCM',        '1121'),
('1121-POS',      N'Tiền thanh toán qua máy quẹt thẻ / QR Pay',  '1121'),
('1311-GRAB',     N'Phải thu đối tác GrabFood',                  '1311'),
('1311-SHOPEE',   N'Phải thu đối tác ShopeeFood',                '1311'),
('1311-XANHSM',   N'Phải thu đối tác Xanh SM Ngon',              '1311'),
('1311-BEFOOD',   N'Phải thu đối tác BeFood',                    '1311'),
('1311-VIETHUNG', N'Phải thu Công ty TNHH TM Việt Hưng',         '1311'),
('1311-MINHLONG', N'Phải thu Công ty CP ĐT XD Minh Long',        '1311'),
('1311-ACHAU',    N'Phải thu Trung tâm Anh ngữ Á Châu',          '1311'),
('1551-BEP',      N'Thành phẩm món ăn chế biến tại bếp',         '1551'),
('1561-NUOC',     N'Hàng hóa nước giải khát đóng gói',           '1561'),
('33311',         N'Thuế GTGT đầu ra phải nộp',                  '3331'),
('5111-PIZZA',    N'Doanh thu bán Pizza và món ăn chế biến',     '5111'),
('5111-NUOC',     N'Doanh thu bán thức uống',                    '5111'),
('6321-GVON',     N'Giá vốn món ăn và thức uống xuất bán',       '6321');
GO

INSERT INTO SO_DU_DAU (NgayDK, MaTK3, SoLuongTon, DuNo, DuCo) VALUES
('2026-09-28', '1111-TMAT',   0,   18500000, 0),
('2026-09-28', '1121-VCB',    0,   92000000, 0),
('2026-09-28', '1311-GRAB',   0,    4250000, 0),
('2026-09-28', '1311-SHOPEE', 0,    3180000, 0),
('2026-09-28', '1311-XANHSM', 0,    1500000, 0),
('2026-09-28', '1311-BEFOOD', 0,     850000, 0),
('2026-09-28', '1551-BEP',    765, 48500000, 0),
('2026-09-28', '1561-NUOC',   930, 10400000, 0);
GO

INSERT INTO KHACHHANG_DOITAC (MaDoiTac, TenDoiTac, DienThoai, Email, MaTK3) VALUES
('DT_GRAB',   N'Công ty TNHH Grab (GrabFood)',                    '02871087108', 'merchant.vn@grab.com',    '1311-GRAB'),
('DT_SHOPEE', N'Công ty CP Foody (ShopeeFood)',                   '19002042',    'hotro@shopeefood.vn',     '1311-SHOPEE'),
('DT_XANHSM', N'Công ty CP Di chuyển Xanh và Thông minh (XanhSM)', '19002088',    'cskh@xanhsm.com',         '1311-XANHSM'),
('DT_BEFOOD', N'Công ty CP Be Group (BeFood)',                    '1900232345',  'hotro@be.com.vn',         '1311-BEFOOD'),
('KH_DN01',   N'Công ty TNHH Thương mại Việt Hưng',               '0909123456',  'ketoan@viethungcorp.vn',  '1311-VIETHUNG'),
('KH_DN02',   N'Công ty CP Đầu tư Xây dựng Minh Long',            '0918456789',  'tckt@minhlongconst.vn',   '1311-MINHLONG'),
('KH_DN03',   N'Trung tâm Anh ngữ Quốc tế Á Châu',                '02838112233', 'admin@achauenglish.edu.vn','1311-ACHAU');
GO

INSERT INTO LOAI_CHUNG_TU (MaLCT, TenLCT) VALUES
('HDBH', N'Hóa đơn bán hàng'),
('PT',   N'Phiếu thu tiền mặt / Báo Có ngân hàng'),
('PKT',  N'Phiếu kế toán (Kết chuyển giá vốn xuất kho)');
GO

INSERT INTO CHUNG_TU (MaCT, NgayCT, NoiDung, MaLCT) VALUES
('CT_HD01', '2026-09-28 11:45:00', N'Bán hàng Dine-in (Tiền mặt) - HĐ26092801',             'HDBH'),
('CT_GV01', '2026-09-28 11:45:00', N'Giá vốn xuất kho theo hóa đơn HĐ26092801',             'PKT'),
('CT_HD02', '2026-09-28 19:20:00', N'Bán hàng Delivery qua GrabFood - HĐ26092802',          'HDBH'),
('CT_GV02', '2026-09-28 19:20:00', N'Giá vốn xuất kho theo hóa đơn HĐ26092802',             'PKT'),
('CT_HD03', '2026-09-30 18:30:00', N'Bán hàng Take-away (QR/POS) - HĐ26093001',             'HDBH'),
('CT_GV03', '2026-09-30 18:30:00', N'Giá vốn xuất kho theo hóa đơn HĐ26093001',             'PKT'),
('CT_HD04', '2026-10-05 12:10:00', N'Bán hàng Delivery qua ShopeeFood - HĐ26100501',        'HDBH'),
('CT_GV04', '2026-10-05 12:10:00', N'Giá vốn xuất kho theo hóa đơn HĐ26100501',             'PKT'),
('CT_HD05', '2026-10-12 19:05:00', N'Bán hàng Dine-in (Tiền mặt) - HĐ26101201',             'HDBH'),
('CT_GV05', '2026-10-12 19:05:00', N'Giá vốn xuất kho theo hóa đơn HĐ26101201',             'PKT'),
('CT_PT01', '2026-10-15 10:00:00', N'GrabFood chuyển khoản thanh toán công nợ COD kỳ trước','PT'),
('CT_HD06', '2026-10-20 11:00:00', N'Đặt tiệc 20/10 Công ty Việt Hưng - HĐ26102001',        'HDBH'),
('CT_GV06', '2026-10-20 11:00:00', N'Giá vốn xuất kho theo hóa đơn HĐ26102001',             'PKT'),
('CT_HD07', '2026-10-20 18:40:00', N'Bán hàng Delivery qua Xanh SM Ngon - HĐ26102002',      'HDBH'),
('CT_GV07', '2026-10-20 18:40:00', N'Giá vốn xuất kho theo hóa đơn HĐ26102002',             'PKT'),
('CT_HD08', '2026-10-20 20:15:00', N'Bán hàng Dine-in (Tiền mặt) - HĐ26102003',             'HDBH'),
('CT_GV08', '2026-10-20 20:15:00', N'Giá vốn xuất kho theo hóa đơn HĐ26102003',             'PKT'),
('CT_PT02', '2026-10-25 14:30:00', N'Công ty TNHH TM Việt Hưng chuyển khoản thanh toán HĐ26102001','PT'),
('CT_HD09', '2026-11-04 12:25:00', N'Bán hàng Delivery qua BeFood - HĐ26110401',            'HDBH'),
('CT_GV09', '2026-11-04 12:25:00', N'Giá vốn xuất kho theo hóa đơn HĐ26110401',             'PKT'),
('CT_PT03', '2026-11-05 11:00:00', N'ShopeeFood chuyển khoản thanh toán công nợ COD',       'PT'),
('CT_HD10', '2026-11-11 11:50:00', N'Siêu sale 11.11 qua GrabFood - HĐ26111101',            'HDBH'),
('CT_GV10', '2026-11-11 11:50:00', N'Giá vốn xuất kho theo hóa đơn HĐ26111101',             'PKT'),
('CT_HD11', '2026-11-11 19:30:00', N'Siêu sale 11.11 qua ShopeeFood - HĐ26111102',          'HDBH'),
('CT_GV11', '2026-11-11 19:30:00', N'Giá vốn xuất kho theo hóa đơn HĐ26111102',             'PKT'),
('CT_HD12', '2026-11-11 20:45:00', N'Bán hàng Take-away (Tiền mặt) - HĐ26111103',           'HDBH'),
('CT_GV12', '2026-11-11 20:45:00', N'Giá vốn xuất kho theo hóa đơn HĐ26111103',             'PKT'),
('CT_HD13', '2026-11-20 10:30:00', N'Đặt tiệc 20/11 Trung tâm Anh ngữ Á Châu - HĐ26112001', 'HDBH'),
('CT_GV13', '2026-11-20 10:30:00', N'Giá vốn xuất kho theo hóa đơn HĐ26112001',             'PKT'),
('CT_HD14', '2026-11-20 19:15:00', N'Bán hàng Dine-in (Tiền mặt) - HĐ26112002',             'HDBH'),
('CT_GV14', '2026-11-20 19:15:00', N'Giá vốn xuất kho theo hóa đơn HĐ26112002',             'PKT'),
('CT_PT04', '2026-11-25 15:20:00', N'Trung tâm Anh ngữ Á Châu thanh toán HĐ26112001',       'PT'),
('CT_HD15', '2026-11-28 18:20:00', N'Bán hàng Delivery qua Xanh SM Ngon - HĐ26112801',      'HDBH'),
('CT_GV15', '2026-11-28 18:20:00', N'Giá vốn xuất kho theo hóa đơn HĐ26112801',             'PKT'),
('CT_PT05', '2026-11-30 16:00:00', N'Xanh SM Ngon chuyển khoản đối soát công nợ',           'PT'),
('CT_HD16', '2026-12-02 12:00:00', N'Đặt tiệc Công ty XD Minh Long - HĐ26120201',           'HDBH'),
('CT_GV16', '2026-12-02 12:00:00', N'Giá vốn xuất kho theo hóa đơn HĐ26120201',             'PKT'),
('CT_PT06', '2026-12-05 10:15:00', N'Công ty XD Minh Long chuyển khoản tạm ứng 50% HĐ26120201','PT'),
('CT_HD17', '2026-12-05 19:40:00', N'Bán hàng Dine-in (QR/POS) - HĐ26120501',               'HDBH'),
('CT_GV17', '2026-12-05 19:40:00', N'Giá vốn xuất kho theo hóa đơn HĐ26120501',             'PKT'),
('CT_HD18', '2026-12-06 10:30:00', N'Bán hàng Dine-in (Tiền mặt) - HĐ26120601',             'HDBH'),
('CT_GV18', '2026-12-06 10:30:00', N'Giá vốn xuất kho theo hóa đơn HĐ26120601',             'PKT');
GO

INSERT INTO HOA_DON (MaHoaDon, NgayLap, TrangThai, MaNhanVien, MaCa, MaDoiTac, MaCT) VALUES
('HD26092801', '2026-09-28 11:45:00', N'Đã thanh toán (Tiền mặt)',     'NV02', 'CA260928S', NULL,        'CT_HD01'),
('HD26092802', '2026-09-28 19:20:00', N'Đã đối soát công nợ',          'NV03', 'CA260928C', 'DT_GRAB',   'CT_HD02'),
('HD26093001', '2026-09-30 18:30:00', N'Đã thanh toán (Chuyển khoản)', 'NV05', 'CA260930C', NULL,        'CT_HD03'),
('HD26100501', '2026-10-05 12:10:00', N'Đã đối soát công nợ',          'NV02', 'CA261005S', 'DT_SHOPEE', 'CT_HD04'),
('HD26101201', '2026-10-12 19:05:00', N'Đã thanh toán (Tiền mặt)',     'NV03', 'CA261012C', NULL,        'CT_HD05'),
('HD26102001', '2026-10-20 11:00:00', N'Đã tất toán công nợ',          'NV02', 'CA261020S', 'KH_DN01',   'CT_HD06'),
('HD26102002', '2026-10-20 18:40:00', N'Đã đối soát công nợ',          'NV05', 'CA261020C', 'DT_XANHSM', 'CT_HD07'),
('HD26102003', '2026-10-20 20:15:00', N'Đã thanh toán (Tiền mặt)',     'NV05', 'CA261020C', NULL,        'CT_HD08'),
('HD26110401', '2026-11-04 12:25:00', N'Ghi nhận công nợ đối tác',     'NV07', 'CA261104S', 'DT_BEFOOD', 'CT_HD09'),
('HD26111101', '2026-11-11 11:50:00', N'Ghi nhận công nợ đối tác',     'NV02', 'CA261111S', 'DT_GRAB',   'CT_HD10'),
('HD26111102', '2026-11-11 19:30:00', N'Ghi nhận công nợ đối tác',     'NV03', 'CA261111C', 'DT_SHOPEE', 'CT_HD11'),
('HD26111103', '2026-11-11 20:45:00', N'Đã thanh toán (Tiền mặt)',     'NV03', 'CA261111C', NULL,        'CT_HD12'),
('HD26112001', '2026-11-20 10:30:00', N'Đã tất toán công nợ',          'NV02', 'CA261120S', 'KH_DN03',   'CT_HD13'),
('HD26112002', '2026-11-20 19:15:00', N'Đã thanh toán (Tiền mặt)',     'NV05', 'CA261120C', NULL,        'CT_HD14'),
('HD26112801', '2026-11-28 18:20:00', N'Ghi nhận công nợ đối tác',     'NV03', 'CA261128C', 'DT_XANHSM', 'CT_HD15'),
('HD26120201', '2026-12-02 12:00:00', N'Thanh toán một phần (50%)',    'NV02', 'CA261202S', 'KH_DN02',   'CT_HD16'),
('HD26120501', '2026-12-05 19:40:00', N'Đã thanh toán (Chuyển khoản)', 'NV07', 'CA261205C', NULL,        'CT_HD17'),
('HD26120601', '2026-12-06 10:30:00', N'Đã thanh toán (Tiền mặt)',     'NV02', 'CA261206S', NULL,        'CT_HD18');
GO

INSERT INTO CHI_TIET_HOA_DON (MaHoaDon, MaMonAn, SoLuong, DonGia) VALUES
('HD26092801', 'PZ01', 1, 250000), ('HD26092801', 'KV03', 1, 60000),  ('HD26092801', 'TU01', 2, 25000),
('HD26092802', 'PZ02', 1, 320000), ('HD26092802', 'MY01', 1, 140000), ('HD26092802', 'TU04', 2, 30000),
('HD26093001', 'PZ04', 2, 200000), ('HD26093001', 'KV01', 1, 120000),
('HD26100501', 'PZ05', 1, 200000), ('HD26100501', 'MY02', 1, 150000), ('HD26100501', 'TU02', 2, 25000),
('HD26101201', 'PZ03', 1, 340000), ('HD26101201', 'SL01', 1, 110000), ('HD26101201', 'KV02', 1, 130000), ('HD26101201', 'TU05', 2, 20000),
('HD26102001', 'PZ01', 4, 250000), ('HD26102001', 'PZ02', 3, 320000), ('HD26102001', 'KV01', 4, 120000), ('HD26102001', 'TU01', 16, 25000),
('HD26102002', 'PZ01', 1, 250000), ('HD26102002', 'KV01', 1, 120000), ('HD26102002', 'KV03', 1, 60000),  ('HD26102002', 'TU03', 2, 25000),
('HD26102003', 'PZ02', 1, 320000), ('HD26102003', 'MY04', 1, 150000), ('HD26102003', 'TU04', 1, 30000),
('HD26110401', 'PZ06', 2, 150000), ('HD26110401', 'MY03', 1, 120000), ('HD26110401', 'TU01', 2, 25000),  ('HD26110401', 'TU04', 1, 30000),
('HD26111101', 'PZ01', 2, 250000), ('HD26111101', 'KV01', 1, 120000), ('HD26111101', 'TU01', 4, 25000),
('HD26111102', 'PZ04', 2, 200000), ('HD26111102', 'MY01', 2, 140000), ('HD26111102', 'TU02', 4, 25000),
('HD26111103', 'PZ07', 1, 190000), ('HD26111103', 'KV03', 1, 60000),  ('HD26111103', 'TU01', 2, 25000),
('HD26112001', 'PZ03', 5, 340000), ('HD26112001', 'PZ04', 5, 200000), ('HD26112001', 'KV02', 5, 130000), ('HD26112001', 'TU04', 25, 30000),
('HD26112002', 'PZ02', 1, 320000), ('HD26112002', 'SL01', 1, 110000), ('HD26112002', 'MY02', 1, 150000), ('HD26112002', 'TU05', 1, 20000),
('HD26112801', 'PZ01', 1, 250000), ('HD26112801', 'MY04', 1, 150000), ('HD26112801', 'TU01', 2, 25000),
('HD26120201', 'PZ02', 4, 320000), ('HD26120201', 'MY01', 4, 140000), ('HD26120201', 'KV01', 3, 120000), ('HD26120201', 'TU01', 12, 25000),
('HD26120501', 'PZ03', 1, 340000), ('HD26120501', 'KV01', 1, 120000), ('HD26120501', 'TU04', 3, 30000),
('HD26120601', 'PZ01', 1, 250000), ('HD26120601', 'KV03', 1, 60000),  ('HD26120601', 'TU02', 2, 25000);
GO

INSERT INTO PHIEU_THU (MaPhieuThu, NgayThu, SoTienThu, HinhThuc, MaNhanVien, MaDoiTac, MaCT) VALUES
('PT26101501', '2026-10-15 10:00:00', 4811600, N'Chuyển khoản NH Vietcombank', 'NV04', 'DT_GRAB',   'CT_PT01'),
('PT26102501', '2026-10-25 14:30:00', 3067200, N'Chuyển khoản NH Vietcombank', 'NV04', 'KH_DN01',   'CT_PT02'),
('PT26110501', '2026-11-05 11:00:00', 3612000, N'Chuyển khoản NH Vietcombank', 'NV04', 'DT_SHOPEE', 'CT_PT03'),
('PT26112501', '2026-11-25 15:20:00', 4428000, N'Chuyển khoản NH Vietcombank', 'NV04', 'KH_DN03',   'CT_PT04'),
('PT26113001', '2026-11-30 16:00:00', 2018400, N'Chuyển khoản NH Vietcombank', 'NV04', 'DT_XANHSM', 'CT_PT05'),
('PT26120501', '2026-12-05 10:15:00', 1350000, N'Chuyển khoản NH Vietcombank', 'NV04', 'KH_DN02',   'CT_PT06');
GO

INSERT INTO BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT) VALUES
('BT001', N'Doanh thu Pizza & Khai vị - HĐ26092801',      310000, '1111-TMAT',     '5111-PIZZA', 'CT_HD01'),
('BT002', N'Doanh thu thức uống - HĐ26092801',             50000, '1111-TMAT',     '5111-NUOC',  'CT_HD01'),
('BT003', N'Thuế GTGT đầu ra 8% - HĐ26092801',             28800, '1111-TMAT',     '33311',      'CT_HD01'),
('BT004', N'Giá vốn thành phẩm món ăn - HĐ26092801',      108000, '6321-GVON',     '1551-BEP',   'CT_GV01'),
('BT005', N'Giá vốn nước giải khát - HĐ26092801',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV01'),
('BT006', N'Doanh thu món ăn GrabFood - HĐ26092802',      460000, '1311-GRAB',     '5111-PIZZA', 'CT_HD02'),
('BT007', N'Doanh thu thức uống GrabFood - HĐ26092802',    60000, '1311-GRAB',     '5111-NUOC',  'CT_HD02'),
('BT008', N'Thuế GTGT đầu ra 8% - HĐ26092802',             41600, '1311-GRAB',     '33311',      'CT_HD02'),
('BT009', N'Giá vốn thành phẩm món ăn - HĐ26092802',      160000, '6321-GVON',     '1551-BEP',   'CT_GV02'),
('BT010', N'Giá vốn nước giải khát - HĐ26092802',          30000, '6321-GVON',     '1561-NUOC',  'CT_GV02'),
('BT011', N'Doanh thu Pizza & Khai vị POS - HĐ26093001',  520000, '1121-POS',      '5111-PIZZA', 'CT_HD03'),
('BT012', N'Thuế GTGT đầu ra 8% - HĐ26093001',             41600, '1121-POS',      '33311',      'CT_HD03'),
('BT013', N'Giá vốn thành phẩm món ăn - HĐ26093001',      182000, '6321-GVON',     '1551-BEP',   'CT_GV03'),
('BT014', N'Doanh thu món ăn ShopeeFood - HĐ26100501',    350000, '1311-SHOPEE',   '5111-PIZZA', 'CT_HD04'),
('BT015', N'Doanh thu thức uống ShopeeFood - HĐ26100501',  50000, '1311-SHOPEE',   '5111-NUOC',  'CT_HD04'),
('BT016', N'Thuế GTGT đầu ra 8% - HĐ26100501',             32000, '1311-SHOPEE',   '33311',      'CT_HD04'),
('BT017', N'Giá vốn thành phẩm món ăn - HĐ26100501',      122000, '6321-GVON',     '1551-BEP',   'CT_GV04'),
('BT018', N'Giá vốn nước giải khát - HĐ26100501',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV04'),
('BT019', N'Doanh thu món ăn tại chỗ - HĐ26101201',       580000, '1111-TMAT',     '5111-PIZZA', 'CT_HD05'),
('BT020', N'Doanh thu thức uống - HĐ26101201',             40000, '1111-TMAT',     '5111-NUOC',  'CT_HD05'),
('BT021', N'Thuế GTGT đầu ra 8% - HĐ26101201',             49600, '1111-TMAT',     '33311',      'CT_HD05'),
('BT022', N'Giá vốn thành phẩm món ăn - HĐ26101201',      203000, '6321-GVON',     '1551-BEP',   'CT_GV05'),
('BT023', N'Giá vốn nước giải khát - HĐ26101201',          18000, '6321-GVON',     '1561-NUOC',  'CT_GV05'),
('BT024', N'Thu tiền GrabFood thanh toán nợ COD',        4811600, '1121-VCB',      '1311-GRAB',  'CT_PT01'),
('BT025', N'Doanh thu tiệc món ăn Việt Hưng - HĐ26102001',2440000,'1311-VIETHUNG', '5111-PIZZA', 'CT_HD06'),
('BT026', N'Doanh thu tiệc thức uống - HĐ26102001',       400000, '1311-VIETHUNG', '5111-NUOC',  'CT_HD06'),
('BT027', N'Thuế GTGT đầu ra 8% - HĐ26102001',            227200, '1311-VIETHUNG', '33311',      'CT_HD06'),
('BT028', N'Giá vốn thành phẩm món ăn - HĐ26102001',      854000, '6321-GVON',     '1551-BEP',   'CT_GV06'),
('BT029', N'Giá vốn nước giải khát - HĐ26102001',         192000, '6321-GVON',     '1561-NUOC',  'CT_GV06'),
('BT030', N'Doanh thu món ăn Xanh SM - HĐ26102002',       430000, '1311-XANHSM',   '5111-PIZZA', 'CT_HD07'),
('BT031', N'Doanh thu thức uống Xanh SM - HĐ26102002',     50000, '1311-XANHSM',   '5111-NUOC',  'CT_HD07'),
('BT032', N'Thuế GTGT đầu ra 8% - HĐ26102002',             38400, '1311-XANHSM',   '33311',      'CT_HD07'),
('BT033', N'Giá vốn thành phẩm món ăn - HĐ26102002',      150000, '6321-GVON',     '1551-BEP',   'CT_GV07'),
('BT034', N'Giá vốn nước giải khát - HĐ26102002',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV07'),
('BT035', N'Doanh thu món ăn tại chỗ - HĐ26102003',       470000, '1111-TMAT',     '5111-PIZZA', 'CT_HD08'),
('BT036', N'Doanh thu thức uống - HĐ26102003',             30000, '1111-TMAT',     '5111-NUOC',  'CT_HD08'),
('BT037', N'Thuế GTGT đầu ra 8% - HĐ26102003',             40000, '1111-TMAT',     '33311',      'CT_HD08'),
('BT038', N'Giá vốn thành phẩm món ăn - HĐ26102003',      165000, '6321-GVON',     '1551-BEP',   'CT_GV08'),
('BT039', N'Giá vốn nước giải khát - HĐ26102003',          15000, '6321-GVON',     '1561-NUOC',  'CT_GV08'),
('BT040', N'Thu tiền Công ty Việt Hưng tất toán HĐ26102001',3067200,'1121-VCB',    '1311-VIETHUNG','CT_PT02'),
('BT041', N'Doanh thu món ăn BeFood - HĐ26110401',        420000, '1311-BEFOOD',   '5111-PIZZA', 'CT_HD09'),
('BT042', N'Doanh thu thức uống BeFood - HĐ26110401',      80000, '1311-BEFOOD',   '5111-NUOC',  'CT_HD09'),
('BT043', N'Thuế GTGT đầu ra 8% - HĐ26110401',             40000, '1311-BEFOOD',   '33311',      'CT_HD09'),
('BT044', N'Giá vốn thành phẩm món ăn - HĐ26110401',      147000, '6321-GVON',     '1551-BEP',   'CT_GV09'),
('BT045', N'Giá vốn nước giải khát - HĐ26110401',          39000, '6321-GVON',     '1561-NUOC',  'CT_GV09'),
('BT046', N'Thu tiền ShopeeFood thanh toán nợ COD',      3612000, '1121-VCB',      '1311-SHOPEE','CT_PT03'),
('BT047', N'Doanh thu món ăn GrabFood - HĐ26111101',      620000, '1311-GRAB',     '5111-PIZZA', 'CT_HD10'),
('BT048', N'Doanh thu thức uống GrabFood - HĐ26111101',   100000, '1311-GRAB',     '5111-NUOC',  'CT_HD10'),
('BT049', N'Thuế GTGT đầu ra 8% - HĐ26111101',             57600, '1311-GRAB',     '33311',      'CT_HD10'),
('BT050', N'Giá vốn thành phẩm món ăn - HĐ26111101',      217000, '6321-GVON',     '1551-BEP',   'CT_GV10'),
('BT051', N'Giá vốn nước giải khát - HĐ26111101',          48000, '6321-GVON',     '1561-NUOC',  'CT_GV10'),
('BT052', N'Doanh thu món ăn ShopeeFood - HĐ26111102',    680000, '1311-SHOPEE',   '5111-PIZZA', 'CT_HD11'),
('BT053', N'Doanh thu thức uống ShopeeFood - HĐ26111102', 100000, '1311-SHOPEE',   '5111-NUOC',  'CT_HD11'),
('BT054', N'Thuế GTGT đầu ra 8% - HĐ26111102',             62400, '1311-SHOPEE',   '33311',      'CT_HD11'),
('BT055', N'Giá vốn thành phẩm món ăn - HĐ26111102',      238000, '6321-GVON',     '1551-BEP',   'CT_GV11'),
('BT056', N'Giá vốn nước giải khát - HĐ26111102',          48000, '6321-GVON',     '1561-NUOC',  'CT_GV11'),
('BT057', N'Doanh thu mang về tiền mặt - HĐ26111103',     250000, '1111-TMAT',     '5111-PIZZA', 'CT_HD12'),
('BT058', N'Doanh thu thức uống - HĐ26111103',             50000, '1111-TMAT',     '5111-NUOC',  'CT_HD12'),
('BT059', N'Thuế GTGT đầu ra 8% - HĐ26111103',             24000, '1111-TMAT',     '33311',      'CT_HD12'),
('BT060', N'Giá vốn thành phẩm món ăn - HĐ26111103',       88000, '6321-GVON',     '1551-BEP',   'CT_GV12'),
('BT061', N'Giá vốn nước giải khát - HĐ26111103',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV12'),
('BT062', N'Doanh thu tiệc món ăn Á Châu - HĐ26112001',  3350000, '1311-ACHAU',    '5111-PIZZA', 'CT_HD13'),
('BT063', N'Doanh thu tiệc thức uống - HĐ26112001',       750000, '1311-ACHAU',    '5111-NUOC',  'CT_HD13'),
('BT064', N'Thuế GTGT đầu ra 8% - HĐ26112001',            328000, '1311-ACHAU',    '33311',      'CT_HD13'),
('BT065', N'Giá vốn thành phẩm món ăn - HĐ26112001',     1170000, '6321-GVON',     '1551-BEP',   'CT_GV13'),
('BT066', N'Giá vốn nước giải khát - HĐ26112001',         375000, '6321-GVON',     '1561-NUOC',  'CT_GV13'),
('BT067', N'Doanh thu món ăn tại chỗ - HĐ26112002',       580000, '1111-TMAT',     '5111-PIZZA', 'CT_HD14'),
('BT068', N'Doanh thu thức uống - HĐ26112002',             20000, '1111-TMAT',     '5111-NUOC',  'CT_HD14'),
('BT069', N'Thuế GTGT đầu ra 8% - HĐ26112002',             48000, '1111-TMAT',     '33311',      'CT_HD14'),
('BT070', N'Giá vốn thành phẩm món ăn - HĐ26112002',      203000, '6321-GVON',     '1551-BEP',   'CT_GV14'),
('BT071', N'Giá vốn nước giải khát - HĐ26112002',           9000, '6321-GVON',     '1561-NUOC',  'CT_GV14'),
('BT072', N'Thu tiền Trung tâm Anh ngữ Á Châu tất toán', 4428000, '1121-VCB',      '1311-ACHAU', 'CT_PT04'),
('BT073', N'Doanh thu món ăn Xanh SM - HĐ26112801',       400000, '1311-XANHSM',   '5111-PIZZA', 'CT_HD15'),
('BT074', N'Doanh thu thức uống Xanh SM - HĐ26112801',     50000, '1311-XANHSM',   '5111-NUOC',  'CT_HD15'),
('BT075', N'Thuế GTGT đầu ra 8% - HĐ26112801',             36000, '1311-XANHSM',   '33311',      'CT_HD15'),
('BT076', N'Giá vốn thành phẩm món ăn - HĐ26112801',      140000, '6321-GVON',     '1551-BEP',   'CT_GV15'),
('BT077', N'Giá vốn nước giải khát - HĐ26112801',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV15'),
('BT078', N'Thu tiền Xanh SM Ngon thanh toán nợ COD',    2018400, '1121-VCB',      '1311-XANHSM','CT_PT05'),
('BT079', N'Doanh thu tiệc món ăn Minh Long - HĐ26120201',2200000,'1311-MINHLONG', '5111-PIZZA', 'CT_HD16'),
('BT080', N'Doanh thu tiệc thức uống - HĐ26120201',       300000, '1311-MINHLONG', '5111-NUOC',  'CT_HD16'),
('BT081', N'Thuế GTGT đầu ra 8% - HĐ26120201',            200000, '1311-MINHLONG', '33311',      'CT_HD16'),
('BT082', N'Giá vốn thành phẩm món ăn - HĐ26120201',      770000, '6321-GVON',     '1551-BEP',   'CT_GV16'),
('BT083', N'Giá vốn nước giải khát - HĐ26120201',         144000, '6321-GVON',     '1561-NUOC',  'CT_GV16'),
('BT084', N'Thu tiền Công ty Minh Long tạm ứng 50%',     1350000, '1121-VCB',      '1311-MINHLONG','CT_PT06'),
('BT085', N'Doanh thu món ăn POS/QR - HĐ26120501',        460000, '1121-POS',      '5111-PIZZA', 'CT_HD17'),
('BT086', N'Doanh thu thức uống POS/QR - HĐ26120501',      90000, '1121-POS',      '5111-NUOC',  'CT_HD17'),
('BT087', N'Thuế GTGT đầu ra 8% - HĐ26120501',             44000, '1121-POS',      '33311',      'CT_HD17'),
('BT088', N'Giá vốn thành phẩm món ăn - HĐ26120501',      161000, '6321-GVON',     '1551-BEP',   'CT_GV17'),
('BT089', N'Giá vốn nước giải khát - HĐ26120501',          45000, '6321-GVON',     '1561-NUOC',  'CT_GV17'),
('BT090', N'Doanh thu món ăn tại chỗ - HĐ26120601',       310000, '1111-TMAT',     '5111-PIZZA', 'CT_HD18'),
('BT091', N'Doanh thu thức uống - HĐ26120601',             50000, '1111-TMAT',     '5111-NUOC',  'CT_HD18'),
('BT092', N'Thuế GTGT đầu ra 8% - HĐ26120601',             28800, '1111-TMAT',     '33311',      'CT_HD18'),
('BT093', N'Giá vốn thành phẩm món ăn - HĐ26120601',      108000, '6321-GVON',     '1551-BEP',   'CT_GV18'),
('BT094', N'Giá vốn nước giải khát - HĐ26120601',          24000, '6321-GVON',     '1561-NUOC',  'CT_GV18');
GO


GO
INSERT dbo.NHA_CUNG_CAP (MaNCC, TenNCC, NguoiLienHe, DienThoai, Email, DiaChi, MaSoThue, NhomHang) VALUES
('NCC01', N'Công ty TNHH Bột mì & Nguyên liệu bánh Bình An', N'Nguyễn Văn Hòa',   '0283811001', 'kinhdoanh@binhan-flour.vn',  N'KCN Tân Bình, TP.HCM',     '0301234001', N'Bột mì, men, mì Ý, gạo'),
('NCC02', N'Công ty CP Sữa & Phô mai Đà Lạt Fresh',           N'Trần Thị Mai',     '0263822002', 'order@dalatfresh.vn',        N'TP. Đà Lạt, Lâm Đồng',     '0301234002', N'Phô mai, bơ'),
('NCC03', N'Công ty TNHH Thực phẩm chế biến Sài Gòn Meat',    N'Lê Quốc Dũng',     '0283833003', 'sales@saigonmeat.vn',        N'Q. Bình Tân, TP.HCM',      '0301234003', N'Giăm bông, pepperoni, thịt bò'),
('NCC04', N'Công ty CP Thủy hải sản Biển Xanh',               N'Phạm Thanh Hải',   '0258844004', 'kd@bienxanh-seafood.vn',     N'TP. Nha Trang, Khánh Hòa', '0301234004', N'Tôm, mực, cá hồi, thanh cua'),
('NCC05', N'Hợp tác xã Rau củ sạch Lâm Đồng',                 N'Võ Thị Lan',       '0263855005', 'raucusach@lamdong.vn',       N'H. Đơn Dương, Lâm Đồng',   '0301234005', N'Rau củ, trái cây'),
('NCC06', N'Công ty TNHH Sốt & Gia vị Tân Việt',              N'Đặng Minh Khoa',   '0283866006', 'info@tanviet-sauce.vn',      N'Q. Tân Phú, TP.HCM',       '0301234006', N'Các loại sốt, dầu ăn'),
('NCC07', N'Công ty TNHH Bao bì Hoàng Phát',                  N'Bùi Anh Tuấn',     '0283877007', 'sales@hoangphat-pack.vn',    N'TP. Thủ Đức, TP.HCM',      '0301234007', N'Hộp pizza, bao bì'),
('NCC08', N'Công ty CP Gia cầm Thịnh Phát',                   N'Ngô Thị Hạnh',     '0274888008', 'giacam@thinhphat.vn',        N'TP. Thủ Dầu Một, Bình Dương','0301234008', N'Thịt gà');

INSERT dbo.NGUYEN_LIEU (MaNL, TenNL, DonViTinh, NhomNL, SoLuongTon, TonToiThieu, GiaVon, MaNCC) VALUES
('NL01', N'Bột mì số 11',          N'kg',  N'Bột & men',    120, 30, 18000,  'NCC01'),
('NL02', N'Men nở',                N'kg',  N'Bột & men',    0.9, 1,  95000,  'NCC01'),
('NL03', N'Phô mai Mozzarella',    N'kg',  N'Phô mai & sữa', 85, 20, 165000, 'NCC02'),
('NL04', N'Sốt cà chua pizza',     N'kg',  N'Sốt & gia vị',  60, 15, 42000,  'NCC06'),
('NL05', N'Sốt Pesto xanh',        N'kg',  N'Sốt & gia vị',  12, 4,  130000, 'NCC06'),
('NL06', N'Sốt kem Carbonara',     N'kg',  N'Sốt & gia vị',  15, 4,  88000,  'NCC06'),
('NL07', N'Sốt BBQ',               N'kg',  N'Sốt & gia vị',  20, 5,  70000,  'NCC06'),
('NL08', N'Sốt cay Hàn Quốc',      N'kg',  N'Sốt & gia vị',  10, 3,  85000,  'NCC06'),
('NL09', N'Thịt giăm bông',        N'kg',  N'Thịt',          25, 6,  150000, 'NCC03'),
('NL10', N'Pepperoni',             N'kg',  N'Thịt',          15, 4,  220000, 'NCC03'),
('NL11', N'Thịt bò bằm',           N'kg',  N'Thịt',          30, 8,  230000, 'NCC03'),
('NL12', N'Thịt gà',               N'kg',  N'Thịt',          45, 12, 85000,  'NCC08'),
('NL13', N'Tôm',                   N'kg',  N'Hải sản',       22, 6,  250000, 'NCC04'),
('NL14', N'Mực',                   N'kg',  N'Hải sản',       18, 5,  190000, 'NCC04'),
('NL15', N'Cá hồi',                N'kg',  N'Hải sản',       2.5, 3, 380000, 'NCC04'),
('NL16', N'Thanh cua',             N'kg',  N'Hải sản',       12, 3,  120000, 'NCC04'),
('NL17', N'Nấm',                   N'kg',  N'Rau củ',        20, 5,  70000,  'NCC05'),
('NL18', N'Ớt chuông',             N'kg',  N'Rau củ',        16, 4,  60000,  'NCC05'),
('NL19', N'Hành tây',              N'kg',  N'Rau củ',        25, 6,  25000,  'NCC05'),
('NL20', N'Bông cải xanh',         N'kg',  N'Rau củ',        14, 4,  55000,  'NCC05'),
('NL21', N'Dứa',                   N'kg',  N'Rau củ',        18, 5,  28000,  'NCC05'),
('NL22', N'Rau xà lách (salad mix)',N'kg', N'Rau củ',        18, 5,  60000,  'NCC05'),
('NL23', N'Mì Ý khô',              N'kg',  N'Bột & men',     40, 10, 48000,  'NCC01'),
('NL24', N'Gạo',                   N'kg',  N'Bột & men',     30, 8,  20000,  'NCC01'),
('NL25', N'Bơ',                    N'kg',  N'Phô mai & sữa', 12, 3,  150000, 'NCC02'),
('NL26', N'Tỏi',                   N'kg',  N'Rau củ',        8,  2,  70000,  'NCC05'),
('NL27', N'Khoai tây cắt sẵn',     N'kg',  N'Rau củ',        60, 15, 35000,  'NCC05'),
('NL28', N'Dầu ăn',                N'lít', N'Sốt & gia vị',  40, 10, 38000,  'NCC06'),
('NL29', N'Hộp pizza',             N'cái', N'Bao bì',       400, 100, 2500,  'NCC07');

INSERT dbo.DINH_MUC (MaMonAn, MaNL, SoLuong) VALUES
('PZ01','NL01',.25),('PZ01','NL02',.003),('PZ01','NL05',.08),('PZ01','NL03',.15),('PZ01','NL13',.08),('PZ01','NL14',.05),('PZ01','NL17',.04),('PZ01','NL29',1),
('PZ02','NL01',.35),('PZ02','NL02',.004),('PZ02','NL04',.10),('PZ02','NL03',.22),('PZ02','NL13',.10),('PZ02','NL14',.06),('PZ02','NL16',.05),('PZ02','NL21',.04),('PZ02','NL18',.03),('PZ02','NL29',1),
('PZ03','NL01',.35),('PZ03','NL02',.004),('PZ03','NL04',.10),('PZ03','NL03',.24),('PZ03','NL13',.12),('PZ03','NL14',.08),('PZ03','NL15',.06),('PZ03','NL17',.04),('PZ03','NL20',.04),('PZ03','NL29',1),
('PZ04','NL01',.25),('PZ04','NL02',.003),('PZ04','NL04',.08),('PZ04','NL03',.15),('PZ04','NL09',.08),('PZ04','NL21',.08),('PZ04','NL29',1),
('PZ05','NL01',.25),('PZ05','NL02',.003),('PZ05','NL04',.08),('PZ05','NL03',.15),('PZ05','NL09',.09),('PZ05','NL17',.06),('PZ05','NL29',1),
('PZ06','NL01',.18),('PZ06','NL02',.002),('PZ06','NL04',.06),('PZ06','NL03',.10),('PZ06','NL10',.06),('PZ06','NL29',1),
('PZ07','NL01',.25),('PZ07','NL02',.003),('PZ07','NL04',.08),('PZ07','NL03',.24),('PZ07','NL29',1),
('MY01','NL23',.12),('MY01','NL04',.10),('MY01','NL13',.06),('MY01','NL14',.05),('MY01','NL19',.02),('MY01','NL28',.01),
('MY02','NL23',.12),('MY02','NL04',.08),('MY02','NL08',.03),('MY02','NL13',.06),('MY02','NL14',.05),('MY02','NL18',.02),
('MY03','NL23',.12),('MY03','NL04',.10),('MY03','NL11',.07),('MY03','NL19',.02),
('MY04','NL24',.15),('MY04','NL03',.08),('MY04','NL13',.06),('MY04','NL14',.04),('MY04','NL06',.06),('MY04','NL25',.01),
('KV01','NL12',.30),('KV01','NL07',.04),('KV01','NL28',.02),
('KV02','NL12',.30),('KV02','NL08',.04),('KV02','NL28',.03),('KV02','NL01',.03),
('KV03','NL27',.25),('KV03','NL28',.04),
('KV04','NL01',.08),('KV04','NL25',.02),('KV04','NL26',.01),('KV04','NL02',.001),
('KV05','NL14',.15),('KV05','NL01',.04),('KV05','NL28',.03),
('SL01','NL22',.12),('SL01','NL15',.05),('SL01','NL28',.01),
('SL02','NL22',.15),('SL02','NL19',.02),('SL02','NL28',.01);

INSERT dbo.NHAT_KY_KHO_NL (MaNL, LoaiBienDong, SoLuong, GhiChu)
SELECT MaNL, 'TON_DAU', SoLuongTon, N'Tồn đầu kỳ' FROM dbo.NGUYEN_LIEU WHERE SoLuongTon > 0;
GO

USE KLTN_PhamTruongHoangTran;
GO

/* ---------- 1. NHẬT KÝ HỦY HÓA ĐƠN (dấu vết kiểm toán) ---------- */
IF OBJECT_ID('dbo.NHAT_KY_HUY_HD', 'U') IS NULL
CREATE TABLE dbo.NHAT_KY_HUY_HD (
    MaLog        INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon     VARCHAR(15)   NOT NULL CONSTRAINT FK_LogHuy_HoaDon   REFERENCES dbo.HOA_DON(MaHoaDon),
    MaNguoiHuy   VARCHAR(10)   NOT NULL CONSTRAINT FK_LogHuy_NhanVien REFERENCES dbo.NHAN_VIEN(MaNhanVien),
    ThoiGianHuy  DATETIME      NOT NULL CONSTRAINT DF_LogHuy_TG DEFAULT GETDATE(),
    LyDo         NVARCHAR(300) NOT NULL,
    SoTienHuy    DECIMAL(18,2) NOT NULL
);
GO

/* ---------- 2. MÃ HÓA MẬT KHẨU (SHA-256) ---------- */
IF (SELECT max_length FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NHAN_VIEN') AND name = 'MatKhau') < 64
BEGIN
    IF OBJECT_ID('dbo.CK_NhanVien_MatKhau', 'C') IS NOT NULL
        ALTER TABLE dbo.NHAN_VIEN DROP CONSTRAINT CK_NhanVien_MatKhau;
    ALTER TABLE dbo.NHAN_VIEN ALTER COLUMN MatKhau VARCHAR(64) NOT NULL;
    EXEC('UPDATE dbo.NHAN_VIEN SET MatKhau = CONVERT(VARCHAR(64), HASHBYTES(''SHA2_256'', CAST(MatKhau AS NVARCHAR(50))), 2) WHERE LEN(MatKhau) < 64');
    ALTER TABLE dbo.NHAN_VIEN ADD CONSTRAINT CK_NhanVien_MatKhau CHECK (LEN(MatKhau) >= 6);
END
GO

/* ---------- 3. KHÓA CHỨNG TỪ: cấm xóa hóa đơn, phiếu thu, chứng từ ---------- */
CREATE OR ALTER TRIGGER dbo.TRG_HOA_DON_ChanXoa ON dbo.HOA_DON INSTEAD OF DELETE AS
BEGIN
    RAISERROR(N'Kiểm soát nội bộ: Không được xóa hóa đơn. Hãy dùng chức năng Duyệt hủy hóa đơn.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO
CREATE OR ALTER TRIGGER dbo.TRG_PHIEU_THU_ChanXoa ON dbo.PHIEU_THU INSTEAD OF DELETE AS
BEGIN
    RAISERROR(N'Kiểm soát nội bộ: Không được xóa phiếu thu đã lưu.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO
CREATE OR ALTER TRIGGER dbo.TRG_CHUNG_TU_ChanXoa ON dbo.CHUNG_TU INSTEAD OF DELETE AS
BEGIN
    RAISERROR(N'Kiểm soát nội bộ: Không được xóa chứng từ kế toán.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO

/* ---------- 4. VIEW ---------- */
-- 4.1 Tổng tiền từng hóa đơn (hàng, VAT 8%, thanh toán) + hình thức thanh toán suy ra từ bút toán
CREATE OR ALTER VIEW dbo.vw_HoaDonTong AS
SELECT hd.MaHoaDon, hd.NgayLap, hd.TrangThai, hd.MaNhanVien, nv.TenNhanVien, hd.MaCa,
       hd.MaDoiTac, ISNULL(dt.TenDoiTac, N'Khách lẻ') AS TenDoiTac, hd.MaCT,
       ISNULL(t.TongTienHang, 0) AS TongTienHang,
       ROUND(ISNULL(t.TongTienHang, 0) * 0.08, 0) AS TienThue,
       ISNULL(t.TongTienHang, 0) + ROUND(ISNULL(t.TongTienHang, 0) * 0.08, 0) AS TongThanhToan,
       CASE WHEN hd.MaCT IS NULL        THEN N'Chưa thanh toán'
            WHEN k.TKNo = '1111-TMAT'   THEN N'Tiền mặt'
            WHEN k.TKNo LIKE '1121%'    THEN N'Chuyển khoản'
            WHEN k.TKNo LIKE '1311%'    THEN N'Công nợ'
            ELSE N'Khác' END AS HinhThuc
FROM dbo.HOA_DON hd
JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien = hd.MaNhanVien
LEFT JOIN dbo.KHACHHANG_DOITAC dt ON dt.MaDoiTac = hd.MaDoiTac
OUTER APPLY (SELECT SUM(c.SoLuong * c.DonGia) AS TongTienHang
             FROM dbo.CHI_TIET_HOA_DON c WHERE c.MaHoaDon = hd.MaHoaDon) t
OUTER APPLY (SELECT TOP 1 b.TKNo FROM dbo.BUT_TOAN b
             WHERE b.MaCT = hd.MaCT AND b.TKCo LIKE '5111%') k;
GO

-- 4.2 Sổ Nhật ký bán hàng (bút toán doanh thu + thuế GTGT đầu ra)
CREATE OR ALTER VIEW dbo.vw_SoNhatKyBanHang AS
SELECT ct.NgayCT, ct.MaCT, bt.MaBT, bt.DienGiai, bt.TKNo, bt.TKCo,
       CASE WHEN bt.TKCo LIKE '5111%' THEN bt.SoTien WHEN bt.TKNo LIKE '5111%' THEN -bt.SoTien ELSE 0 END AS DoanhThu,
       CASE WHEN bt.TKCo = '33311'    THEN bt.SoTien WHEN bt.TKNo = '33311'    THEN -bt.SoTien ELSE 0 END AS ThueGTGT
FROM dbo.BUT_TOAN bt
JOIN dbo.CHUNG_TU ct ON ct.MaCT = bt.MaCT
WHERE bt.TKCo LIKE '5111%' OR bt.TKCo = '33311' OR bt.TKNo LIKE '5111%' OR bt.TKNo = '33311';
GO

-- 4.3 Sửa lỗi: view lợi nhuận gộp không được tính hóa đơn chờ thanh toán / đã hủy
CREATE OR ALTER VIEW dbo.vw_BaoCaoDoanhThu_LoiNhuanGop AS
SELECT m.MaMonAn, m.TenMonAn, l.TenLoai AS NhomThucDon, m.SoLuongTon AS TonKhoHienTai,
       ISNULL(SUM(x.SoLuong), 0) AS TongSoLuongBan,
       ISNULL(SUM(x.SoLuong * x.DonGia), 0) AS DoanhThuThuan,
       ISNULL(SUM(ROUND(x.SoLuong * x.DonGia * (CASE WHEN m.MaLoai = 'THUCUONG' THEN 0.50 ELSE 0.35 END), 0)), 0) AS GiaVonUocTinh,
       ISNULL(SUM(x.SoLuong * x.DonGia - ROUND(x.SoLuong * x.DonGia * (CASE WHEN m.MaLoai = 'THUCUONG' THEN 0.50 ELSE 0.35 END), 0)), 0) AS LoiNhuanGop
FROM dbo.MON_AN m
JOIN dbo.LOAI_MON_AN l ON l.MaLoai = m.MaLoai
LEFT JOIN (SELECT ct.MaMonAn, ct.SoLuong, ct.DonGia
           FROM dbo.CHI_TIET_HOA_DON ct
           JOIN dbo.HOA_DON hd ON hd.MaHoaDon = ct.MaHoaDon
                AND hd.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy')) x ON x.MaMonAn = m.MaMonAn
GROUP BY m.MaMonAn, m.TenMonAn, l.TenLoai, m.SoLuongTon, m.MaLoai;
GO

/* ---------- 5. KIỂU DỮ LIỆU BẢNG CHO CHI TIẾT ĐƠN HÀNG ---------- */
IF TYPE_ID(N'dbo.tt_ChiTietHD') IS NULL
    CREATE TYPE dbo.tt_ChiTietHD AS TABLE (
        MaMonAn VARCHAR(10) NOT NULL PRIMARY KEY,
        SoLuong INT         NOT NULL CHECK (SoLuong > 0)
    );
GO

/* ---------- 6. THỦ TỤC ---------- */
-- 6.1 Đăng nhập
CREATE OR ALTER PROCEDURE dbo.sp_DangNhap @MaNhanVien VARCHAR(10), @MatKhau NVARCHAR(50) AS
BEGIN
    SET NOCOUNT ON;
    SELECT nv.MaNhanVien, nv.TenNhanVien, nv.MaNhomQuyen, nq.TenNhomQuyen
    FROM dbo.NHAN_VIEN nv JOIN dbo.NHOM_QUYEN nq ON nq.MaNhomQuyen = nv.MaNhomQuyen
    WHERE nv.MaNhanVien = @MaNhanVien
      AND nv.MatKhau = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @MatKhau), 2);
END
GO

-- 6.2 Cấp số chứng từ tự động, liên tục theo ngày: HD26112801, PT26112801 ...
CREATE OR ALTER PROCEDURE dbo.sp_CapSoChungTu @Loai VARCHAR(2), @Ma VARCHAR(15) OUTPUT AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @p VARCHAR(8) = @Loai + FORMAT(GETDATE(), 'yyMMdd'), @n INT;
    IF @Loai = 'HD'
        SELECT @n = ISNULL(MAX(CAST(SUBSTRING(MaHoaDon, 9, 10) AS INT)), 0) + 1
        FROM dbo.HOA_DON WITH (UPDLOCK, HOLDLOCK) WHERE MaHoaDon LIKE @p + '%';
    ELSE
        SELECT @n = ISNULL(MAX(CAST(SUBSTRING(MaPhieuThu, 9, 10) AS INT)), 0) + 1
        FROM dbo.PHIEU_THU WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuThu LIKE @p + '%';
    SET @Ma = @p + FORMAT(@n, '00');
END
GO

-- 6.3 Mở ca (nếu nhân viên đang có ca mở thì dùng lại ca đó)
CREATE OR ALTER PROCEDURE dbo.sp_MoCa @MaNhanVien VARCHAR(10), @TienMatDauCa DECIMAL(18,2), @MaCa VARCHAR(10) OUTPUT AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien) THROW 50001, N'Nhân viên không tồn tại.', 1;
    IF @TienMatDauCa IS NULL OR @TienMatDauCa < 0 THROW 50002, N'Tiền mặt đầu ca không hợp lệ.', 1;
    SELECT TOP 1 @MaCa = MaCa FROM dbo.CA_LAM_VIEC WHERE MaNhanVien = @MaNhanVien AND ThoiGianDong IS NULL;
    IF @MaCa IS NOT NULL RETURN;

    DECLARE @base VARCHAR(10) = 'CA' + FORMAT(GETDATE(), 'yyMMdd') + CASE WHEN DATEPART(HOUR, GETDATE()) < 15 THEN 'S' ELSE 'C' END;
    DECLARE @i INT = 1;
    SET @MaCa = @base;
    WHILE EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa) AND @i < 10
    BEGIN
        SET @MaCa = @base + CAST(@i AS VARCHAR(1));
        SET @i += 1;
    END
    IF EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa) THROW 50004, N'Không cấp được mã ca mới.', 1;
    INSERT dbo.CA_LAM_VIEC (MaCa, ThoiGianMo, TienMatDauCa, MaNhanVien) VALUES (@MaCa, GETDATE(), @TienMatDauCa, @MaNhanVien);
END
GO

-- 6.4 Z-report: phân tách theo phương thức thanh toán + đối chiếu két
CREATE OR ALTER PROCEDURE dbo.sp_ZReport @MaCa VARCHAR(10) AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.MaCa, nv.TenNhanVien, c.ThoiGianMo, c.ThoiGianDong, c.TienMatDauCa,
           c.TongThuThucTe AS TienThucDem,
           x.SoHoaDon, x.SoHoaDonHuy, x.DoanhThuChuaThue, x.ThueGTGT, x.TienMat, x.ChuyenKhoan, x.CongNo,
           c.TienMatDauCa + x.TienMat AS TienMatLyThuyet,
           CASE WHEN c.TongThuThucTe IS NULL THEN NULL
                ELSE c.TongThuThucTe - (c.TienMatDauCa + x.TienMat) END AS ChenhLech
    FROM dbo.CA_LAM_VIEC c
    JOIN dbo.NHAN_VIEN nv ON nv.MaNhanVien = c.MaNhanVien
    CROSS APPLY (
        SELECT COUNT(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') THEN 1 END) AS SoHoaDon,
               COUNT(CASE WHEN v.TrangThai = N'Đã hủy' THEN 1 END) AS SoHoaDonHuy,
               ISNULL(SUM(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') THEN v.TongTienHang END), 0) AS DoanhThuChuaThue,
               ISNULL(SUM(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') THEN v.TienThue END), 0) AS ThueGTGT,
               ISNULL(SUM(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') AND v.HinhThuc = N'Tiền mặt'     THEN v.TongThanhToan END), 0) AS TienMat,
               ISNULL(SUM(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') AND v.HinhThuc = N'Chuyển khoản' THEN v.TongThanhToan END), 0) AS ChuyenKhoan,
               ISNULL(SUM(CASE WHEN v.TrangThai NOT IN (N'Chờ thanh toán', N'Đã hủy') AND v.HinhThuc = N'Công nợ'      THEN v.TongThanhToan END), 0) AS CongNo
        FROM dbo.vw_HoaDonTong v WHERE v.MaCa = c.MaCa
    ) x
    WHERE c.MaCa = @MaCa;
END
GO

-- 6.5 Chốt ca: nhập tiền mặt thực đếm, hệ thống trả Z-report có chênh lệch kiểm kê
CREATE OR ALTER PROCEDURE dbo.sp_DongCa @MaCa VARCHAR(10), @TienThucDem DECIMAL(18,2), @ThoiGianDong DATETIME = NULL AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa AND ThoiGianDong IS NULL)
        THROW 50003, N'Ca không tồn tại hoặc đã được chốt.', 1;
    IF @TienThucDem IS NULL OR @TienThucDem < 0 THROW 50005, N'Số tiền thực đếm không hợp lệ.', 1;
    UPDATE dbo.CA_LAM_VIEC
       SET ThoiGianDong  = ISNULL(@ThoiGianDong, CASE WHEN GETDATE() < ThoiGianMo THEN ThoiGianMo ELSE GETDATE() END),
           TongThuThucTe = @TienThucDem
     WHERE MaCa = @MaCa;
    EXEC dbo.sp_ZReport @MaCa;
END
GO

-- 6.6 Bán hàng trọn gói trong MỘT giao dịch: số HĐ tự sinh -> chi tiết -> trừ kho -> thanh toán -> định khoản
CREATE OR ALTER PROCEDURE dbo.sp_BanHang
    @MaNhanVien VARCHAR(10), @MaCa VARCHAR(10), @HinhThuc NVARCHAR(50),   -- Tiền mặt | Chuyển khoản | Công nợ đối tác
    @MaDoiTac VARCHAR(10) = NULL, @ChiTiet dbo.tt_ChiTietHD READONLY, @MaHoaDon VARCHAR(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @quyen VARCHAR(10) = (SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien);
        IF @quyen IS NULL OR @quyen NOT IN ('THUNGAN', 'GIAMSAT', 'ADMIN')
            THROW 50010, N'Tài khoản không có quyền lập hóa đơn bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa AND MaNhanVien = @MaNhanVien AND ThoiGianDong IS NULL)
            THROW 50011, N'Bạn chưa mở ca hoặc ca đã chốt. Hãy mở ca trước khi bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM @ChiTiet) THROW 50012, N'Đơn hàng chưa có món nào.', 1;
        IF @HinhThuc NOT IN (N'Tiền mặt', N'Chuyển khoản', N'Công nợ đối tác') THROW 50013, N'Hình thức thanh toán không hợp lệ.', 1;
        IF @HinhThuc = N'Công nợ đối tác'
           AND (@MaDoiTac IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @MaDoiTac))
            THROW 50014, N'Đơn ghi công nợ bắt buộc chọn khách hàng/đối tác hợp lệ.', 1;
        IF EXISTS (SELECT 1 FROM @ChiTiet c WHERE NOT EXISTS (SELECT 1 FROM dbo.MON_AN m WHERE m.MaMonAn = c.MaMonAn))
            THROW 50015, N'Có mã món không tồn tại trong thực đơn.', 1;

        DECLARE @loi NVARCHAR(400) =
            (SELECT STRING_AGG(m.TenMonAn, N', ')
             FROM @ChiTiet c JOIN dbo.MON_AN m WITH (UPDLOCK, HOLDLOCK) ON m.MaMonAn = c.MaMonAn
             WHERE m.SoLuongTon < c.SoLuong);
        IF @loi IS NOT NULL
        BEGIN
            DECLARE @msg NVARCHAR(500) = N'Không đủ tồn kho: ' + @loi;
            THROW 50016, @msg, 1;
        END

        EXEC dbo.sp_CapSoChungTu 'HD', @MaHoaDon OUTPUT;
        EXEC dbo.sp_TaoHoaDonPOS @MaHoaDon, @MaNhanVien, @MaCa, @MaDoiTac;

        INSERT dbo.CHI_TIET_HOA_DON (MaHoaDon, MaMonAn, SoLuong, DonGia)      -- trigger tự trừ tồn kho
        SELECT @MaHoaDon, c.MaMonAn, c.SoLuong, m.DonGiaBan
        FROM @ChiTiet c JOIN dbo.MON_AN m ON m.MaMonAn = c.MaMonAn;

        EXEC dbo.sp_ThanhToanVaHachToanHoaDon @MaHoaDon, @HinhThuc;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- 6.7 Duyệt hủy hóa đơn: phân quyền, bắt buộc lý do, hoàn kho, bút toán đảo, ghi log
CREATE OR ALTER PROCEDURE dbo.sp_DuyetHuyHoaDon
    @MaHoaDon VARCHAR(15), @MaNguoiDuyet VARCHAR(10), @LyDo NVARCHAR(300), @NgayHuy DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @quyen VARCHAR(10) = (SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNguoiDuyet);
        IF @quyen IS NULL OR @quyen NOT IN ('ADMIN', 'GIAMSAT', 'KETOAN')
            THROW 50030, N'Chỉ Quản lý / Giám sát ca / Kế toán mới có quyền duyệt hủy hóa đơn.', 1;
        IF LEN(LTRIM(RTRIM(ISNULL(@LyDo, N'')))) = 0 THROW 50031, N'Bắt buộc nhập lý do hủy.', 1;

        DECLARE @tt NVARCHAR(50), @mact VARCHAR(15), @dt VARCHAR(10), @tong DECIMAL(18,2);
        SELECT @tt = TrangThai, @mact = MaCT, @dt = MaDoiTac FROM dbo.HOA_DON WITH (UPDLOCK) WHERE MaHoaDon = @MaHoaDon;
        IF @tt IS NULL THROW 50032, N'Không tìm thấy hóa đơn.', 1;
        IF @tt = N'Đã hủy' THROW 50033, N'Hóa đơn này đã được hủy trước đó.', 1;
        IF @tt IN (N'Đã đối soát công nợ', N'Đã tất toán công nợ', N'Thanh toán một phần (50%)')
            THROW 50034, N'Không thể hủy: hóa đơn công nợ này đã được đối tác thanh toán (một phần hoặc toàn bộ).', 1;

        SELECT @tong = TongThanhToan FROM dbo.vw_HoaDonTong WHERE MaHoaDon = @MaHoaDon;
        SET @NgayHuy = ISNULL(@NgayHuy, GETDATE());

        IF @tt = N'Ghi nhận công nợ đối tác'
        BEGIN
            DECLARE @tk VARCHAR(15) = (SELECT MaTK3 FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @dt);
            DECLARE @du DECIMAL(18,2) =
                  ISNULL((SELECT SUM(DuNo - DuCo) FROM dbo.SO_DU_DAU WHERE MaTK3 = @tk), 0)
                + ISNULL((SELECT SUM(SoTien) FROM dbo.BUT_TOAN WHERE TKNo = @tk), 0)
                - ISNULL((SELECT SUM(SoTien) FROM dbo.BUT_TOAN WHERE TKCo = @tk), 0);
            IF @du < @tong THROW 50035, N'Không thể hủy: số dư nợ hiện tại của đối tác nhỏ hơn giá trị hóa đơn (đã thu một phần).', 1;
        END

        UPDATE m SET m.SoLuongTon = m.SoLuongTon + ct.SoLuong
        FROM dbo.MON_AN m JOIN dbo.CHI_TIET_HOA_DON ct ON ct.MaMonAn = m.MaMonAn
        WHERE ct.MaHoaDon = @MaHoaDon;

        UPDATE dbo.HOA_DON SET TrangThai = N'Đã hủy' WHERE MaHoaDon = @MaHoaDon;

        IF @mact IS NOT NULL
        BEGIN
            DECLARE @digits VARCHAR(15) = SUBSTRING(@MaHoaDon, 3, 13);
            DECLARE @maCTDao VARCHAR(15) = 'CTX' + SUBSTRING(@MaHoaDon, 3, 12);
            DECLARE @r TABLE (rn INT IDENTITY(1,1), TKNo VARCHAR(15), TKCo VARCHAR(15), SoTien DECIMAL(18,2), DienGiai NVARCHAR(250));

            INSERT @r (TKNo, TKCo, SoTien, DienGiai)
            SELECT b.TKCo, b.TKNo, b.SoTien, LEFT(N'Đảo: ' + ISNULL(b.DienGiai, N''), 250)
            FROM dbo.BUT_TOAN b
            WHERE b.MaCT IN (SELECT c.MaCT FROM dbo.CHUNG_TU c
                             WHERE c.MaLCT IN ('HDBH', 'PKT')
                               AND c.NoiDung LIKE N'%' + @digits + N'%'
                               AND c.NoiDung NOT LIKE N'Bút toán đảo%');

            INSERT dbo.CHUNG_TU (MaCT, NgayCT, NoiDung, MaLCT)
            VALUES (@maCTDao, @NgayHuy, N'Bút toán đảo hủy hóa đơn ' + @MaHoaDon, 'PKT');

            DECLARE @i INT = 1, @n INT = (SELECT COUNT(*) FROM @r), @ma VARCHAR(15);
            WHILE @i <= @n
            BEGIN
                SET @ma = 'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10));
                INSERT dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
                SELECT @ma, DienGiai, SoTien, TKNo, TKCo, @maCTDao FROM @r WHERE rn = @i;
                SET @i += 1;
            END
        END

        INSERT dbo.NHAT_KY_HUY_HD (MaHoaDon, MaNguoiHuy, ThoiGianHuy, LyDo, SoTienHuy)
        VALUES (@MaHoaDon, @MaNguoiDuyet, @NgayHuy, @LyDo, ISNULL(@tong, 0));
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- 6.8 Lập phiếu thu công nợ: kiểm tra quyền + số phiếu tự sinh + chặn thu vượt dư nợ (dùng lại sp có sẵn của bạn)
CREATE OR ALTER PROCEDURE dbo.sp_LapPhieuThu
    @MaNhanVien VARCHAR(10), @MaDoiTac VARCHAR(10), @SoTienThu DECIMAL(18,2), @HinhThuc NVARCHAR(100),
    @MaPhieuThu VARCHAR(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @quyen VARCHAR(10) = (SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien);
        IF @quyen IS NULL OR @quyen NOT IN ('ADMIN', 'KETOAN')
            THROW 50040, N'Chỉ Kế toán / Quản lý mới được lập phiếu thu.', 1;
        IF @SoTienThu IS NULL OR @SoTienThu <= 0 THROW 50041, N'Số tiền thu phải lớn hơn 0.', 1;
        IF @HinhThuc NOT IN (N'Tiền mặt', N'Chuyển khoản') THROW 50042, N'Hình thức thu không hợp lệ.', 1;
        EXEC dbo.sp_CapSoChungTu 'PT', @MaPhieuThu OUTPUT;
        EXEC dbo.sp_LapPhieuThuCongNo @MaPhieuThu, @MaDoiTac, @SoTienThu, @HinhThuc, @MaNhanVien;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- 6.9 Sổ chi tiết công nợ phải thu TK 1311 theo đối tác (2 result set: tổng hợp + chi tiết lũy kế)
CREATE OR ALTER PROCEDURE dbo.sp_SoChiTietCongNo @MaDoiTac VARCHAR(10), @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tk VARCHAR(15) = (SELECT MaTK3 FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @MaDoiTac);
    DECLARE @minDK DATE = (SELECT MIN(NgayDK) FROM dbo.SO_DU_DAU);
    IF @minDK IS NOT NULL AND @TuNgay < @minDK SET @TuNgay = @minDK;
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));

    DECLARE @dau DECIMAL(18,2) =
          ISNULL((SELECT SUM(DuNo - DuCo) FROM dbo.SO_DU_DAU WHERE MaTK3 = @tk AND NgayDK <= @TuNgay), 0)
        + ISNULL((SELECT SUM(CASE WHEN b.TKNo = @tk THEN b.SoTien ELSE -b.SoTien END)
                  FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
                  WHERE (b.TKNo = @tk OR b.TKCo = @tk) AND c.NgayCT < @tu), 0);

    SELECT MIN(c.NgayCT) AS NgayCT, c.MaCT, MAX(c.NoiDung) AS DienGiai,
           SUM(CASE WHEN b.TKNo = @tk THEN b.SoTien ELSE 0 END) AS PhatSinhNo,
           SUM(CASE WHEN b.TKCo = @tk THEN b.SoTien ELSE 0 END) AS PhatSinhCo
    INTO #ct
    FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
    WHERE (b.TKNo = @tk OR b.TKCo = @tk) AND c.NgayCT >= @tu AND c.NgayCT < @den
    GROUP BY c.MaCT;

    SELECT @dau AS DuDauKy,
           ISNULL(SUM(PhatSinhNo), 0) AS TongPhatSinhNo,
           ISNULL(SUM(PhatSinhCo), 0) AS TongPhatSinhCo,
           @dau + ISNULL(SUM(PhatSinhNo), 0) - ISNULL(SUM(PhatSinhCo), 0) AS DuCuoiKy
    FROM #ct;

    SELECT NgayCT, MaCT, DienGiai, PhatSinhNo, PhatSinhCo,
           @dau + SUM(PhatSinhNo - PhatSinhCo) OVER (ORDER BY NgayCT, MaCT ROWS UNBOUNDED PRECEDING) AS SoDu
    FROM #ct ORDER BY NgayCT, MaCT;
END
GO

-- 6.10 Bảng cân đối số phát sinh theo khoảng ngày (đủ dư đầu, phát sinh, dư cuối)
CREATE OR ALTER PROCEDURE dbo.sp_BangCanDoiPhatSinh
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF @TuNgay IS NULL OR @DenNgay IS NULL
       OR @TuNgay > @DenNgay OR @DenNgay = '99991231'
        THROW 51015, N'Khoảng ngày báo cáo không hợp lệ.', 1;

    DECLARE @SauNgayCuoi DATETIME2 =
        DATEADD(DAY, 1, CONVERT(DATETIME2, @DenNgay));

    ;WITH SoDuGoc AS
    (
        SELECT tk.MaTK3, tk.TenTK3, mo.NgayDK,
               COALESCE(mo.DuNo, 0) - COALESCE(mo.DuCo, 0) AS DuGoc
        FROM dbo.TIET_KHOAN AS tk
        OUTER APPLY
        (
            SELECT TOP (1) sd.NgayDK, sd.DuNo, sd.DuCo
            FROM dbo.SO_DU_DAU AS sd
            WHERE sd.MaTK3 = tk.MaTK3
              AND sd.NgayDK <= @TuNgay
            ORDER BY sd.NgayDK DESC
        ) AS mo
    ),
    DongHachToan AS
    (
        SELECT x.MaTK3, ct.NgayCT, x.TienNo, x.TienCo
        FROM dbo.BUT_TOAN AS bt
        JOIN dbo.CHUNG_TU AS ct ON ct.MaCT = bt.MaCT
        CROSS APPLY (VALUES
            (bt.TKNo, bt.SoTien, 0),
            (bt.TKCo, 0, bt.SoTien)
        ) AS x(MaTK3, TienNo, TienCo)
        WHERE ct.NgayCT < @SauNgayCuoi
    ),
    TongTheoTaiKhoan AS
    (
        SELECT g.MaTK3, g.TenTK3,
               CONVERT(DECIMAL(30,2), g.DuGoc) +
                   CONVERT(DECIMAL(30,2), SUM(CASE WHEN h.NgayCT < @TuNgay
                       THEN h.TienNo - h.TienCo ELSE 0 END)) AS DuDau,
               CONVERT(DECIMAL(30,2), SUM(CASE WHEN h.NgayCT >= @TuNgay
                   THEN h.TienNo ELSE 0 END)) AS PhatSinhNo,
               CONVERT(DECIMAL(30,2), SUM(CASE WHEN h.NgayCT >= @TuNgay
                   THEN h.TienCo ELSE 0 END)) AS PhatSinhCo
        FROM SoDuGoc AS g
        LEFT JOIN DongHachToan AS h
               ON h.MaTK3 = g.MaTK3
              AND (g.NgayDK IS NULL OR h.NgayCT >= g.NgayDK)
        GROUP BY g.MaTK3, g.TenTK3, g.DuGoc
    )
    SELECT
        t.MaTK3,
        t.TenTK3,
        CASE WHEN t.DuDau > 0 THEN t.DuDau ELSE 0 END AS DuNoDau,
        CASE WHEN t.DuDau < 0 THEN -t.DuDau ELSE 0 END AS DuCoDau,
        t.PhatSinhNo,
        t.PhatSinhCo,
        CASE WHEN c.DuCuoi > 0 THEN c.DuCuoi ELSE 0 END AS DuNoCuoi,
        CASE WHEN c.DuCuoi < 0 THEN -c.DuCuoi ELSE 0 END AS DuCoCuoi
    FROM TongTheoTaiKhoan AS t
    CROSS APPLY (
        VALUES (t.DuDau + t.PhatSinhNo - t.PhatSinhCo)
    ) AS c(DuCuoi)
    ORDER BY t.MaTK3;
END;
GO

-- Số hiệu tài khoản dùng khi in RDLC
CREATE OR ALTER FUNCTION dbo.fn_SoHieuTK (@MaTK3 VARCHAR(15))
RETURNS VARCHAR(10)
AS
BEGIN
    RETURN CASE
        WHEN @MaTK3 NOT LIKE '%[^0-9]%' THEN @MaTK3
        ELSE (SELECT MaTK2 FROM dbo.TIET_KHOAN WHERE MaTK3 = @MaTK3)
    END;
END;
GO


/* ---------- Sổ Nhật ký chung (S03a-DN): mỗi bút toán thành 2 dòng, Nợ trước - Có sau ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_NhatKyChung @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));
    SELECT CAST(ROW_NUMBER() OVER (ORDER BY x.NgayCT, x.MaBT, x.Ord) AS INT) AS STT,
           CAST(x.NgayCT AS DATE) AS NgayGhiSo, x.MaCT AS SoHieu, CAST(x.NgayCT AS DATE) AS NgayCT,
           CASE WHEN x.Ord = 1 THEN x.DienGiai ELSE N'' END AS DienGiai,
           N'x' AS DaGhiSoCai, x.TK, x.PSNo, x.PSCo
    FROM (
        SELECT c.NgayCT, b.MaBT, c.MaCT, ISNULL(b.DienGiai, c.NoiDung) AS DienGiai, 1 AS Ord,
               dbo.fn_SoHieuTK(b.TKNo) AS TK, b.SoTien AS PSNo, CAST(0 AS DECIMAL(18,2)) AS PSCo
        FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
        WHERE c.NgayCT >= @tu AND c.NgayCT < @den
        UNION ALL
        SELECT c.NgayCT, b.MaBT, c.MaCT, ISNULL(b.DienGiai, c.NoiDung), 2,
               dbo.fn_SoHieuTK(b.TKCo), CAST(0 AS DECIMAL(18,2)), b.SoTien
        FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
        WHERE c.NgayCT >= @tu AND c.NgayCT < @den
    ) x
    ORDER BY x.NgayCT, x.MaBT, x.Ord;
END
GO

/* ---------- Sổ Nhật ký bán hàng (S03a4-DN): 1 dòng / chứng từ bán hàng (kể cả bút toán đảo, số âm) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_NhatKyBanHang @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));
    SELECT CAST(c.NgayCT AS DATE) AS NgayGhiSo, c.MaCT AS SoHieu, CAST(c.NgayCT AS DATE) AS NgayCT,
           MAX(c.NoiDung) AS DienGiai,
           SUM(CASE WHEN b.TKNo LIKE '1111%' THEN b.SoTien WHEN b.TKCo LIKE '1111%' THEN -b.SoTien ELSE 0 END) AS TienMat,
           SUM(CASE WHEN b.TKNo LIKE '1121%' THEN b.SoTien WHEN b.TKCo LIKE '1121%' THEN -b.SoTien ELSE 0 END) AS TienGui,
           SUM(CASE WHEN b.TKNo LIKE '1311%' THEN b.SoTien WHEN b.TKCo LIKE '1311%' THEN -b.SoTien ELSE 0 END) AS PhaiThu,
           SUM(CASE WHEN b.TKCo LIKE '5111%' THEN b.SoTien WHEN b.TKNo LIKE '5111%' THEN -b.SoTien ELSE 0 END) AS DoanhThu,
           SUM(CASE WHEN b.TKCo = '33311' THEN b.SoTien WHEN b.TKNo = '33311' THEN -b.SoTien ELSE 0 END) AS ThueGTGT
    FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
    WHERE c.NgayCT >= @tu AND c.NgayCT < @den
    GROUP BY c.MaCT, c.NgayCT
    HAVING SUM(CASE WHEN b.TKCo LIKE '5111%' OR b.TKNo LIKE '5111%' OR b.TKCo = '33311' OR b.TKNo = '33311' THEN 1 ELSE 0 END) > 0
    ORDER BY c.NgayCT, c.MaCT;
END
GO

/* ---------- Sổ theo tài khoản dùng chung cho S03b-DN (Sổ Cái), S31-DN (chi tiết thanh toán với người mua),
              S07-DN (Sổ quỹ tiền mặt), S08-DN (Sổ tiền gửi), S38-DN (Sổ chi tiết các tài khoản).
              @Prefix = '131' (cấp 1/2) hoặc '1311-GRAB' (tiết khoản). Trả 2 result set: [0] tổng hợp, [1] chi tiết. ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_SoTaiKhoan @Prefix VARCHAR(15), @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @minDK DATE = (SELECT MIN(NgayDK) FROM dbo.SO_DU_DAU);
    IF @minDK IS NOT NULL AND @TuNgay < @minDK SET @TuNgay = @minDK;
    DECLARE @p VARCHAR(20) = @Prefix + '%';
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));

    DECLARE @dau DECIMAL(18,2) =
          ISNULL((SELECT SUM(DuNo - DuCo) FROM dbo.SO_DU_DAU WHERE MaTK3 LIKE @p AND NgayDK <= @TuNgay), 0)
        + ISNULL((SELECT SUM(CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE 0 END)
                       - SUM(CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE 0 END)
                  FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
                  WHERE (b.TKNo LIKE @p OR b.TKCo LIKE @p) AND c.NgayCT < @tu), 0);

    SELECT CAST(ROW_NUMBER() OVER (ORDER BY c.NgayCT, b.MaBT) AS INT) AS STT,
           CAST(c.NgayCT AS DATE) AS NgayGhiSo, c.MaCT AS SoHieu, CAST(c.NgayCT AS DATE) AS NgayCT,
           ISNULL(b.DienGiai, c.NoiDung) AS DienGiai,
           CASE WHEN b.TKNo LIKE @p THEN dbo.fn_SoHieuTK(b.TKCo) ELSE dbo.fn_SoHieuTK(b.TKNo) END AS TKDoiUng,
           CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE CAST(0 AS DECIMAL(18,2)) END AS PSNo,
           CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE CAST(0 AS DECIMAL(18,2)) END AS PSCo,
           @dau + SUM((CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE 0 END) - (CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE 0 END))
                  OVER (ORDER BY c.NgayCT, b.MaBT ROWS UNBOUNDED PRECEDING) AS Bal
    INTO #d
    FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
    WHERE (b.TKNo LIKE @p OR b.TKCo LIKE @p) AND c.NgayCT >= @tu AND c.NgayCT < @den;

    SELECT @dau AS DuDau, ISNULL(SUM(PSNo), 0) AS TongNo, ISNULL(SUM(PSCo), 0) AS TongCo,
           @dau + ISNULL(SUM(PSNo), 0) - ISNULL(SUM(PSCo), 0) AS DuCuoi
    FROM #d;

    SELECT STT, NgayGhiSo, SoHieu, NgayCT, DienGiai, TKDoiUng, PSNo, PSCo,
           CASE WHEN Bal > 0 THEN Bal ELSE CAST(0 AS DECIMAL(18,2)) END AS SoDuNo,
           CASE WHEN Bal < 0 THEN -Bal ELSE CAST(0 AS DECIMAL(18,2)) END AS SoDuCo
    FROM #d ORDER BY STT;
END
GO

/* ---------- Hóa đơn bán hàng: [0] thông tin chung, [1] dòng hàng ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_HoaDon @MaHoaDon VARCHAR(15) AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaHoaDon, NgayLap, TenNhanVien, MaCa, TenDoiTac, HinhThuc, TrangThai, TongTienHang, TienThue, TongThanhToan
    FROM dbo.vw_HoaDonTong WHERE MaHoaDon = @MaHoaDon;

    SELECT CAST(ROW_NUMBER() OVER (ORDER BY m.TenMonAn) AS INT) AS STT, m.TenMonAn, N'Phần' AS DVT,
           ct.SoLuong, ct.DonGia, ct.SoLuong * ct.DonGia AS ThanhTien
    FROM dbo.CHI_TIET_HOA_DON ct JOIN dbo.MON_AN m ON m.MaMonAn = ct.MaMonAn
    WHERE ct.MaHoaDon = @MaHoaDon ORDER BY m.TenMonAn;
END
GO

/* ---------- TỰ ĐỘNG TRỪ KHO khi bán, kể cả khi trigger bị tắt/thiếu ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_BanHang
    @MaNhanVien VARCHAR(10), @MaCa VARCHAR(10), @HinhThuc NVARCHAR(50),   -- Tiền mặt | Chuyển khoản | Công nợ đối tác
    @MaDoiTac VARCHAR(10) = NULL, @ChiTiet dbo.tt_ChiTietHD READONLY, @MaHoaDon VARCHAR(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @quyen VARCHAR(10) = (SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien);
        IF @quyen IS NULL OR @quyen NOT IN ('THUNGAN', 'GIAMSAT', 'ADMIN')
            THROW 50010, N'Tài khoản không có quyền lập hóa đơn bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa AND MaNhanVien = @MaNhanVien AND ThoiGianDong IS NULL)
            THROW 50011, N'Bạn chưa mở ca hoặc ca đã chốt. Hãy mở ca trước khi bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM @ChiTiet) THROW 50012, N'Đơn hàng chưa có món nào.', 1;
        IF @HinhThuc NOT IN (N'Tiền mặt', N'Chuyển khoản', N'Công nợ đối tác') THROW 50013, N'Hình thức thanh toán không hợp lệ.', 1;
        IF @HinhThuc = N'Công nợ đối tác'
           AND (@MaDoiTac IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @MaDoiTac))
            THROW 50014, N'Đơn ghi công nợ bắt buộc chọn khách hàng/đối tác hợp lệ.', 1;
        IF EXISTS (SELECT 1 FROM @ChiTiet c WHERE NOT EXISTS (SELECT 1 FROM dbo.MON_AN m WHERE m.MaMonAn = c.MaMonAn))
            THROW 50015, N'Có mã món không tồn tại trong thực đơn.', 1;

        DECLARE @loi NVARCHAR(400) =
            (SELECT STRING_AGG(m.TenMonAn, N', ')
             FROM @ChiTiet c JOIN dbo.MON_AN m WITH (UPDLOCK, HOLDLOCK) ON m.MaMonAn = c.MaMonAn
             WHERE m.SoLuongTon < c.SoLuong);
        IF @loi IS NOT NULL
        BEGIN
            DECLARE @msg NVARCHAR(500) = N'Không đủ tồn kho: ' + @loi;
            THROW 50016, @msg, 1;
        END

        -- ghi nhớ tồn kho trước khi bán
        DECLARE @truoc TABLE (MaMonAn VARCHAR(10) PRIMARY KEY, Ton INT);
        INSERT @truoc (MaMonAn, Ton)
        SELECT m.MaMonAn, m.SoLuongTon FROM dbo.MON_AN m JOIN @ChiTiet c ON c.MaMonAn = m.MaMonAn;

        EXEC dbo.sp_CapSoChungTu 'HD', @MaHoaDon OUTPUT;
        EXEC dbo.sp_TaoHoaDonPOS @MaHoaDon, @MaNhanVien, @MaCa, @MaDoiTac;

        INSERT dbo.CHI_TIET_HOA_DON (MaHoaDon, MaMonAn, SoLuong, DonGia)      -- trigger TRG_CTHD_QuanLyTonKho trừ kho
        SELECT @MaHoaDon, c.MaMonAn, c.SoLuong, m.DonGiaBan
        FROM @ChiTiet c JOIN dbo.MON_AN m ON m.MaMonAn = c.MaMonAn;

        -- chốt chặn: nếu trigger không chạy thì trừ trực tiếp (không bao giờ trừ 2 lần)
        UPDATE m SET m.SoLuongTon = t.Ton - c.SoLuong
        FROM dbo.MON_AN m
        JOIN @truoc t ON t.MaMonAn = m.MaMonAn
        JOIN @ChiTiet c ON c.MaMonAn = m.MaMonAn
        WHERE m.SoLuongTon <> t.Ton - c.SoLuong;

        EXEC dbo.sp_ThanhToanVaHachToanHoaDon @MaHoaDon, @HinhThuc;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

PRINT N'>>> Xong. Đã thêm thủ tục báo cáo RDLC và sửa trừ kho.';
GO

/* ---------- Sổ Nhật ký chung: mỗi bút toán thành 2 dòng, Nợ trước - Có sau ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_NhatKyChung @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));
    SELECT CAST(ROW_NUMBER() OVER (ORDER BY x.NgayCT, x.MaBT, x.Ord) AS INT) AS STT,
           CAST(x.NgayCT AS DATE) AS NgayGhiSo, x.MaCT AS SoHieu, CAST(x.NgayCT AS DATE) AS NgayCT,
           CASE WHEN x.Ord = 1 THEN x.DienGiai ELSE N'' END AS DienGiai,
           N'x' AS DaGhiSoCai, x.TK, x.PSNo, x.PSCo
    FROM (
        SELECT c.NgayCT, b.MaBT, c.MaCT, ISNULL(b.DienGiai, c.NoiDung) AS DienGiai, 1 AS Ord,
               dbo.fn_SoHieuTK(b.TKNo) AS TK, b.SoTien AS PSNo, CAST(0 AS DECIMAL(18,2)) AS PSCo
        FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
        WHERE c.NgayCT >= @tu AND c.NgayCT < @den
        UNION ALL
        SELECT c.NgayCT, b.MaBT, c.MaCT, ISNULL(b.DienGiai, c.NoiDung), 2,
               dbo.fn_SoHieuTK(b.TKCo), CAST(0 AS DECIMAL(18,2)), b.SoTien
        FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
        WHERE c.NgayCT >= @tu AND c.NgayCT < @den
    ) x
    ORDER BY x.NgayCT, x.MaBT, x.Ord;
END
GO

/* --- Sổ Nhật ký bán hàng: 1 dòng / chứng từ bán hàng (kể cả bút toán đảo, số âm) --- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_NhatKyBanHang @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));
    SELECT CAST(c.NgayCT AS DATE) AS NgayGhiSo, c.MaCT AS SoHieu, CAST(c.NgayCT AS DATE) AS NgayCT,
           MAX(c.NoiDung) AS DienGiai,
           SUM(CASE WHEN b.TKNo LIKE '1111%' THEN b.SoTien WHEN b.TKCo LIKE '1111%' THEN -b.SoTien ELSE 0 END) AS TienMat,
           SUM(CASE WHEN b.TKNo LIKE '1121%' THEN b.SoTien WHEN b.TKCo LIKE '1121%' THEN -b.SoTien ELSE 0 END) AS TienGui,
           SUM(CASE WHEN b.TKNo LIKE '1311%' THEN b.SoTien WHEN b.TKCo LIKE '1311%' THEN -b.SoTien ELSE 0 END) AS PhaiThu,
           SUM(CASE WHEN b.TKCo LIKE '5111%' THEN b.SoTien WHEN b.TKNo LIKE '5111%' THEN -b.SoTien ELSE 0 END) AS DoanhThu,
           SUM(CASE WHEN b.TKCo = '33311' THEN b.SoTien WHEN b.TKNo = '33311' THEN -b.SoTien ELSE 0 END) AS ThueGTGT
    FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
    WHERE c.NgayCT >= @tu AND c.NgayCT < @den
    GROUP BY c.MaCT, c.NgayCT
    HAVING SUM(CASE WHEN b.TKCo LIKE '5111%' OR b.TKNo LIKE '5111%' OR b.TKCo = '33311' OR b.TKNo = '33311' THEN 1 ELSE 0 END) > 0
    ORDER BY c.NgayCT, c.MaCT;
END
GO

/* ---------- Sổ theo tài khoản dùng chung cho S03b-DN (Sổ Cái), S31-DN (chi tiết thanh toán với người mua),
              S07-DN (Sổ quỹ tiền mặt), S08-DN (Sổ tiền gửi), S38-DN (Sổ chi tiết các tài khoản).
              @Prefix = '131' (cấp 1/2) hoặc '1311-GRAB' (tiết khoản). Trả 2 result set: [0] tổng hợp, [1] chi tiết. ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_SoTaiKhoan @Prefix VARCHAR(15), @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @minDK DATE = (SELECT MIN(NgayDK) FROM dbo.SO_DU_DAU);
    IF @minDK IS NOT NULL AND @TuNgay < @minDK SET @TuNgay = @minDK;
    DECLARE @p VARCHAR(20) = @Prefix + '%';
    DECLARE @tu DATETIME = @TuNgay, @den DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));

    DECLARE @dau DECIMAL(18,2) =
          ISNULL((SELECT SUM(DuNo - DuCo) FROM dbo.SO_DU_DAU WHERE MaTK3 LIKE @p AND NgayDK <= @TuNgay), 0)
        + ISNULL((SELECT SUM(CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE 0 END)
                       - SUM(CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE 0 END)
                  FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
                  WHERE (b.TKNo LIKE @p OR b.TKCo LIKE @p) AND c.NgayCT < @tu), 0);

    SELECT CAST(ROW_NUMBER() OVER (ORDER BY c.NgayCT, b.MaBT) AS INT) AS STT,
           CAST(c.NgayCT AS DATE) AS NgayGhiSo, c.MaCT AS SoHieu, CAST(c.NgayCT AS DATE) AS NgayCT,
           ISNULL(b.DienGiai, c.NoiDung) AS DienGiai,
           CASE WHEN b.TKNo LIKE @p THEN dbo.fn_SoHieuTK(b.TKCo) ELSE dbo.fn_SoHieuTK(b.TKNo) END AS TKDoiUng,
           CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE CAST(0 AS DECIMAL(18,2)) END AS PSNo,
           CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE CAST(0 AS DECIMAL(18,2)) END AS PSCo,
           @dau + SUM((CASE WHEN b.TKNo LIKE @p THEN b.SoTien ELSE 0 END) - (CASE WHEN b.TKCo LIKE @p THEN b.SoTien ELSE 0 END))
                  OVER (ORDER BY c.NgayCT, b.MaBT ROWS UNBOUNDED PRECEDING) AS Bal
    INTO #d
    FROM dbo.BUT_TOAN b JOIN dbo.CHUNG_TU c ON c.MaCT = b.MaCT
    WHERE (b.TKNo LIKE @p OR b.TKCo LIKE @p) AND c.NgayCT >= @tu AND c.NgayCT < @den;

    SELECT @dau AS DuDau, ISNULL(SUM(PSNo), 0) AS TongNo, ISNULL(SUM(PSCo), 0) AS TongCo,
           @dau + ISNULL(SUM(PSNo), 0) - ISNULL(SUM(PSCo), 0) AS DuCuoi
    FROM #d;

    SELECT STT, NgayGhiSo, SoHieu, NgayCT, DienGiai, TKDoiUng, PSNo, PSCo,
           CASE WHEN Bal > 0 THEN Bal ELSE CAST(0 AS DECIMAL(18,2)) END AS SoDuNo,
           CASE WHEN Bal < 0 THEN -Bal ELSE CAST(0 AS DECIMAL(18,2)) END AS SoDuCo
    FROM #d ORDER BY STT;
END
GO

/* ---------- Hóa đơn bán hàng: [0] thông tin chung, [1] dòng hàng ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_RPT_HoaDon @MaHoaDon VARCHAR(15) AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaHoaDon, NgayLap, TenNhanVien, MaCa, TenDoiTac, HinhThuc, TrangThai, TongTienHang, TienThue, TongThanhToan
    FROM dbo.vw_HoaDonTong WHERE MaHoaDon = @MaHoaDon;

    SELECT CAST(ROW_NUMBER() OVER (ORDER BY m.TenMonAn) AS INT) AS STT, m.TenMonAn, N'Phần' AS DVT,
           ct.SoLuong, ct.DonGia, ct.SoLuong * ct.DonGia AS ThanhTien
    FROM dbo.CHI_TIET_HOA_DON ct JOIN dbo.MON_AN m ON m.MaMonAn = ct.MaMonAn
    WHERE ct.MaHoaDon = @MaHoaDon ORDER BY m.TenMonAn;
END
GO

/* ---------- TỰ ĐỘNG TRỪ KHO khi bán, kể cả khi trigger bị tắt/thiếu ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_BanHang
    @MaNhanVien VARCHAR(10), @MaCa VARCHAR(10), @HinhThuc NVARCHAR(50),   -- Tiền mặt | Chuyển khoản | Công nợ đối tác
    @MaDoiTac VARCHAR(10) = NULL, @ChiTiet dbo.tt_ChiTietHD READONLY, @MaHoaDon VARCHAR(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @quyen VARCHAR(10) = (SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien);
        IF @quyen IS NULL OR @quyen NOT IN ('THUNGAN', 'GIAMSAT', 'ADMIN')
            THROW 50010, N'Tài khoản không có quyền lập hóa đơn bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.CA_LAM_VIEC WHERE MaCa = @MaCa AND MaNhanVien = @MaNhanVien AND ThoiGianDong IS NULL)
            THROW 50011, N'Bạn chưa mở ca hoặc ca đã chốt. Hãy mở ca trước khi bán hàng.', 1;
        IF NOT EXISTS (SELECT 1 FROM @ChiTiet) THROW 50012, N'Đơn hàng chưa có món nào.', 1;
        IF @HinhThuc NOT IN (N'Tiền mặt', N'Chuyển khoản', N'Công nợ đối tác') THROW 50013, N'Hình thức thanh toán không hợp lệ.', 1;
        IF @HinhThuc = N'Công nợ đối tác'
           AND (@MaDoiTac IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.KHACHHANG_DOITAC WHERE MaDoiTac = @MaDoiTac))
            THROW 50014, N'Đơn ghi công nợ bắt buộc chọn khách hàng/đối tác hợp lệ.', 1;
        IF EXISTS (SELECT 1 FROM @ChiTiet c WHERE NOT EXISTS (SELECT 1 FROM dbo.MON_AN m WHERE m.MaMonAn = c.MaMonAn))
            THROW 50015, N'Có mã món không tồn tại trong thực đơn.', 1;

        DECLARE @loi NVARCHAR(400) =
            (SELECT STRING_AGG(m.TenMonAn, N', ')
             FROM @ChiTiet c JOIN dbo.MON_AN m WITH (UPDLOCK, HOLDLOCK) ON m.MaMonAn = c.MaMonAn
             WHERE m.SoLuongTon < c.SoLuong);
        IF @loi IS NOT NULL
        BEGIN
            DECLARE @msg NVARCHAR(500) = N'Không đủ tồn kho: ' + @loi;
            THROW 50016, @msg, 1;
        END

        -- ghi nhớ tồn kho trước khi bán
        DECLARE @truoc TABLE (MaMonAn VARCHAR(10) PRIMARY KEY, Ton INT);
        INSERT @truoc (MaMonAn, Ton)
        SELECT m.MaMonAn, m.SoLuongTon FROM dbo.MON_AN m JOIN @ChiTiet c ON c.MaMonAn = m.MaMonAn;

        EXEC dbo.sp_CapSoChungTu 'HD', @MaHoaDon OUTPUT;
        EXEC dbo.sp_TaoHoaDonPOS @MaHoaDon, @MaNhanVien, @MaCa, @MaDoiTac;

        INSERT dbo.CHI_TIET_HOA_DON (MaHoaDon, MaMonAn, SoLuong, DonGia)      -- trigger TRG_CTHD_QuanLyTonKho trừ kho
        SELECT @MaHoaDon, c.MaMonAn, c.SoLuong, m.DonGiaBan
        FROM @ChiTiet c JOIN dbo.MON_AN m ON m.MaMonAn = c.MaMonAn;

        -- chốt chặn: nếu trigger không chạy thì trừ trực tiếp (không bao giờ trừ 2 lần)
        UPDATE m SET m.SoLuongTon = t.Ton - c.SoLuong
        FROM dbo.MON_AN m
        JOIN @truoc t ON t.MaMonAn = m.MaMonAn
        JOIN @ChiTiet c ON c.MaMonAn = m.MaMonAn
        WHERE m.SoLuongTon <> t.Ton - c.SoLuong;

        EXEC dbo.sp_ThanhToanVaHachToanHoaDon @MaHoaDon, @HinhThuc;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

PRINT N'>>> Xong. Đã thêm thủ tục báo cáo RDLC và sửa trừ kho.';
GO


-- Ràng buộc trạng thái hóa đơn
IF OBJECT_ID(N'dbo.CK_HoaDon_TrangThai', N'C') IS NULL
    ALTER TABLE dbo.HOA_DON WITH CHECK ADD CONSTRAINT CK_HoaDon_TrangThai
    CHECK (TrangThai IN (
        N'Chờ thanh toán',
        N'Đã thanh toán (Tiền mặt)',
        N'Đã thanh toán (Chuyển khoản)',
        N'Ghi nhận công nợ đối tác',
        N'Đã đối soát công nợ',
        N'Thanh toán một phần (50%)',
        N'Đã tất toán công nợ',
        N'Đã hủy'
    ));
GO

IF OBJECT_ID(N'dbo.CK_HoaDon_CongNo_DoiTac', N'C') IS NULL
    ALTER TABLE dbo.HOA_DON WITH CHECK ADD CONSTRAINT CK_HoaDon_CongNo_DoiTac
    CHECK (TrangThai <> N'Ghi nhận công nợ đối tác' OR MaDoiTac IS NOT NULL);
GO

IF OBJECT_ID(N'dbo.CK_PhieuThu_HinhThuc', N'C') IS NULL
    ALTER TABLE dbo.PHIEU_THU WITH CHECK ADD CONSTRAINT CK_PhieuThu_HinhThuc
    CHECK (HinhThuc IN (N'Tiền mặt', N'Chuyển khoản', N'Chuyển khoản NH Vietcombank'));
GO

IF OBJECT_ID(N'dbo.CK_ButToan_KhacTaiKhoan', N'C') IS NULL
    ALTER TABLE dbo.BUT_TOAN WITH CHECK ADD CONSTRAINT CK_ButToan_KhacTaiKhoan
    CHECK (TKNo <> TKCo);
GO

IF OBJECT_ID(N'dbo.CK_SoDuDau_MotBen', N'C') IS NULL
    ALTER TABLE dbo.SO_DU_DAU WITH CHECK ADD CONSTRAINT CK_SoDuDau_MotBen
    CHECK (NOT (DuNo > 0 AND DuCo > 0));
GO

IF OBJECT_ID(N'dbo.CK_CaLamViec_ThoiGian', N'C') IS NULL
    ALTER TABLE dbo.CA_LAM_VIEC WITH CHECK ADD CONSTRAINT CK_CaLamViec_ThoiGian
    CHECK (ThoiGianDong IS NULL OR ThoiGianDong >= ThoiGianMo);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.HOA_DON') AND name = N'UQ_HoaDon_MaCT'
)
    CREATE UNIQUE INDEX UQ_HoaDon_MaCT
        ON dbo.HOA_DON(MaCT) WHERE MaCT IS NOT NULL;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.PHIEU_THU') AND name = N'UQ_PhieuThu_MaCT'
)
    CREATE UNIQUE INDEX UQ_PhieuThu_MaCT
        ON dbo.PHIEU_THU(MaCT) WHERE MaCT IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.CK_DoiTac_DienThoai', N'C') IS NULL
    ALTER TABLE dbo.KHACHHANG_DOITAC ADD CONSTRAINT CK_DoiTac_DienThoai
    CHECK (DienThoai IS NULL OR (DienThoai NOT LIKE '%[^0-9]%' AND LEN(DienThoai) BETWEEN 8 AND 15));
GO

IF OBJECT_ID(N'dbo.CK_DoiTac_Email', N'C') IS NULL
    ALTER TABLE dbo.KHACHHANG_DOITAC ADD CONSTRAINT CK_DoiTac_Email
    CHECK (Email IS NULL OR Email LIKE '%_@__%.__%');
GO

IF OBJECT_ID(N'dbo.CK_TieuKhoan_PhanCap', N'C') IS NULL
    ALTER TABLE dbo.TIEU_KHOAN ADD CONSTRAINT CK_TieuKhoan_PhanCap
    CHECK (MaTK2 LIKE MaTK1 + '%');
GO

IF OBJECT_ID(N'dbo.CK_TietKhoan_PhanCap', N'C') IS NULL
    ALTER TABLE dbo.TIET_KHOAN ADD CONSTRAINT CK_TietKhoan_PhanCap
    CHECK (MaTK3 LIKE MaTK2 + '%');
GO

-- Mỗi nhân viên chỉ có một ca chưa đóng
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.CA_LAM_VIEC') AND name = N'UQ_CaLamViec_DangMo'
)
    CREATE UNIQUE INDEX UQ_CaLamViec_DangMo
        ON dbo.CA_LAM_VIEC(MaNhanVien) WHERE ThoiGianDong IS NULL;
GO

-- Dãy cấp mã bút toán
IF OBJECT_ID(N'dbo.Seq_MaBT', N'SO') IS NULL
BEGIN
    DECLARE @SoBatDau INT;

    SELECT @SoBatDau = ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaBT, 3, 13))), 99) + 1
    FROM dbo.BUT_TOAN
    WHERE MaBT LIKE 'BT%';

    SET @SoBatDau = CASE WHEN @SoBatDau < 100 THEN 100 ELSE @SoBatDau END;

    DECLARE @LenhTaoDay NVARCHAR(200) =
        N'CREATE SEQUENCE dbo.Seq_MaBT AS INT START WITH '
        + CONVERT(NVARCHAR(11), @SoBatDau) + N' INCREMENT BY 1;';

    EXEC sys.sp_executesql @LenhTaoDay;
END;
GO

-- Kiểm soát tồn kho khi thay đổi chi tiết hóa đơn
CREATE OR ALTER TRIGGER dbo.TRG_CTHD_QuanLyTonKho
ON dbo.CHI_TIET_HOA_DON
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.HOA_DON AS hd
        JOIN (
            SELECT MaHoaDon FROM inserted
            UNION
            SELECT MaHoaDon FROM deleted
        ) AS u ON u.MaHoaDon = hd.MaHoaDon
        WHERE hd.TrangThai <> N'Chờ thanh toán'
    )
    BEGIN
        RAISERROR(N'Lỗi kiểm soát nội bộ: Không được phép chỉnh sửa chi tiết hóa đơn đã thanh toán hoặc đã hủy!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    WITH BienDongBan AS (
        SELECT MaMonAn, SUM(DeltaSL) AS ChenhLechBan
        FROM (
            SELECT MaMonAn, SoLuong AS DeltaSL FROM inserted
            UNION ALL
            SELECT MaMonAn, -SoLuong AS DeltaSL FROM deleted
        ) AS t
        GROUP BY MaMonAn
    )
    SELECT MaMonAn, ChenhLechBan
    INTO #TmpBienDong
    FROM BienDongBan;

    IF EXISTS (
        SELECT 1
        FROM dbo.MON_AN AS m
        JOIN #TmpBienDong AS b ON b.MaMonAn = m.MaMonAn
        WHERE b.ChenhLechBan > 0 AND m.SoLuongTon < b.ChenhLechBan
    )
    BEGIN
        RAISERROR(N'Lỗi kiểm soát kho: Số lượng món ăn/thức uống xuất bán vượt quá tồn kho hiện có!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    UPDATE m
    SET m.SoLuongTon = m.SoLuongTon - b.ChenhLechBan
    FROM dbo.MON_AN AS m
    JOIN #TmpBienDong AS b ON b.MaMonAn = m.MaMonAn;
END;
GO

-- Bảo vệ bút toán đã ghi sổ
CREATE OR ALTER TRIGGER dbo.TRG_BUT_TOAN_BatBien
ON dbo.BUT_TOAN
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    RAISERROR(N'Nguyên tắc kế toán: Không được phép sửa hoặc xóa bút toán đã ghi sổ!', 16, 1);
    ROLLBACK TRANSACTION;
END;
GO

-- Tạo hóa đơn tại quầy POS
CREATE OR ALTER PROCEDURE dbo.sp_TaoHoaDonPOS
    @MaHoaDon VARCHAR(15),
    @MaNhanVien VARCHAR(10),
    @MaCa VARCHAR(10),
    @MaDoiTac VARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.CA_LAM_VIEC
        WHERE MaCa = @MaCa AND ThoiGianDong IS NULL
    )
    BEGIN
        RAISERROR(N'Ca làm việc không tồn tại hoặc đã đóng ca, không thể lập hóa đơn mới!', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.HOA_DON
        (MaHoaDon, NgayLap, TrangThai, MaNhanVien, MaCa, MaDoiTac, MaCT)
    VALUES
        (@MaHoaDon, GETDATE(), N'Chờ thanh toán', @MaNhanVien, @MaCa, @MaDoiTac, NULL);
END;
GO

-- Hạch toán doanh thu, thuế GTGT và giá vốn
CREATE OR ALTER PROCEDURE dbo.sp_ThanhToanVaHachToanHoaDon
    @MaHoaDon VARCHAR(15),
    @HinhThucThanhToan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TrangThai NVARCHAR(50),
                @TrangThaiMoi NVARCHAR(50),
                @MaDoiTac VARCHAR(10),
                @NgayLap DATETIME,
                @TKNoThuTien VARCHAR(15),
                @MaCT_DT VARCHAR(15),
                @MaCT_GV VARCHAR(15);

        SELECT @TrangThai = TrangThai,
               @MaDoiTac = MaDoiTac,
               @NgayLap = NgayLap
        FROM dbo.HOA_DON
        WHERE MaHoaDon = @MaHoaDon;

        IF @TrangThai IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy mã hóa đơn cần thanh toán!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @TrangThai <> N'Chờ thanh toán'
        BEGIN
            RAISERROR(N'Chỉ được phép thanh toán các hóa đơn đang ở trạng thái Chờ thanh toán!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @HinhThucThanhToan = N'Tiền mặt'
        BEGIN
            SET @TKNoThuTien = '1111-TMAT';
            SET @TrangThaiMoi = N'Đã thanh toán (Tiền mặt)';
        END
        ELSE IF @HinhThucThanhToan = N'Chuyển khoản'
        BEGIN
            SET @TKNoThuTien = '1121-POS';
            SET @TrangThaiMoi = N'Đã thanh toán (Chuyển khoản)';
        END
        ELSE IF @HinhThucThanhToan = N'Công nợ đối tác'
        BEGIN
            IF @MaDoiTac IS NULL
            BEGIN
                RAISERROR(N'Hóa đơn ghi nhận công nợ bắt buộc phải gắn Mã khách hàng/đối tác!', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;

            SELECT @TKNoThuTien = MaTK3
            FROM dbo.KHACHHANG_DOITAC
            WHERE MaDoiTac = @MaDoiTac;

            SET @TrangThaiMoi = N'Ghi nhận công nợ đối tác';
        END
        ELSE
        BEGIN
            RAISERROR(N'Hình thức thanh toán không hợp lệ!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        DECLARE @DT_MonAn DECIMAL(18, 2) = 0,
                @DT_Nuoc DECIMAL(18, 2) = 0,
                @TongDT DECIMAL(18, 2) = 0,
                @TienThueVAT DECIMAL(18, 2) = 0,
                @GV_MonAn DECIMAL(18, 2) = 0,
                @GV_Nuoc DECIMAL(18, 2) = 0;

        SELECT
            @DT_MonAn = ISNULL(SUM(CASE WHEN m.MaLoai <> 'THUCUONG' THEN ct.SoLuong * ct.DonGia ELSE 0 END), 0),
            @DT_Nuoc = ISNULL(SUM(CASE WHEN m.MaLoai = 'THUCUONG' THEN ct.SoLuong * ct.DonGia ELSE 0 END), 0)
        FROM dbo.CHI_TIET_HOA_DON AS ct
        JOIN dbo.MON_AN AS m ON m.MaMonAn = ct.MaMonAn
        WHERE ct.MaHoaDon = @MaHoaDon;

        SET @TongDT = @DT_MonAn + @DT_Nuoc;

        IF @TongDT <= 0
        BEGIN
            RAISERROR(N'Hóa đơn chưa có chi tiết món ăn để hạch toán!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SET @TienThueVAT = ROUND(@TongDT * 0.08, 0);
        SET @GV_MonAn = ROUND(@DT_MonAn * 0.35, 0);
        SET @GV_Nuoc = ROUND(@DT_Nuoc * 0.50, 0);
        SET @MaCT_DT = 'CTH' + SUBSTRING(@MaHoaDon, 3, 12);
        SET @MaCT_GV = 'CTG' + SUBSTRING(@MaHoaDon, 3, 12);

        -- Chứng từ doanh thu và thuế GTGT
        INSERT INTO dbo.CHUNG_TU (MaCT, NgayCT, NoiDung, MaLCT)
        VALUES (@MaCT_DT, @NgayLap, N'Ghi nhận doanh thu bán hàng - ' + @MaHoaDon, 'HDBH');

        IF @DT_MonAn > 0
            INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
            VALUES (
                'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
                N'Doanh thu món ăn chế biến - ' + @MaHoaDon,
                @DT_MonAn, @TKNoThuTien, '5111-PIZZA', @MaCT_DT
            );

        IF @DT_Nuoc > 0
            INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
            VALUES (
                'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
                N'Doanh thu thức uống - ' + @MaHoaDon,
                @DT_Nuoc, @TKNoThuTien, '5111-NUOC', @MaCT_DT
            );

        IF @TienThueVAT > 0
            INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
            VALUES (
                'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
                N'Thuế GTGT đầu ra 8% - ' + @MaHoaDon,
                @TienThueVAT, @TKNoThuTien, '33311', @MaCT_DT
            );

        -- Phiếu kế toán và bút toán giá vốn
        INSERT INTO dbo.CHUNG_TU (MaCT, NgayCT, NoiDung, MaLCT)
        VALUES (@MaCT_GV, @NgayLap, N'Giá vốn xuất kho theo hóa đơn ' + @MaHoaDon, 'PKT');

        IF @GV_MonAn > 0
            INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
            VALUES (
                'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
                N'Giá vốn thành phẩm món ăn - ' + @MaHoaDon,
                @GV_MonAn, '6321-GVON', '1551-BEP', @MaCT_GV
            );

        IF @GV_Nuoc > 0
            INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
            VALUES (
                'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
                N'Giá vốn nước giải khát - ' + @MaHoaDon,
                @GV_Nuoc, '6321-GVON', '1561-NUOC', @MaCT_GV
            );

        UPDATE dbo.HOA_DON
        SET TrangThai = @TrangThaiMoi,
            MaCT = @MaCT_DT
        WHERE MaHoaDon = @MaHoaDon;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Lập phiếu thu công nợ và hạch toán khoản thu
CREATE OR ALTER PROCEDURE dbo.sp_LapPhieuThuCongNo
    @MaPhieuThu VARCHAR(15),
    @MaDoiTac VARCHAR(10),
    @SoTienThu DECIMAL(18, 2),
    @HinhThuc NVARCHAR(100),
    @MaNhanVien VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TKNoTien VARCHAR(15),
                @TKCoCongNo VARCHAR(15),
                @TenDoiTac NVARCHAR(100),
                @MaCT_PT VARCHAR(15),
                @DuNoHienTai DECIMAL(18, 2) = 0,
                @NgayThu DATETIME = GETDATE();

        SELECT @TKCoCongNo = MaTK3,
               @TenDoiTac = TenDoiTac
        FROM dbo.KHACHHANG_DOITAC
        WHERE MaDoiTac = @MaDoiTac;

        IF @TKCoCongNo IS NULL
        BEGIN
            RAISERROR(N'Mã đối tác không tồn tại trong danh mục!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SELECT @DuNoHienTai = ISNULL(sdd.DuNo, 0)
            + ISNULL((SELECT SUM(SoTien) FROM dbo.BUT_TOAN WHERE TKNo = @TKCoCongNo), 0)
            - ISNULL((SELECT SUM(SoTien) FROM dbo.BUT_TOAN WHERE TKCo = @TKCoCongNo), 0)
        FROM dbo.KHACHHANG_DOITAC AS dt
        LEFT JOIN dbo.SO_DU_DAU AS sdd ON sdd.MaTK3 = dt.MaTK3
        WHERE dt.MaDoiTac = @MaDoiTac;

        IF @SoTienThu > @DuNoHienTai
        BEGIN
            RAISERROR(N'Lỗi kiểm soát công nợ: Số tiền thu vượt quá dư nợ hiện tại của đối tác!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SET @TKNoTien = CASE WHEN @HinhThuc = N'Tiền mặt' THEN '1111-TMAT' ELSE '1121-VCB' END;
        SET @MaCT_PT = 'CTP' + SUBSTRING(@MaPhieuThu, 3, 12);

        INSERT INTO dbo.CHUNG_TU (MaCT, NgayCT, NoiDung, MaLCT)
        VALUES (
            @MaCT_PT, @NgayThu,
            N'Thu hồi công nợ từ ' + @TenDoiTac + N' (' + @MaPhieuThu + ')', 'PT'
        );

        INSERT INTO dbo.PHIEU_THU
            (MaPhieuThu, NgayThu, SoTienThu, HinhThuc, MaNhanVien, MaDoiTac, MaCT)
        VALUES
            (@MaPhieuThu, @NgayThu, @SoTienThu, @HinhThuc, @MaNhanVien, @MaDoiTac, @MaCT_PT);

        INSERT INTO dbo.BUT_TOAN (MaBT, DienGiai, SoTien, TKNo, TKCo, MaCT)
        VALUES (
            'BT00' + CAST(NEXT VALUE FOR dbo.Seq_MaBT AS VARCHAR(10)),
            N'Thu tiền công nợ - ' + @TenDoiTac,
            @SoTienThu, @TKNoTien, @TKCoCongNo, @MaCT_PT
        );

        IF @DuNoHienTai - @SoTienThu = 0
        BEGIN
            UPDATE dbo.HOA_DON
            SET TrangThai = N'Đã tất toán công nợ'
            WHERE MaDoiTac = @MaDoiTac
              AND TrangThai IN (N'Ghi nhận công nợ đối tác', N'Thanh toán một phần (50%)');
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Bổ sung tồn kho đầu ngày
CREATE OR ALTER PROCEDURE dbo.sp_NhapKhoDauNgay
    @MaMonAn VARCHAR(10),
    @SoLuongNhap INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuongNhap <= 0
    BEGIN
        RAISERROR(N'Số lượng nhập kho phải lớn hơn 0!', 16, 1);
        RETURN;
    END;

    UPDATE dbo.MON_AN
    SET SoLuongTon = SoLuongTon + @SoLuongNhap
    WHERE MaMonAn = @MaMonAn;
END;
GO

-- Dữ liệu hóa đơn theo dòng hàng
CREATE OR ALTER PROCEDURE dbo.sp_InHoaDon
    @MaHoaDon VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT hd.MaHoaDon, hd.NgayLap, hd.TrangThai,
           nv.TenNhanVien AS ThuNgan,
           hd.MaCa,
           ISNULL(dt.TenDoiTac, N'Khách lẻ tại cửa hàng') AS KhachHang_DoiTac,
           ct.MaMonAn, m.TenMonAn, ct.SoLuong, ct.DonGia,
           ct.SoLuong * ct.DonGia AS ThanhTien,
           ROUND(ct.SoLuong * ct.DonGia * 0.08, 0) AS ThueVAT_8Pct,
           ct.SoLuong * ct.DonGia
               + ROUND(ct.SoLuong * ct.DonGia * 0.08, 0) AS TongCongThanhToan
    FROM dbo.HOA_DON AS hd
    JOIN dbo.NHAN_VIEN AS nv ON nv.MaNhanVien = hd.MaNhanVien
    LEFT JOIN dbo.KHACHHANG_DOITAC AS dt ON dt.MaDoiTac = hd.MaDoiTac
    JOIN dbo.CHI_TIET_HOA_DON AS ct ON ct.MaHoaDon = hd.MaHoaDon
    JOIN dbo.MON_AN AS m ON m.MaMonAn = ct.MaMonAn
    WHERE hd.MaHoaDon = @MaHoaDon;
END;
GO

-- Nhật ký chung trên giao diện
CREATE OR ALTER VIEW dbo.vw_SoNhatKyChung
AS
SELECT ct.NgayCT, ct.MaCT,
       lct.TenLCT AS LoaiChungTu,
       bt.MaBT, bt.DienGiai,
       bt.TKNo, tkNo.TenTK3 AS TenTKNo,
       bt.TKCo, tkCo.TenTK3 AS TenTKCo,
       bt.SoTien
FROM dbo.BUT_TOAN AS bt
JOIN dbo.CHUNG_TU AS ct ON ct.MaCT = bt.MaCT
JOIN dbo.LOAI_CHUNG_TU AS lct ON lct.MaLCT = ct.MaLCT
JOIN dbo.TIET_KHOAN AS tkNo ON tkNo.MaTK3 = bt.TKNo
JOIN dbo.TIET_KHOAN AS tkCo ON tkCo.MaTK3 = bt.TKCo;
GO

-- Tổng hợp công nợ phải thu
CREATE OR ALTER VIEW dbo.vw_TongHopCongNo_1311
AS
SELECT dt.MaDoiTac, dt.TenDoiTac, dt.DienThoai,
       dt.MaTK3 AS TietKhoanCongNo,
       ISNULL(sdd.DuNo, 0) AS DuNoDauKy,
       ISNULL(psNo.TongPSNo, 0) AS PhatSinhNo,
       ISNULL(psCo.TongPSCo, 0) AS PhatSinhCo,
       ISNULL(sdd.DuNo, 0) + ISNULL(psNo.TongPSNo, 0)
           - ISNULL(psCo.TongPSCo, 0) AS DuNoCuoiKy
FROM dbo.KHACHHANG_DOITAC AS dt
LEFT JOIN dbo.SO_DU_DAU AS sdd ON sdd.MaTK3 = dt.MaTK3
LEFT JOIN (
    SELECT TKNo, SUM(SoTien) AS TongPSNo
    FROM dbo.BUT_TOAN GROUP BY TKNo
) AS psNo ON psNo.TKNo = dt.MaTK3
LEFT JOIN (
    SELECT TKCo, SUM(SoTien) AS TongPSCo
    FROM dbo.BUT_TOAN GROUP BY TKCo
) AS psCo ON psCo.TKCo = dt.MaTK3;
GO

-- Cân đối số phát sinh toàn bộ
CREATE OR ALTER VIEW dbo.vw_BangCanDoiPhatSinh
AS
WITH TongHop AS (
    SELECT tk.MaTK3, tk.TenTK3, tk.MaTK2,
           ISNULL(sdd.DuNo, 0) AS DuNoDauKy,
           ISNULL(sdd.DuCo, 0) AS DuCoDauKy,
           ISNULL(psNo.TongNo, 0) AS PhatSinhNo,
           ISNULL(psCo.TongCo, 0) AS PhatSinhCo,
           ISNULL(sdd.DuNo, 0) - ISNULL(sdd.DuCo, 0)
               + ISNULL(psNo.TongNo, 0) - ISNULL(psCo.TongCo, 0) AS ChenhLechCuoiKy
    FROM dbo.TIET_KHOAN AS tk
    LEFT JOIN dbo.SO_DU_DAU AS sdd ON sdd.MaTK3 = tk.MaTK3
    LEFT JOIN (
        SELECT TKNo, SUM(SoTien) AS TongNo
        FROM dbo.BUT_TOAN GROUP BY TKNo
    ) AS psNo ON psNo.TKNo = tk.MaTK3
    LEFT JOIN (
        SELECT TKCo, SUM(SoTien) AS TongCo
        FROM dbo.BUT_TOAN GROUP BY TKCo
    ) AS psCo ON psCo.TKCo = tk.MaTK3
)
SELECT MaTK3, TenTK3, MaTK2,
       DuNoDauKy, DuCoDauKy, PhatSinhNo, PhatSinhCo,
       CASE WHEN ChenhLechCuoiKy > 0 THEN ChenhLechCuoiKy ELSE 0 END AS DuNoCuoiKy,
       CASE WHEN ChenhLechCuoiKy < 0 THEN ABS(ChenhLechCuoiKy) ELSE 0 END AS DuCoCuoiKy
FROM TongHop;
GO

-- Dữ liệu chi tiết công nợ phải thu
CREATE OR ALTER VIEW dbo.vw_SoChiTietCongNo_1311
AS
SELECT dt.MaDoiTac, dt.TenDoiTac,
       dt.MaTK3 AS TietKhoanCongNo,
       ct.NgayCT, ct.MaCT, bt.MaBT, bt.DienGiai,
       CASE WHEN bt.TKNo = dt.MaTK3 THEN bt.SoTien ELSE 0 END AS PhatSinhNo,
       CASE WHEN bt.TKCo = dt.MaTK3 THEN bt.SoTien ELSE 0 END AS PhatSinhCo
FROM dbo.KHACHHANG_DOITAC AS dt
JOIN dbo.BUT_TOAN AS bt ON bt.TKNo = dt.MaTK3 OR bt.TKCo = dt.MaTK3
JOIN dbo.CHUNG_TU AS ct ON ct.MaCT = bt.MaCT;
GO



-- Bán 1 món => trừ nguyên liệu theo định mức (chạy cùng trigger trừ tồn món có sẵn của bạn)
CREATE OR ALTER TRIGGER dbo.TRG_CTHD_TruNguyenLieu ON dbo.CHI_TIET_HOA_DON AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @x TABLE (MaHoaDon VARCHAR(15), MaNL VARCHAR(10), SL DECIMAL(18,4));
    ;WITH bd AS (
        SELECT MaHoaDon, MaMonAn, SUM(d) AS Delta
        FROM (SELECT MaHoaDon, MaMonAn, SoLuong AS d FROM inserted
              UNION ALL
              SELECT MaHoaDon, MaMonAn, -SoLuong FROM deleted) t
        GROUP BY MaHoaDon, MaMonAn
        HAVING SUM(d) <> 0
    )
    INSERT @x (MaHoaDon, MaNL, SL)
    SELECT bd.MaHoaDon, dm.MaNL, SUM(bd.Delta * dm.SoLuong)
    FROM bd JOIN dbo.DINH_MUC dm ON dm.MaMonAn = bd.MaMonAn
    GROUP BY bd.MaHoaDon, dm.MaNL;

    IF NOT EXISTS (SELECT 1 FROM @x) RETURN;       -- món không có định mức (nước đóng lon...) thì bỏ qua

    DECLARE @msg NVARCHAR(400) =
        (SELECT TOP 1 N'Không đủ nguyên liệu "' + n.TenNL + N'": cần ' + CONVERT(NVARCHAR(30), CAST(a.SL AS DECIMAL(18,3)))
                + N' ' + n.DonViTinh + N', còn ' + CONVERT(NVARCHAR(30), CAST(n.SoLuongTon AS DECIMAL(18,3))) + N' ' + n.DonViTinh
         FROM (SELECT MaNL, SUM(SL) AS SL FROM @x GROUP BY MaNL) a
         JOIN dbo.NGUYEN_LIEU n ON n.MaNL = a.MaNL
         WHERE a.SL > 0 AND n.SoLuongTon < a.SL
         ORDER BY n.TenNL);
    IF @msg IS NOT NULL THROW 50081, @msg, 1;

    UPDATE n SET n.SoLuongTon = n.SoLuongTon - a.SL
    FROM dbo.NGUYEN_LIEU n JOIN (SELECT MaNL, SUM(SL) AS SL FROM @x GROUP BY MaNL) a ON a.MaNL = n.MaNL;

    INSERT dbo.NHAT_KY_KHO_NL (MaNL, LoaiBienDong, SoLuong, MaHoaDon, GhiChu)
    SELECT MaNL, CASE WHEN SL > 0 THEN 'XUAT_BAN' ELSE 'HOAN_HUY' END, -SL, MaHoaDon, N'Trừ theo định mức khi bán hàng'
    FROM @x;
END
GO
-- Hủy hóa đơn => hoàn đúng lượng nguyên liệu đã trừ (đọc từ thẻ kho, không phụ thuộc định mức hiện tại)
CREATE OR ALTER TRIGGER dbo.TRG_HOA_DON_HoanNguyenLieu ON dbo.HOA_DON AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(TrangThai) RETURN;
    DECLARE @r TABLE (MaHoaDon VARCHAR(15), MaNL VARCHAR(10), SL DECIMAL(18,4));
    INSERT @r (MaHoaDon, MaNL, SL)
    SELECT l.MaHoaDon, l.MaNL, -SUM(l.SoLuong)
    FROM dbo.NHAT_KY_KHO_NL l
    JOIN inserted i ON i.MaHoaDon = l.MaHoaDon AND i.TrangThai = N'Đã hủy'
    JOIN deleted  d ON d.MaHoaDon = i.MaHoaDon AND d.TrangThai <> N'Đã hủy'
    WHERE l.LoaiBienDong IN ('XUAT_BAN', 'HOAN_HUY')
    GROUP BY l.MaHoaDon, l.MaNL
    HAVING -SUM(l.SoLuong) > 0;
    IF NOT EXISTS (SELECT 1 FROM @r) RETURN;

    UPDATE n SET n.SoLuongTon = n.SoLuongTon + a.SL
    FROM dbo.NGUYEN_LIEU n JOIN (SELECT MaNL, SUM(SL) AS SL FROM @r GROUP BY MaNL) a ON a.MaNL = n.MaNL;

    INSERT dbo.NHAT_KY_KHO_NL (MaNL, LoaiBienDong, SoLuong, MaHoaDon, GhiChu)
    SELECT MaNL, 'HOAN_HUY', SL, MaHoaDon, N'Hoàn nguyên liệu do hủy hóa đơn' FROM @r;
END
GO
-- Khóa chứng từ kho (kiểm soát nội bộ)
CREATE OR ALTER TRIGGER dbo.TRG_NK_KHO_BatBien ON dbo.NHAT_KY_KHO_NL INSTEAD OF UPDATE, DELETE AS
BEGIN
    RAISERROR(N'Kiểm soát nội bộ: không được sửa hoặc xóa thẻ kho.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO
CREATE OR ALTER TRIGGER dbo.TRG_PHIEU_NHAP_ChanXoa ON dbo.PHIEU_NHAP_KHO INSTEAD OF DELETE AS
BEGIN
    RAISERROR(N'Kiểm soát nội bộ: không được xóa phiếu nhập kho.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO


CREATE TYPE dbo.tt_NhapKho AS TABLE (
    MaNL    VARCHAR(10)   NOT NULL PRIMARY KEY,
    SoLuong DECIMAL(18,3) NOT NULL CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0)
);
CREATE TYPE dbo.tt_DinhMuc AS TABLE (
    MaNL    VARCHAR(10)   NOT NULL PRIMARY KEY,
    SoLuong DECIMAL(18,4) NOT NULL CHECK (SoLuong > 0)
);
GO
-- Nhập kho nguyên liệu: số phiếu tự sinh, cộng tồn, tính lại giá vốn bình quân gia quyền, ghi thẻ kho
CREATE OR ALTER PROCEDURE dbo.sp_NhapKhoNguyenLieu
    @MaNCC VARCHAR(10), @MaNhanVien VARCHAR(10), @GhiChu NVARCHAR(200) = NULL,
    @ChiTiet dbo.tt_NhapKho READONLY, @NgayNhap DATETIME = NULL, @MaPN VARCHAR(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF ISNULL((SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien), '') NOT IN ('ADMIN', 'GIAMSAT')
            THROW 50090, N'Chỉ Quản lý / Giám sát ca mới được lập phiếu nhập kho.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.NHA_CUNG_CAP WHERE MaNCC = @MaNCC AND NgungHopTac = 0)
            THROW 50091, N'Nhà cung cấp không tồn tại hoặc đã ngừng hợp tác.', 1;
        IF NOT EXISTS (SELECT 1 FROM @ChiTiet) THROW 50092, N'Phiếu nhập chưa có nguyên liệu nào.', 1;
        IF EXISTS (SELECT 1 FROM @ChiTiet c WHERE NOT EXISTS (SELECT 1 FROM dbo.NGUYEN_LIEU n WHERE n.MaNL = c.MaNL))
            THROW 50093, N'Có mã nguyên liệu không tồn tại.', 1;

        SET @NgayNhap = ISNULL(@NgayNhap, GETDATE());
        DECLARE @p VARCHAR(8) = 'PN' + FORMAT(@NgayNhap, 'yyMMdd'), @n INT;
        SELECT @n = ISNULL(MAX(CAST(SUBSTRING(MaPN, 9, 10) AS INT)), 0) + 1
        FROM dbo.PHIEU_NHAP_KHO WITH (UPDLOCK, HOLDLOCK) WHERE MaPN LIKE @p + '%';
        SET @MaPN = @p + FORMAT(@n, '00');

        INSERT dbo.PHIEU_NHAP_KHO (MaPN, NgayNhap, MaNCC, MaNhanVien, GhiChu, TongTien)
        SELECT @MaPN, @NgayNhap, @MaNCC, @MaNhanVien, @GhiChu, SUM(SoLuong * DonGia) FROM @ChiTiet;
        INSERT dbo.CHI_TIET_NHAP_KHO (MaPN, MaNL, SoLuong, DonGia)
        SELECT @MaPN, MaNL, SoLuong, DonGia FROM @ChiTiet;

        UPDATE n SET
            n.GiaVon = CASE WHEN n.SoLuongTon + c.SoLuong = 0 THEN c.DonGia
                            ELSE ROUND((n.SoLuongTon * n.GiaVon + c.SoLuong * c.DonGia) / (n.SoLuongTon + c.SoLuong), 2) END,
            n.SoLuongTon = n.SoLuongTon + c.SoLuong
        FROM dbo.NGUYEN_LIEU n JOIN @ChiTiet c ON c.MaNL = n.MaNL;

        INSERT dbo.NHAT_KY_KHO_NL (ThoiGian, MaNL, LoaiBienDong, SoLuong, MaPN, MaNhanVien, GhiChu)
        SELECT @NgayNhap, MaNL, 'NHAP_KHO', SoLuong, @MaPN, @MaNhanVien, N'Nhập kho từ nhà cung cấp ' + @MaNCC FROM @ChiTiet;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO
-- Kiểm kê: đưa tồn về số thực tế, bắt buộc có lý do, ghi thẻ kho
CREATE OR ALTER PROCEDURE dbo.sp_KiemKeNguyenLieu
    @MaNL VARCHAR(10), @SoLuongThucTe DECIMAL(18,3), @MaNhanVien VARCHAR(10), @LyDo NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF ISNULL((SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien), '') NOT IN ('ADMIN', 'GIAMSAT')
            THROW 50095, N'Chỉ Quản lý / Giám sát ca mới được kiểm kê kho.', 1;
        IF @SoLuongThucTe IS NULL OR @SoLuongThucTe < 0 THROW 50096, N'Số lượng thực tế không hợp lệ.', 1;
        IF LEN(LTRIM(RTRIM(ISNULL(@LyDo, N'')))) = 0 THROW 50097, N'Bắt buộc nhập lý do điều chỉnh.', 1;
        DECLARE @ton DECIMAL(18,3) = (SELECT SoLuongTon FROM dbo.NGUYEN_LIEU WITH (UPDLOCK) WHERE MaNL = @MaNL);
        IF @ton IS NULL THROW 50098, N'Không tìm thấy nguyên liệu.', 1;
        IF @ton <> @SoLuongThucTe
        BEGIN
            UPDATE dbo.NGUYEN_LIEU SET SoLuongTon = @SoLuongThucTe WHERE MaNL = @MaNL;
            INSERT dbo.NHAT_KY_KHO_NL (MaNL, LoaiBienDong, SoLuong, MaNhanVien, GhiChu)
            VALUES (@MaNL, 'KIEM_KE', @SoLuongThucTe - @ton, @MaNhanVien, @LyDo);
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO
-- Lưu toàn bộ định mức của 1 món trong một giao dịch
CREATE OR ALTER PROCEDURE dbo.sp_LuuDinhMuc
    @MaMonAn VARCHAR(10), @MaNhanVien VARCHAR(10), @DinhMuc dbo.tt_DinhMuc READONLY
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF ISNULL((SELECT MaNhomQuyen FROM dbo.NHAN_VIEN WHERE MaNhanVien = @MaNhanVien), '') NOT IN ('ADMIN', 'GIAMSAT')
            THROW 50100, N'Chỉ Quản lý / Giám sát ca mới được sửa định mức.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.MON_AN WHERE MaMonAn = @MaMonAn) THROW 50101, N'Không tìm thấy món ăn.', 1;
        IF EXISTS (SELECT 1 FROM @DinhMuc d WHERE NOT EXISTS (SELECT 1 FROM dbo.NGUYEN_LIEU n WHERE n.MaNL = d.MaNL))
            THROW 50102, N'Có mã nguyên liệu không tồn tại.', 1;
        DELETE dbo.DINH_MUC WHERE MaMonAn = @MaMonAn;
        INSERT dbo.DINH_MUC (MaMonAn, MaNL, SoLuong) SELECT @MaMonAn, MaNL, SoLuong FROM @DinhMuc;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER VIEW dbo.vw_TonKhoNguyenLieu AS
SELECT n.MaNL, n.TenNL, n.NhomNL, n.DonViTinh, n.SoLuongTon, n.TonToiThieu, n.GiaVon,
       CAST(n.SoLuongTon * n.GiaVon AS DECIMAL(18,2)) AS GiaTriTon, n.MaNCC, ISNULL(c.TenNCC, N'(chưa có)') AS TenNCC,
       CASE WHEN n.SoLuongTon = 0 THEN N'Hết hàng' WHEN n.SoLuongTon <= n.TonToiThieu THEN N'Sắp hết' ELSE N'Đủ dùng' END AS TinhTrang
FROM dbo.NGUYEN_LIEU n LEFT JOIN dbo.NHA_CUNG_CAP c ON c.MaNCC = n.MaNCC;
GO
CREATE OR ALTER VIEW dbo.vw_DinhMucMon AS
SELECT dm.MaMonAn, m.TenMonAn, dm.MaNL, n.TenNL, n.DonViTinh, dm.SoLuong, n.GiaVon,
       CAST(dm.SoLuong * n.GiaVon AS DECIMAL(18,2)) AS ChiPhi, n.SoLuongTon
FROM dbo.DINH_MUC dm JOIN dbo.MON_AN m ON m.MaMonAn = dm.MaMonAn JOIN dbo.NGUYEN_LIEU n ON n.MaNL = dm.MaNL;
GO

-- giá vốn thật theo nguyên liệu + số phần làm tối đa
CREATE OR ALTER VIEW dbo.vw_GiaVonTheoDinhMuc AS      
SELECT m.MaMonAn, m.TenMonAn, m.DonGiaBan,
       CAST(ISNULL(x.ChiPhi, 0) AS DECIMAL(18,2)) AS ChiPhiNL, ISNULL(x.SoNL, 0) AS SoNL,
       CAST(CASE WHEN m.DonGiaBan > 0 THEN ISNULL(x.ChiPhi, 0) * 100 / m.DonGiaBan ELSE 0 END AS DECIMAL(9,1)) AS TyLeGiaVon,
       x.SoPhanToiDa
FROM dbo.MON_AN m
OUTER APPLY (SELECT SUM(dm.SoLuong * n.GiaVon) AS ChiPhi, COUNT(*) AS SoNL,
                    CAST(MIN(FLOOR(n.SoLuongTon / dm.SoLuong)) AS INT) AS SoPhanToiDa
             FROM dbo.DINH_MUC dm JOIN dbo.NGUYEN_LIEU n ON n.MaNL = dm.MaNL
             WHERE dm.MaMonAn = m.MaMonAn) x;
GO
--3 phiếu nhập mẫu (đã có số phiếu, tồn và giá vốn bình quân)--
DECLARE @pn VARCHAR(15), @ct dbo.tt_NhapKho;
INSERT @ct VALUES ('NL01', 50, 17500), ('NL23', 20, 47000), ('NL24', 20, 19500);
EXEC dbo.sp_NhapKhoNguyenLieu @MaNCC='NCC01', @MaNhanVien='NV01', @GhiChu=N'Nhập bột, mì Ý, gạo đầu tuần',
     @ChiTiet=@ct, @NgayNhap='2026-11-23T08:30:00', @MaPN=@pn OUTPUT;
DELETE FROM @ct;
INSERT @ct VALUES ('NL03', 30, 164000), ('NL25', 5, 148000);
EXEC dbo.sp_NhapKhoNguyenLieu @MaNCC='NCC02', @MaNhanVien='NV01', @GhiChu=N'Phô mai, bơ',
     @ChiTiet=@ct, @NgayNhap='2026-11-26T09:00:00', @MaPN=@pn OUTPUT;
DELETE FROM @ct;
INSERT @ct VALUES ('NL13', 10, 248000), ('NL14', 8, 188000);
EXEC dbo.sp_NhapKhoNguyenLieu @MaNCC='NCC04', @MaNhanVien='NV01', @GhiChu=N'Tôm, mực tươi',
     @ChiTiet=@ct, @NgayNhap='2026-12-01T07:45:00', @MaPN=@pn OUTPUT;
GO
SELECT * FROM dbo.vw_TonKhoNguyenLieu ORDER BY NhomNL, TenNL;
SELECT * FROM dbo.vw_GiaVonTheoDinhMuc ORDER BY MaMonAn;
SELECT * FROM MON_AN;