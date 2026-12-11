using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class SinhVienDAL
    {
        public DataTable GetAllSinhVien()
        {
            string query = "SELECT MaSV, HoTen, GioiTinh, NgaySinh, Lop, SoDienThoai FROM SinhVien";
            return DatabaseConnection.ExecuteQuery(query);
        }

        public bool ExistsSinhVien(string maSV)
        {
            string query = "SELECT TOP (1) 1 FROM SinhVien WHERE MaSV = @MaSV";
            SqlParameter[] parameters = { new SqlParameter("@MaSV", maSV) };
            return DatabaseConnection.ExecuteQuery(query, parameters).Rows.Count > 0;
        }

        public DataTable SearchSinhVien(string keyword)
        {
            string query = @"SELECT MaSV, HoTen, GioiTinh, NgaySinh, Lop, SoDienThoai 
                            FROM SinhVien 
                            WHERE MaSV LIKE @kw OR HoTen LIKE @kw OR Lop LIKE @kw";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };
            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public bool InsertSinhVien(SinhVienDTO sv)
        {
            string query = @"INSERT INTO SinhVien (MaSV, HoTen, GioiTinh, NgaySinh, Lop, SoDienThoai)
                            VALUES (@MaSV, @HoTen, @GioiTinh, @NgaySinh, @Lop, @SoDienThoai)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", sv.MaSV),
                new SqlParameter("@HoTen", sv.HoTen),
                new SqlParameter("@GioiTinh", sv.GioiTinh),
                new SqlParameter("@NgaySinh", (object?)sv.NgaySinh ?? DBNull.Value),
                new SqlParameter("@Lop", sv.Lop),
                new SqlParameter("@SoDienThoai", sv.SoDienThoai)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateSinhVien(SinhVienDTO sv)
        {
            string query = @"UPDATE SinhVien 
                            SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, Lop = @Lop, SoDienThoai = @SoDienThoai 
                            WHERE MaSV = @MaSV";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", sv.MaSV),
                new SqlParameter("@HoTen", sv.HoTen),
                new SqlParameter("@GioiTinh", sv.GioiTinh),
                new SqlParameter("@NgaySinh", (object?)sv.NgaySinh ?? DBNull.Value),
                new SqlParameter("@Lop", sv.Lop),
                new SqlParameter("@SoDienThoai", sv.SoDienThoai)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteSinhVien(string maSV)
        {
            string query = "DELETE FROM SinhVien WHERE MaSV = @MaSV";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", maSV)
            };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}