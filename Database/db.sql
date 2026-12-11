
CREATE DATABASE QL_KyTucXa;
GO

USE QL_KyTucXa;
GO

-- 2. Bảng Phòng
CREATE TABLE Phong (
    MaPhong VARCHAR(10) PRIMARY KEY,
    TenPhong NVARCHAR(50) NOT NULL,
    LoaiPhong NVARCHAR(10) NOT NULL CHECK (LoaiPhong IN (N'Nam', N'Nữ')),
    SucChua INT NOT NULL DEFAULT 8,
    SoNguoiO INT NOT NULL DEFAULT 0,
    GiaPhong DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Còn chỗ'
);
GO

-- 3. Bảng Sinh Viên
CREATE TABLE SinhVien (
    MaSV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(5) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh DATE NULL,
    Lop VARCHAR(20) NULL,
    SoDienThoai VARCHAR(15) UNIQUE NULL
);
GO

-- 4. Bảng Phiếu Đăng Ký
CREATE TABLE PhieuDangKy (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    MaSV VARCHAR(10) NOT NULL,
    MaPhong VARCHAR(10) NOT NULL,
    NgayDangKy DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(20) DEFAULT N'Đã duyệt',
    CONSTRAINT FK_Phieu_SinhVien FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV),
    CONSTRAINT FK_Phieu_Phong FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);
GO

USE QL_KyTucXa;
GO

-- 1. Bảng Tài Khoản đăng nhập & phân quyền
CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTenHienThi NVARCHAR(100) NOT NULL,
    Quyen NVARCHAR(20) NOT NULL -- 'Admin' hoặc 'NhanVien'
);

INSERT INTO TaiKhoan VALUES 
('admin', '123456', N'Admin KTX', 'Admin'),
('nhanvien', '123456', N'Nhân Viên KTX', 'NhanVien');

-- 2. Bảng Hóa Đơn Điện - Nước & Tiền Phòng
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong VARCHAR(10),
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    DienCu INT NOT NULL,
    DienMoi INT NOT NULL,
    NuocCu INT NOT NULL,
    NuocMoi INT NOT NULL,
    TienPhong DECIMAL(18,0) NOT NULL,
    TongTien DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL -- N'Chưa thanh toán' hoặc N'Đã thanh toán',
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);
GO