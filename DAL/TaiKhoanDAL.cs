using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO? DangNhap(string user, string pass)
        {
            string query = "SELECT TenDangNhap, HoTenHienThi, Quyen FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";
            SqlParameter[] parameters = {
                new SqlParameter("@user", user),
                new SqlParameter("@pass", pass)
            };
            DataTable dt = DatabaseConnection.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                return new TaiKhoanDTO
                {
                    TenDangNhap = r["TenDangNhap"].ToString()!,
                    HoTenHienThi = r["HoTenHienThi"].ToString()!,
                    Quyen = r["Quyen"].ToString()!
                };
            }
            return null;
        }
    }
}