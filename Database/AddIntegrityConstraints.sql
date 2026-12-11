USE [QL_KyTucXa];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Phong', N'U') IS NULL OR OBJECT_ID(N'dbo.SinhVien', N'U') IS NULL OR OBJECT_ID(N'dbo.PhieuDangKy', N'U') IS NULL OR OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL OR OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    ;THROW 51100, N'Required KTX tables are missing.', 1;
END;

IF EXISTS (SELECT 1 FROM dbo.Phong WHERE SucChua <= 0 OR SoNguoiO < 0 OR SoNguoiO > SucChua OR GiaPhong <= 0)
BEGIN
    ;THROW 51101, N'Phong data violates capacity or price rules.', 1;
END;
IF EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaPhong IS NULL OR Thang NOT BETWEEN 1 AND 12 OR Nam NOT BETWEEN 2000 AND 9999 OR DienCu < 0 OR DienMoi < DienCu OR NuocCu < 0 OR NuocMoi < NuocCu OR TienPhong < 0 OR TongTien < 0)
BEGIN
    ;THROW 51102, N'HoaDon data violates period, meter, or amount rules.', 1;
END;
IF EXISTS (SELECT 1 FROM dbo.PhieuDangKy WHERE MaSV IS NULL OR MaPhong IS NULL OR NgayDangKy IS NULL OR TrangThai IS NULL)
BEGIN
    ;THROW 51103, N'PhieuDangKy contains incomplete rows.', 1;
END;
IF EXISTS (SELECT MaSV FROM dbo.PhieuDangKy WHERE TrangThai = N'Đang ở' GROUP BY MaSV HAVING COUNT(*) > 1)
BEGIN
    ;THROW 51104, N'A student has multiple active registrations.', 1;
END;

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Phong_Capacity' AND parent_object_id = OBJECT_ID(N'dbo.Phong'))
        ALTER TABLE dbo.Phong WITH CHECK ADD CONSTRAINT CK_Phong_Capacity CHECK (SucChua > 0 AND SoNguoiO >= 0 AND SoNguoiO <= SucChua);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Phong_GiaPhong_Positive' AND parent_object_id = OBJECT_ID(N'dbo.Phong'))
        ALTER TABLE dbo.Phong WITH CHECK ADD CONSTRAINT CK_Phong_GiaPhong_Positive CHECK (GiaPhong > 0);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PhieuDangKy_RequiredFields' AND parent_object_id = OBJECT_ID(N'dbo.PhieuDangKy'))
        ALTER TABLE dbo.PhieuDangKy WITH CHECK ADD CONSTRAINT CK_PhieuDangKy_RequiredFields CHECK (MaSV IS NOT NULL AND MaPhong IS NOT NULL AND NgayDangKy IS NOT NULL AND TrangThai IS NOT NULL);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_RequiredRoom' AND parent_object_id = OBJECT_ID(N'dbo.HoaDon'))
        ALTER TABLE dbo.HoaDon WITH CHECK ADD CONSTRAINT CK_HoaDon_RequiredRoom CHECK (MaPhong IS NOT NULL);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_Period' AND parent_object_id = OBJECT_ID(N'dbo.HoaDon'))
        ALTER TABLE dbo.HoaDon WITH CHECK ADD CONSTRAINT CK_HoaDon_Period CHECK (Thang BETWEEN 1 AND 12 AND Nam BETWEEN 2000 AND 9999);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_MeterReadings' AND parent_object_id = OBJECT_ID(N'dbo.HoaDon'))
        ALTER TABLE dbo.HoaDon WITH CHECK ADD CONSTRAINT CK_HoaDon_MeterReadings CHECK (DienCu >= 0 AND DienMoi >= DienCu AND NuocCu >= 0 AND NuocMoi >= NuocCu);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_Amounts' AND parent_object_id = OBJECT_ID(N'dbo.HoaDon'))
        ALTER TABLE dbo.HoaDon WITH CHECK ADD CONSTRAINT CK_HoaDon_Amounts CHECK (TienPhong >= 0 AND TongTien >= 0);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PhieuDangKy') AND name = N'UX_PhieuDangKy_OneActivePerStudent')
        CREATE UNIQUE INDEX UX_PhieuDangKy_OneActivePerStudent ON dbo.PhieuDangKy(MaSV) WHERE TrangThai = N'Đang ở';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.HoaDon') AND name = N'UX_HoaDon_RoomPeriod')
    BEGIN
        IF EXISTS (SELECT MaPhong, Thang, Nam FROM dbo.HoaDon GROUP BY MaPhong, Thang, Nam HAVING COUNT(*) > 1)
        BEGIN
            PRINT N'Unique invoice index skipped because duplicate room periods already exist; a trigger below blocks new duplicates.';
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.HoaDon') AND name = N'IX_HoaDon_RoomPeriod')
                CREATE INDEX IX_HoaDon_RoomPeriod ON dbo.HoaDon(MaPhong, Thang, Nam);
        END
        ELSE
            CREATE UNIQUE INDEX UX_HoaDon_RoomPeriod ON dbo.HoaDon(MaPhong, Thang, Nam);
    END;

    UPDATE ph
    SET SoNguoiO = residents.ActiveCount,
        TrangThai = CASE WHEN residents.ActiveCount >= ph.SucChua THEN NCHAR(272) + NCHAR(227) + N' ' + NCHAR(273) + NCHAR(7847) + N'y'
                         ELSE NCHAR(67) + NCHAR(242) + NCHAR(110) + N' ' + NCHAR(99) + NCHAR(104) + NCHAR(7895) END
    FROM dbo.Phong ph
    CROSS APPLY (
        SELECT COUNT(*) AS ActiveCount
        FROM dbo.PhieuDangKy p
        WHERE p.MaPhong = ph.MaPhong AND p.TrangThai = NCHAR(272) + N'ang ' + NCHAR(7903)
    ) residents
    WHERE ph.SoNguoiO <> residents.ActiveCount
       OR ph.TrangThai <> CASE WHEN residents.ActiveCount >= ph.SucChua THEN NCHAR(272) + NCHAR(227) + N' ' + NCHAR(273) + NCHAR(7847) + N'y'
                               ELSE NCHAR(67) + NCHAR(242) + NCHAR(110) + N' ' + NCHAR(99) + NCHAR(104) + NCHAR(7895) END;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
CREATE OR ALTER TRIGGER dbo.TR_HoaDon_PreventDuplicateRoomPeriod
ON dbo.HoaDon
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(MaPhong) AND NOT UPDATE(Thang) AND NOT UPDATE(Nam)
        RETURN;

    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.HoaDon h WITH (UPDLOCK, HOLDLOCK)
            ON h.MaPhong = i.MaPhong
           AND h.Thang = i.Thang
           AND h.Nam = i.Nam
           AND h.MaHD <> i.MaHD
    )
        THROW 51105, 'Only one invoice is allowed per room and billing period.', 1;
END;
GO