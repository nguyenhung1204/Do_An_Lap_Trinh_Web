

CREATE DATABASE QL_MotorShop;
GO

USE QL_MotorShop;
GO

/* =========================
   1. BẢNG DANH MỤC – HÃNG – KHUYẾN MÃI
   ========================= */
CREATE TABLE DanhMuc
(
    MaDM INT IDENTITY(1, 1) PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE HangXe
(
    MaHang INT IDENTITY(1,1) PRIMARY KEY,
    TenHang NVARCHAR(100)
);
GO

CREATE TABLE KhuyenMai
(
    MaKM INT IDENTITY(1,1) PRIMARY KEY,
    TenKM NVARCHAR(100),
    PhanTramGiam INT CHECK (PhanTramGiam BETWEEN 1 AND 100), 
    NgayBatDau DATETIME,
    NgayKetThuc DATETIME            
);
GO

/* =========================
   2. BẢNG SẢN PHẨM, THÔNG SỐ, HÌNH ẢNH
   ========================= */
CREATE TABLE SanPham (
    MaSP INT PRIMARY KEY IDENTITY(1,1),
    TenSP NVARCHAR(200) NOT NULL,
    Gia DECIMAL(18,2),
    MoTa NVARCHAR(MAX),
    SoLuongTon INT DEFAULT 0,
    HinhAnh NVARCHAR(255),
    TrangThai NVARCHAR(50),
    MaDM INT,
    MaKM INT NULL,
    MaHang INT NULL,
    FOREIGN KEY (MaHang) REFERENCES HangXe(MaHang),
    FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM),
    FOREIGN KEY (MaKM) REFERENCES KhuyenMai(MaKM)
);
GO

CREATE TABLE ThongSoKT
(
    MaThongSo INT IDENTITY(1,1) PRIMARY KEY,
    MaSP INT NOT NULL,
    MaHang INT NOT NULL,
    DongXe NVARCHAR(100),
    DungTich NVARCHAR(50),
    CongSuat NVARCHAR(100),
    MoMenXoan NVARCHAR(100),
    HopSo NVARCHAR(50),
    TrongLuong NVARCHAR(50),
    BaoHanh NVARCHAR(50),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),
    FOREIGN KEY (MaHang) REFERENCES HangXe(MaHang)
);
GO

CREATE TABLE HinhAnhSanPham
(
    MaHinh INT IDENTITY(1,1) PRIMARY KEY,
    MaSP INT NOT NULL,
    DuongDan NVARCHAR(255) NOT NULL,
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

/* =========================
   3. BẢNG NGƯỜI DÙNG – ĐƠN HÀNG – CHI TIẾT
   ========================= */
CREATE TABLE NguoiDung (
    MaND INT IDENTITY(1, 1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE,
    MatKhau NVARCHAR(255),
    HoTen NVARCHAR(50),
    SoDienThoai VARCHAR(15),
    Email VARCHAR(50) UNIQUE,
    DiaChi NVARCHAR(200),
    VaiTro NVARCHAR(20) NOT NULL DEFAULT N'Khách hàng'
);
GO

CREATE TABLE DonHang
(
    MaDH INT IDENTITY(100001,1) PRIMARY KEY,
    NgayDat DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,0),
    PhuongThucThanhToan NVARCHAR(50),
    DiaChiGiaoHang NVARCHAR(255),
    TenNguoiNhan NVARCHAR(100),
    SDTNguoiNhan VARCHAR(15),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ xử lý',
    GhiChu NVARCHAR(255),
    MaND INT,
    MaKM INT,
    FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND),
    FOREIGN KEY (MaKM) REFERENCES KhuyenMai(MaKM)
);
GO

CREATE TABLE ChiTietDonHang (
    MaDH INT,
    MaSP INT,
    SoLuong INT CHECK (SoLuong > 0),
    ThanhTien DECIMAL(18,2),
    CONSTRAINT PK_ChiTietDH PRIMARY KEY (MaDH, MaSP),
    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

/* =========================
   4. BẢNG ĐÁNH GIÁ
   ========================= */
CREATE TABLE DanhGia
(
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,
    MaSP INT NOT NULL,
    MaND INT NOT NULL,
    SoSao INT CHECK (SoSao BETWEEN 1 AND 5),
    NhanXet NVARCHAR(MAX),
    NgayDanhGia DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),
    FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND)
);
GO


IF OBJECT_ID('dbo.ChatMessage', 'U') IS NULL
BEGIN
    CREATE TABLE ChatMessage
    (
        MaTin   INT IDENTITY(1,1) PRIMARY KEY,
        MaND    INT NOT NULL,              
        NoiDung NVARCHAR(1000) NOT NULL,   
        LaAdmin BIT NOT NULL DEFAULT 0,    
        ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_ChatMessage_NguoiDung
            FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND)
    );
END
GO


/* =========================
   5. DỮ LIỆU MẪU DANH MỤC – HÃNG – KHUYẾN MÃI
   ========================= */
INSERT INTO DanhMuc (TenDM) VALUES
(N'Sportbike'),
(N'Nakedbike / Roadster'),
(N'Cruiser'),
(N'Touring'),
(N'Adventure'),
(N'Bagger'),
(N'Classic'),
(N'Cafe Racer'),
(N'Phụ kiện - Phụ tùng');
GO

INSERT INTO HangXe (TenHang)
VALUES
(N'Honda'),
(N'Yamaha'),
(N'BMW'),
(N'Ducati'),
(N'Harley'),
(N'Royal Enfield'),
(N'Kawasaki'),
(N'Givi'),
(N'Motowolf');
GO

INSERT INTO KhuyenMai (TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc)
VALUES
(N'Khuyến mãi Tết Nguyên Đán', 15, '2025-01-01', '2025-01-30'),
(N'Giảm giá mùa hè', 10, '2025-06-01', '2025-06-30'),
(N'Ưu đãi Black Friday', 25, '2025-11-25', '2025-11-30'),
(N'Khuyến mãi Giáng Sinh', 20, '2025-12-20', '2025-12-31');
GO

/* =========================
   6. DỮ LIỆU SẢN PHẨM
   ========================= */
INSERT INTO SanPham (TenSP, Gia, MoTa, SoLuongTon, HinhAnh, TrangThai, MaDM, MaKM, MaHang) VALUES
-- YAMAHA
(N'Yamaha R1',                    820000000, N'', 4,  N'Yamaha R1.jpg',                    N'Còn hàng', 1, NULL, 2),

-- HONDA
(N'Honda CBR1000RR 3',           850000000, N'', 3,  N'Honda CBR1000RR 3.jpg',            N'Còn hàng', 1, NULL, 1),

-- KAWASAKI – ZX-10R (Sportbike) + W800 (Classic)
(N'Ninja ZX-10R ABS 1',          729000000, N'', 2,  N'Ninja ZX-10R ABS 1.jpg',           N'Còn hàng', 1, NULL, 7),
(N'Ninja ZX-10R ABS 2',          729000000, N'', 2,  N'Ninja ZX-10R ABS 2.jpg',           N'Còn hàng', 1, NULL, 7),
(N'Ninja ZX-10R ABS 3',          729000000, N'', 2,  N'Ninja ZX-10R ABS 3.jpg',           N'Còn hàng', 1, NULL, 7),
(N'Ninja ZX-10R ABS 4',          729000000, N'', 2,  N'Ninja ZX-10R ABS 4.jpg',           N'Còn hàng', 1, NULL, 7),
(N'W800 ABS 1',                  319000000, N'', 4,  N'W800 ABS 1.jpg',                    N'Còn hàng', 7, NULL, 7),
(N'W800 ABS 2',                  319000000, N'', 4,  N'W800 ABS 2.jpg',                    N'Còn hàng', 7, NULL, 7),
(N'W800 ABS 3',                  319000000, N'', 4,  N'W800 ABS 3.jpg',                    N'Còn hàng', 7, NULL, 7),
(N'W800 ABS 4',                  319000000, N'', 4,  N'W800 ABS 4.jpg',                    N'Còn hàng', 7, NULL, 7),

-- ROYAL ENFIELD – Adventure + Classic/Cafe
(N'Himalayan 1',                 149000000, N'', 6,  N'Himalayan 1.jpg',                   N'Còn hàng', 5, NULL, 6),
(N'Himalayan 2',                 149000000, N'', 6,  N'Himalayan 2.jpg',                   N'Còn hàng', 5, NULL, 6),
(N'Himalayan 3',                 149000000, N'', 6,  N'Himalayan 3.jpg',                   N'Còn hàng', 5, NULL, 6),
(N'Interceptor 1',               198000000, N'', 5,  N'Interceptor 1.jpg',                 N'Còn hàng', 7, NULL, 6),
(N'Interceptor 2',               198000000, N'', 5,  N'Interceptor 2.jpg',                 N'Còn hàng', 7, NULL, 6),
(N'Continental GT 1',            205000000, N'', 5,  N'Continental GT 1.jpg',              N'Còn hàng', 8, NULL, 6),
(N'Continental GT 2',            205000000, N'', 5,  N'Continental GT 2.jpg',              N'Còn hàng', 8, NULL, 6),
(N'Continental GT 3',            205000000, N'', 5,  N'Continental GT 3.jpg',              N'Còn hàng', 8, NULL, 6),
(N'Continental GT 4',            205000000, N'', 5,  N'Continental GT 4.jpg',              N'Còn hàng', 8, NULL, 6),

-- BMW – XR/GS/RT/S1000R/R18
(N'BMW F 900 XR 3',              420000000, N'', 6,  N'BMW F 900 XR 3.jpg',                N'Còn hàng', 5, NULL, 3),
(N'BMW R 1250 GS Adventure 1',   620000000, N'', 3,  N'BMW R 1250 GS Adventure 1.jpg',     N'Còn hàng', 5, NULL, 3),
(N'BMW R 1250 GS Adventure 2',   620000000, N'', 3,  N'BMW R 1250 GS Adventure 2.jpg',     N'Còn hàng', 5, NULL, 3),
(N'BMW R 1250 GS Adventure 3',   620000000, N'', 3,  N'BMW R 1250 GS Adventure 3.jpg',     N'Còn hàng', 5, NULL, 3),
(N'BMW R 1250 GS Adventure 4',   620000000, N'', 3,  N'BMW R 1250 GS Adventure 4.jpg',     N'Còn hàng', 5, NULL, 3),
(N'BMW R 1250 RT 1',             650000000, N'', 3,  N'BMW R 1250 RT 1.jpg',               N'Còn hàng', 4, NULL, 3),
(N'BMW R 1250 RT 2',             650000000, N'', 3,  N'BMW R 1250 RT 2.jpg',               N'Còn hàng', 4, NULL, 3),
(N'BMW S 1000 R 1',              590000000, N'', 5,  N'BMW S 1000 R 1.jpg',                N'Còn hàng', 2, NULL, 3),
(N'BMW R 18 3',                 1139000000, N'', 2,  N'BMW R 18 3.jpg',                    N'Còn hàng', 3, NULL, 3),
(N'BMW R 18 B 1',               1139000000, N'', 2,  N'BMW R 18 B 1.jpg',                  N'Còn hàng', 6, NULL, 3),
(N'BMW R 18 Transcontinental 1',1339000000, N'', 2,  N'BMW R 18 Transcontinental 1.jpg',    N'Còn hàng', 6, NULL, 3),

-- DUCATI
(N'Ducati Panigale V4',         1250000000, N'', 2,  N'Ducati Panigale V4.jpg',            N'Còn hàng', 1, NULL, 4),

-- HARLEY-DAVIDSON – Touring/Bagger
(N'Harley Road Glide 1',         999000000, N'', 3,  N'Harley Road Glide 1.jpg',           N'Còn hàng', 4, NULL, 5),
(N'Harley Road Glide 2',         999000000, N'', 3,  N'Harley Road Glide 2.jpg',           N'Còn hàng', 4, NULL, 5),
(N'Harley Road Glide 3',         999000000, N'', 3,  N'Harley Road Glide 3.jpg',           N'Còn hàng', 4, NULL, 5),
(N'Harley Street Glide 1',       979000000, N'', 3,  N'Harley Street Glide 1.jpg',         N'Còn hàng', 4, NULL, 5),
(N'Harley Street Glide 2',       979000000, N'', 3,  N'Harley Street Glide 2.jpg',         N'Còn hàng', 4, NULL, 5),
(N'Harley Street Glide 3',       979000000, N'', 3,  N'Harley Street Glide 3.jpg',         N'Còn hàng', 4, NULL, 5),
(N'Harley Road King Special 1',  899000000, N'', 3,  N'Harley Road King Special 1.jpg',    N'Còn hàng', 4, NULL, 5),
(N'Harley Road King Special 2',  899000000, N'', 3,  N'Harley Road King Special 2.jpg',    N'Còn hàng', 4, NULL, 5),
(N'Harley Road King Special 3',  899000000, N'', 3,  N'Harley Road King Special 3.jpg',    N'Còn hàng', 4, NULL, 5),

-- PHỤ KIỆN
(N'kính chắn gió moto',             750000, N'', 40, N'kính chắn gió moto.jpg',            N'Còn hàng', 9, NULL, 8),
(N'khóa chống trộm',                 590000, N'', 60, N'khóa chống trộm.jpg',               N'Còn hàng', 9, NULL, 9),
(N'găng tay bảo hộ',                 350000, N'', 80, N'găng tay bảo hộ.jpg',               N'Còn hàng', 9, NULL, 9),
(N'gia-do-dien-thoai-motowolf-mh1-kep-ghi-dong-mau-do', 
                                     290000, N'', 70, N'gia-do-dien-thoai-motowolf-mh1-kep-ghi-dong-mau-do.jpg', N'Còn hàng', 9, NULL, 9),
(N'Nón bảo hiểm full face',        1500000, N'', 25, N'Nón bảo hiểm full face.jpg',        N'Còn hàng', 9, NULL, 9),
(N'ống xả',                        2200000, N'', 20, N'ống xã.jpg',                         N'Còn hàng', 9, NULL, 8);
GO

/* =========================
   7. THÔNG SỐ KỸ THUẬT CHO 3 XE CHÍNH
   ========================= */
INSERT INTO ThongSoKT (MaSP, MaHang, DongXe, DungTich, CongSuat, MoMenXoan, HopSo, TrongLuong, BaoHanh)
SELECT MaSP, MaHang,
       N'Superbike', N'1103cc', N'214 HP', N'124 Nm', N'6 số', N'198 kg', N'2 năm'
FROM SanPham WHERE TenSP = N'Ducati Panigale V4';

INSERT INTO ThongSoKT (MaSP, MaHang, DongXe, DungTich, CongSuat, MoMenXoan, HopSo, TrongLuong, BaoHanh)
SELECT MaSP, MaHang,
       N'Sportbike', N'1000cc', N'214 HP', N'112 Nm', N'6 số', N'201 kg', N'3 năm'
FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3';

INSERT INTO ThongSoKT (MaSP, MaHang, DongXe, DungTich, CongSuat, MoMenXoan, HopSo, TrongLuong, BaoHanh)
SELECT MaSP, MaHang,
       N'Sportbike', N'998cc', N'200 HP', N'112 Nm', N'6 số', N'200 kg', N'3 năm'
FROM SanPham WHERE TenSP = N'Yamaha R1';
GO

/* =========================
   8. HÌNH ẢNH PHỤ CHO 3 XE
   ========================= */
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Ducati Panigale V4.jpg'  FROM SanPham WHERE TenSP = N'Ducati Panigale V4';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Ducati Panigale V4_1.jpg'FROM SanPham WHERE TenSP = N'Ducati Panigale V4';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Ducati Panigale V4_2.jpg'FROM SanPham WHERE TenSP = N'Ducati Panigale V4';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Ducati Panigale V4_3.jpg'FROM SanPham WHERE TenSP = N'Ducati Panigale V4';

INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Honda CBR1000RR.jpg'   FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Honda CBR1000RR_1.jpg' FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Honda CBR1000RR_2.jpg' FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Honda CBR1000RR_3.jpg' FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3';

INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Yamaha R1.jpg'   FROM SanPham WHERE TenSP = N'Yamaha R1';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Yamaha R1_1.jpg' FROM SanPham WHERE TenSP = N'Yamaha R1';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Yamaha R1_2.jpg' FROM SanPham WHERE TenSP = N'Yamaha R1';
INSERT INTO HinhAnhSanPham (MaSP, DuongDan)
SELECT MaSP, N'Yamaha R1_3.jpg' FROM SanPham WHERE TenSP = N'Yamaha R1';
GO

/* =========================
   9. NGƯỜI DÙNG (ADMIN + USER)
   ========================= */
INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, DiaChi, VaiTro)
VALUES 
('admin', N'Admin@123', N'Quản trị viên', NULL, 'admin@example.com', NULL, N'Admin');

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, DiaChi)
VALUES
('user1', N'User123', N'Nguyễn Văn A', '0987654321', 'user1@gmail.com', N'456 Đường Lê Lợi, Hà Nội'),
('user2', N'User123', N'Trần Thị B', '0912345678', 'user2@gmail.com', N'789 Đường Trần Hưng Đạo, Hà Nội'),
('user3', N'User123', N'Phạm Văn C', '0909876543', 'user3@gmail.com', N'321 Đường Hai Bà Trưng, Hà Nội');
GO

/* =========================
   10. ĐƠN HÀNG DEMO CHO ADMIN
   ========================= */
DECLARE @MaSP_YamahaR1 INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Yamaha R1');
DECLARE @MaSP_Ducati   INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Ducati Panigale V4');
DECLARE @MaSP_Honda    INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3');

DECLARE @MaND_Admin INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE TenDangNhap = 'admin');
DECLARE @MaND_User1 INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE TenDangNhap = 'user1');
DECLARE @MaND_User2 INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE TenDangNhap = 'user2');

/* Đơn hàng 1 – Chờ xử lý */
INSERT INTO DonHang (NgayDat, TongTien, PhuongThucThanhToan, DiaChiGiaoHang,
                     TenNguoiNhan, SDTNguoiNhan, TrangThai, GhiChu, MaND, MaKM)
VALUES (GETDATE(), 1000000000, N'Tiền mặt',
        N'123 Đường ABC, Hà Nội',
        N'Nguyễn Văn A', '0909000001',
        N'Chờ xử lý',
        N'Giao buổi tối giúp em.', 
        @MaND_User1, NULL);

DECLARE @MaDH1 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, ThanhTien)
VALUES
(@MaDH1, @MaSP_YamahaR1, 1,
 (SELECT Gia FROM SanPham WHERE MaSP = @MaSP_YamahaR1));

/* Đơn hàng 2 – Đang giao */
INSERT INTO DonHang (NgayDat, TongTien, PhuongThucThanhToan, DiaChiGiaoHang,
                     TenNguoiNhan, SDTNguoiNhan, TrangThai, GhiChu, MaND, MaKM)
VALUES (DATEADD(DAY,-1,GETDATE()), 2000000000, N'Chuyển khoản',
        N'456 Đường XYZ, TP.HCM',
        N'Trần Thị B', '0909000002',
        N'Đang giao',
        N'Vui lòng kiểm tra kỹ ngoại hình xe.', 
        @MaND_User2, NULL);

DECLARE @MaDH2 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, ThanhTien)
VALUES
(@MaDH2, @MaSP_Ducati, 1,
 (SELECT Gia FROM SanPham WHERE MaSP = @MaSP_Ducati));

/* Đơn hàng 3 – Hoàn thành */
INSERT INTO DonHang (NgayDat, TongTien, PhuongThucThanhToan, DiaChiGiaoHang,
                     TenNguoiNhan, SDTNguoiNhan, TrangThai, GhiChu, MaND, MaKM)
VALUES (DATEADD(DAY,-3,GETDATE()), 800000000, N'Tiền mặt',
        N'789 Đường DEF, Đà Nẵng',
        N'Phạm Văn C', '0909000003',
        N'Hoàn thành',
        N'Xe chạy rất êm.', 
        @MaND_User1, NULL);

DECLARE @MaDH3 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, ThanhTien)
VALUES
(@MaDH3, @MaSP_Honda, 1,
 (SELECT Gia FROM SanPham WHERE MaSP = @MaSP_Honda));

/* Đơn hàng 4 – dùng làm Tin nhắn / Hỗ trợ */
INSERT INTO DonHang (NgayDat, TongTien, PhuongThucThanhToan, DiaChiGiaoHang,
                     TenNguoiNhan, SDTNguoiNhan, TrangThai, GhiChu, MaND, MaKM)
VALUES (GETDATE(), 500000, N'Thanh toán online',
        N'12 Nguyễn Trãi, Hà Nội',
        N'Ngô Thị D', '0909555666',
        N'Chờ xử lý',
        N'Cho em hỏi xe này còn màu đen không?',
        @MaND_User2, NULL);
GO

/* =========================
   11. ĐÁNH GIÁ / KHIẾU NẠI DEMO
   ========================= */
DECLARE @MaSP_YamahaR1_2 INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Yamaha R1');
DECLARE @MaSP_Ducati_2   INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Ducati Panigale V4');
DECLARE @MaSP_Honda_2    INT  = (SELECT TOP 1 MaSP FROM SanPham WHERE TenSP = N'Honda CBR1000RR 3');

DECLARE @MaND_User1_2 INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE TenDangNhap = 'user1');
DECLARE @MaND_User2_2 INT = (SELECT TOP 1 MaND FROM NguoiDung WHERE TenDangNhap = 'user2');

INSERT INTO DanhGia (MaSP, MaND, SoSao, NhanXet)
VALUES
(@MaSP_YamahaR1_2, @MaND_User1_2, 5, N'Xe chạy bốc, máy êm, rất hài lòng.'),
(@MaSP_Ducati_2,   @MaND_User2_2, 3, N'Ngoại hình đẹp nhưng hơi nóng, mong shop tư vấn thêm.'),
(@MaSP_Honda_2,    @MaND_User1_2, 2, N'Âm thanh pô không như mô tả, cần hỗ trợ đổi.');
GO

/* =========================
   12. KIỂM TRA NHANH
   ========================= */
SELECT COUNT(*) AS SoSanPham   FROM SanPham;
SELECT COUNT(*) AS SoNguoiDung FROM NguoiDung;
SELECT COUNT(*) AS SoDonHang   FROM DonHang;
SELECT COUNT(*) AS SoDanhGia   FROM DanhGia;
GO
select * from   sửa lại phần data base các thuộc tính của bảng đơn hàng



IF OBJECT_ID('dbo.fn_DoanhThu7NgayGanNhat', 'IF') IS NOT NULL
    DROP FUNCTION dbo.fn_DoanhThu7NgayGanNhat;
GO

CREATE FUNCTION dbo.fn_DoanhThu7NgayGanNhat()
RETURNS @Result TABLE
(
    Ngay      DATE,
    DoanhThu  DECIMAL(18,2)
)
AS
BEGIN
    ;WITH Days AS
    (
        -- Ngày bắt đầu = hôm nay - 6
        SELECT CAST(CONVERT(date, DATEADD(DAY, -6, GETDATE())) AS date) AS Ngay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay)
        FROM Days
        WHERE Ngay < CAST(GETDATE() AS date)
    )
    INSERT @Result
    SELECT 
        d.Ngay,
        ISNULL(SUM(DH.TongTien), 0) AS DoanhThu
    FROM Days d
    LEFT JOIN DonHang DH
        ON CAST(DH.NgayDat AS date) = d.Ngay
       AND DH.TrangThai IN (N'Hoàn thành', N'Đã hoàn thành') -- chỉ tính hóa đơn hoàn thành
    GROUP BY d.Ngay
    ORDER BY d.Ngay;

    RETURN;
END;
GO
select * from NguoiDung