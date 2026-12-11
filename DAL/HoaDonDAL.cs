using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        private const string TrangThaiChuaThanhToan = "Chưa thanh toán";
        private const string TrangThaiDaThanhToan = "Đã thanh toán";

        public DataTable GetAllHoaDon()
        {
            string query = @"SELECT h.MaHD, h.MaPhong, p.TenPhong, h.Thang, h.Nam,
                                    h.DienCu, h.DienMoi, h.NuocCu, h.NuocMoi,
                                    h.TienPhong, h.TongTien, h.TrangThai
                             FROM HoaDon h
                             JOIN Phong p ON h.MaPhong = p.MaPhong
                             ORDER BY h.Nam DESC, h.Thang DESC";
            return DatabaseConnection.ExecuteQuery(query);
        }

        public bool ExistsHoaDonForPeriod(string maPhong, int thang, int nam)
        {
            string query = @"SELECT TOP (1) 1 FROM dbo.HoaDon WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };
            return DatabaseConnection.ExecuteScalar(query, parameters) != null;
        }

        public bool InsertHoaDon(HoaDonDTO hd)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;
                    IF EXISTS (
                        SELECT 1 FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam
                    ) THROW 51105, 'An invoice already exists for this room and billing period.', 1;

                    INSERT INTO dbo.HoaDon (MaPhong, Thang, Nam, DienCu, DienMoi, NuocCu, NuocMoi, TienPhong, TongTien, TrangThai)
                    VALUES (@MaPhong, @Thang, @Nam, @DienCu, @DienMoi, @NuocCu, @NuocMoi, @TienPhong, @TongTien, @TrangThai);

                    COMMIT TRANSACTION;
                    SELECT CAST(1 AS int);
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH;";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaPhong", hd.MaPhong),
                new SqlParameter("@Thang", hd.Thang),
                new SqlParameter("@Nam", hd.Nam),
                new SqlParameter("@DienCu", hd.DienCu),
                new SqlParameter("@DienMoi", hd.DienMoi),
                new SqlParameter("@NuocCu", hd.NuocCu),
                new SqlParameter("@NuocMoi", hd.NuocMoi),
                new SqlParameter("@TienPhong", hd.TienPhong),
                new SqlParameter("@TongTien", hd.TongTien),
                new SqlParameter("@TrangThai", TrangThaiChuaThanhToan)
            };
            return Convert.ToInt32(DatabaseConnection.ExecuteScalar(query, parameters)) == 1;
        }

        public bool ThanhToanHoaDon(int maHD)
        {
            string query = "UPDATE HoaDon SET TrangThai = @TrangThai WHERE MaHD = @MaHD";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@TrangThai", TrangThaiDaThanhToan)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public DataTable GetThongKeTongQuan()
        {
            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM PhieuDangKy WHERE TrangThai = @TrangThaiDangO) AS TongSVDangO,
                    (SELECT COUNT(*) FROM Phong WHERE TrangThai = @TrangThaiConCho) AS SoPhongTrong,
                    (SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon WHERE TrangThai = @TrangThaiDaThanhToan) AS TongDoanhThu,
                    (SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon WHERE TrangThai = @TrangThaiChuaThanhToan) AS TienChuaThu";
            SqlParameter[] parameters =
            {
                new SqlParameter("@TrangThaiDangO", "Đang ở"),
                new SqlParameter("@TrangThaiConCho", "Còn chỗ"),
                new SqlParameter("@TrangThaiDaThanhToan", TrangThaiDaThanhToan),
                new SqlParameter("@TrangThaiChuaThanhToan", TrangThaiChuaThanhToan)
            };
            return DatabaseConnection.ExecuteQuery(query, parameters);
        }
    }
}