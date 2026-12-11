using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class PhieuDangKyDAL
    {
        private const string TrangThaiDangO = "Đang ở";
        private const string TrangThaiDaTra = "Đã trả";
        private const string TrangThaiDaDay = "Đã đầy";
        private const string TrangThaiConCho = "Còn chỗ";

        public DataTable GetDanhSachDangKy()
        {
            string query = @"SELECT p.MaPhieu, s.MaSV, s.HoTen, s.GioiTinh, ph.MaPhong, ph.TenPhong, p.NgayDangKy, p.TrangThai
                            FROM PhieuDangKy p
                            JOIN SinhVien s ON p.MaSV = s.MaSV
                            JOIN Phong ph ON p.MaPhong = ph.MaPhong";
            return DatabaseConnection.ExecuteQuery(query);
        }

        public bool InsertPhieuDangKy(string maSV, string maPhong)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;
                    DECLARE @GioiTinh nvarchar(20), @SucChua int, @SoNguoiO int;

                    SELECT @GioiTinh = GioiTinh
                    FROM dbo.SinhVien WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaSV = @MaSV;
                    IF @GioiTinh IS NULL THROW 51110, 'Student does not exist.', 1;

                    IF EXISTS (
                        SELECT 1 FROM dbo.PhieuDangKy WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaSV = @MaSV AND TrangThai = @TrangThaiDangO
                    ) THROW 51111, 'Student already has an active registration.', 1;

                    SELECT @SucChua = SucChua
                    FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhong = @MaPhong AND LoaiPhong = @GioiTinh;
                    IF @SucChua IS NULL THROW 51112, 'Room does not exist or is not suitable for the student.', 1;

                    SELECT @SoNguoiO = COUNT(*)
                    FROM dbo.PhieuDangKy WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    IF @SoNguoiO >= @SucChua THROW 51113, 'Room is full.', 1;

                    INSERT INTO dbo.PhieuDangKy (MaSV, MaPhong, NgayDangKy, TrangThai)
                    VALUES (@MaSV, @MaPhong, GETDATE(), @TrangThaiDangO);

                    SELECT @SoNguoiO = COUNT(*)
                    FROM dbo.PhieuDangKy
                    WHERE MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    UPDATE dbo.Phong
                    SET SoNguoiO = @SoNguoiO,
                        TrangThai = CASE WHEN @SoNguoiO >= SucChua THEN @TrangThaiDaDay ELSE @TrangThaiConCho END
                    WHERE MaPhong = @MaPhong;

                    COMMIT TRANSACTION;
                    SELECT CAST(1 AS int);
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@TrangThaiDangO", TrangThaiDangO),
                new SqlParameter("@TrangThaiDaDay", TrangThaiDaDay),
                new SqlParameter("@TrangThaiConCho", TrangThaiConCho)
            };
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(query, parameters)) == 1;
        }

        public bool TraPhong(int maPhieu, string maPhong)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;
                    DECLARE @MaSV varchar(50), @SucChua int, @SoNguoiO int;

                    SELECT @MaSV = MaSV
                    FROM dbo.PhieuDangKy
                    WHERE MaPhieu = @MaPhieu AND MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    IF @MaSV IS NULL THROW 51130, 'Active registration was not found.', 1;

                    DECLARE @Khoa int;
                    SELECT @Khoa = 1 FROM dbo.SinhVien WITH (UPDLOCK, HOLDLOCK) WHERE MaSV = @MaSV;
                    SELECT @MaSV = MaSV
                    FROM dbo.PhieuDangKy WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @MaPhieu AND MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    IF @MaSV IS NULL THROW 51130, 'Active registration was not found.', 1;

                    SELECT @SucChua = SucChua FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
                    IF @SucChua IS NULL THROW 51131, 'Room was not found.', 1;

                    UPDATE dbo.PhieuDangKy
                    SET TrangThai = @TrangThaiDaTra
                    WHERE MaPhieu = @MaPhieu AND MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    IF @@ROWCOUNT <> 1 THROW 51130, 'Active registration was not found.', 1;

                    SELECT @SoNguoiO = COUNT(*)
                    FROM dbo.PhieuDangKy
                    WHERE MaPhong = @MaPhong AND TrangThai = @TrangThaiDangO;
                    UPDATE dbo.Phong
                    SET SoNguoiO = @SoNguoiO,
                        TrangThai = CASE WHEN @SoNguoiO >= SucChua THEN @TrangThaiDaDay ELSE @TrangThaiConCho END
                    WHERE MaPhong = @MaPhong;

                    COMMIT TRANSACTION;
                    SELECT CAST(1 AS int);
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhieu", maPhieu),
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@TrangThaiDangO", TrangThaiDangO),
                new SqlParameter("@TrangThaiDaTra", TrangThaiDaTra),
                new SqlParameter("@TrangThaiDaDay", TrangThaiDaDay),
                new SqlParameter("@TrangThaiConCho", TrangThaiConCho)
            };
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(query, parameters)) == 1;
        }

        public bool ChuyenPhong(int maPhieu, string maPhongCu, string maPhongMoi)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;
                    IF @MaPhongCu = @MaPhongMoi THROW 51123, 'New room must be different from the current room.', 1;

                    DECLARE @MaSV varchar(50), @GioiTinh nvarchar(20);
                    DECLARE @SucChuaCu int, @SucChuaMoi int, @LoaiPhongMoi nvarchar(50);
                    DECLARE @SoNguoiMoi int, @SoNguoiCu int, @RowsAffected int;

                    SELECT @MaSV = p.MaSV, @GioiTinh = s.GioiTinh
                    FROM dbo.PhieuDangKy p
                    INNER JOIN dbo.SinhVien s ON s.MaSV = p.MaSV
                    WHERE p.MaPhieu = @MaPhieu AND p.MaPhong = @MaPhongCu AND p.TrangThai = @TrangThaiDangO;
                    IF @GioiTinh IS NULL THROW 51120, 'Active registration was not found in the current room.', 1;

                    DECLARE @KhoaSinhVien int;
                    SELECT @KhoaSinhVien = 1 FROM dbo.SinhVien WITH (UPDLOCK, HOLDLOCK) WHERE MaSV = @MaSV;
                    SELECT @GioiTinh = s.GioiTinh
                    FROM dbo.PhieuDangKy p WITH (UPDLOCK, HOLDLOCK)
                    INNER JOIN dbo.SinhVien s ON s.MaSV = p.MaSV
                    WHERE p.MaPhieu = @MaPhieu AND p.MaPhong = @MaPhongCu AND p.TrangThai = @TrangThaiDangO;
                    IF @GioiTinh IS NULL THROW 51120, 'Active registration was not found in the current room.', 1;

                    IF @MaPhongCu < @MaPhongMoi
                    BEGIN
                        SELECT @SucChuaCu = SucChua FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhongCu;
                        SELECT @SucChuaMoi = SucChua, @LoaiPhongMoi = LoaiPhong FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhongMoi;
                    END
                    ELSE
                    BEGIN
                        SELECT @SucChuaMoi = SucChua, @LoaiPhongMoi = LoaiPhong FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhongMoi;
                        SELECT @SucChuaCu = SucChua FROM dbo.Phong WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhongCu;
                    END;

                    IF @SucChuaCu IS NULL THROW 51124, 'Current room was not found.', 1;
                    IF @SucChuaMoi IS NULL OR @LoaiPhongMoi <> @GioiTinh
                        THROW 51121, 'New room does not exist or is not suitable for the student.', 1;

                    SELECT @SoNguoiMoi = COUNT(*)
                    FROM dbo.PhieuDangKy WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhong = @MaPhongMoi AND TrangThai = @TrangThaiDangO;
                    IF @SoNguoiMoi >= @SucChuaMoi THROW 51122, 'New room is full.', 1;

                    UPDATE dbo.PhieuDangKy
                    SET MaPhong = @MaPhongMoi
                    WHERE MaPhieu = @MaPhieu AND MaPhong = @MaPhongCu AND TrangThai = @TrangThaiDangO;
                    SET @RowsAffected = @@ROWCOUNT;
                    IF @RowsAffected <> 1 THROW 51120, 'Active registration was not found in the current room.', 1;

                    SELECT @SoNguoiCu = COUNT(*)
                    FROM dbo.PhieuDangKy
                    WHERE MaPhong = @MaPhongCu AND TrangThai = @TrangThaiDangO;
                    UPDATE dbo.Phong
                    SET SoNguoiO = @SoNguoiCu,
                        TrangThai = CASE WHEN @SoNguoiCu >= SucChua THEN @TrangThaiDaDay ELSE @TrangThaiConCho END
                    WHERE MaPhong = @MaPhongCu;

                    SELECT @SoNguoiMoi = COUNT(*)
                    FROM dbo.PhieuDangKy
                    WHERE MaPhong = @MaPhongMoi AND TrangThai = @TrangThaiDangO;
                    UPDATE dbo.Phong
                    SET SoNguoiO = @SoNguoiMoi,
                        TrangThai = CASE WHEN @SoNguoiMoi >= SucChua THEN @TrangThaiDaDay ELSE @TrangThaiConCho END
                    WHERE MaPhong = @MaPhongMoi;

                    COMMIT TRANSACTION;
                    SELECT CAST(1 AS int);
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhieu", maPhieu),
                new SqlParameter("@MaPhongCu", maPhongCu),
                new SqlParameter("@MaPhongMoi", maPhongMoi),
                new SqlParameter("@TrangThaiDangO", TrangThaiDangO),
                new SqlParameter("@TrangThaiDaDay", TrangThaiDaDay),
                new SqlParameter("@TrangThaiConCho", TrangThaiConCho)
            };
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(query, parameters)) == 1;
        }
    }
}