using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class PhongDAL
    {
        public DataTable GetAllPhong()
        {
            string query = "SELECT MaPhong, TenPhong, LoaiPhong, SucChua, SoNguoiO, GiaPhong, TrangThai FROM Phong";
            return DatabaseConnection.ExecuteQuery(query);
        }

        public DataTable GetPhongConChoTheoGioiTinh(string gioiTinh)
        {
            string query = @"SELECT MaPhong, TenPhong, LoaiPhong, SucChua, SoNguoiO, GiaPhong, TrangThai
                            FROM Phong
                            WHERE ISNULL(SoNguoiO, 0) < ISNULL(SucChua, 0)
                              AND LoaiPhong = @GioiTinh
                            ORDER BY TenPhong";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@GioiTinh", gioiTinh)
            };
            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public bool ExistsPhong(string maPhong)
        {
            string query = "SELECT TOP (1) 1 FROM Phong WHERE MaPhong = @MaPhong";
            SqlParameter[] parameters = { new SqlParameter("@MaPhong", maPhong) };
            return DatabaseConnection.ExecuteQuery(query, parameters).Rows.Count > 0;
        }

        public DataTable SearchPhong(string keyword)
        {
            string query = @"SELECT MaPhong, TenPhong, LoaiPhong, SucChua, SoNguoiO, GiaPhong, TrangThai 
                            FROM Phong 
                            WHERE MaPhong LIKE @kw OR TenPhong LIKE @kw OR TrangThai LIKE @kw";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };
            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public bool InsertPhong(PhongDTO phong)
        {
            string query = @"INSERT INTO Phong (MaPhong, TenPhong, LoaiPhong, SucChua, SoNguoiO, GiaPhong, TrangThai)
                            VALUES (@MaPhong, @TenPhong, @LoaiPhong, @SucChua, 0, @GiaPhong, N'Còn chỗ')";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaPhong", phong.MaPhong),
                new SqlParameter("@TenPhong", phong.TenPhong),
                new SqlParameter("@LoaiPhong", phong.LoaiPhong),
                new SqlParameter("@SucChua", phong.SucChua),
                new SqlParameter("@GiaPhong", phong.GiaPhong)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdatePhong(PhongDTO phong)
        {
            string query = @"UPDATE Phong 
                            SET TenPhong = @TenPhong, LoaiPhong = @LoaiPhong, SucChua = @SucChua, GiaPhong = @GiaPhong 
                            WHERE MaPhong = @MaPhong";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaPhong", phong.MaPhong),
                new SqlParameter("@TenPhong", phong.TenPhong),
                new SqlParameter("@LoaiPhong", phong.LoaiPhong),
                new SqlParameter("@SucChua", phong.SucChua),
                new SqlParameter("@GiaPhong", phong.GiaPhong)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeletePhong(string maPhong)
        {
            string query = "DELETE FROM Phong WHERE MaPhong = @MaPhong";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaPhong", maPhong)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
