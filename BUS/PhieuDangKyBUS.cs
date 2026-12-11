using System.Data;
using DAL;
using Microsoft.Data.SqlClient;

namespace BUS
{
    public class PhieuDangKyBUS
    {
        private readonly PhieuDangKyDAL dal = new PhieuDangKyDAL();
        private readonly PhongDAL phongDAL = new PhongDAL();

        public DataTable GetDanhSachDangKy() => dal.GetDanhSachDangKy();
        public DataTable GetDanhSachPhongTheoGioiTinh(string gioiTinh) => phongDAL.GetPhongConChoTheoGioiTinh(gioiTinh);

        public string DangKyPhong(string maSV, string maPhong)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maPhong))
                return "Vui lòng chọn sinh viên và phòng!";
            try
            {
                return dal.InsertPhieuDangKy(maSV, maPhong) ? "SUCCESS" : "Đăng ký thất bại!";
            }
            catch (SqlException ex)
            {
                return GetDangKyError(ex);
            }
            catch
            {
                return "Không thể hoàn tất đăng ký. Vui lòng thử lại.";
            }
        }

        public string TraPhong(int maPhieu, string maPhong)
        {
            try
            {
                return dal.TraPhong(maPhieu, maPhong) ? "SUCCESS" : "Trả phòng thất bại.";
            }
            catch (SqlException ex)
            {
                return ex.Number == 51130
                    ? "Phiếu đăng ký không còn ở trạng thái đang ở."
                    : "Không thể trả phòng. Vui lòng tải lại danh sách.";
            }
            catch
            {
                return "Không thể trả phòng. Vui lòng thử lại.";
            }
        }

        public string ChuyenPhong(int maPhieu, string maPhongCu, string maPhongMoi)
        {
            if (string.IsNullOrWhiteSpace(maPhongMoi)) return "Vui lòng chọn phòng mới!";
            if (maPhongCu == maPhongMoi) return "Phòng mới phải khác phòng hiện tại!";
            try
            {
                return dal.ChuyenPhong(maPhieu, maPhongCu, maPhongMoi) ? "SUCCESS" : "Chuyển phòng thất bại!";
            }
            catch (SqlException ex)
            {
                return ex.Number switch
                {
                    51120 => "Phiếu đăng ký không còn ở trạng thái đang ở trong phòng hiện tại.",
                    51121 => "Phòng mới không tồn tại hoặc không phù hợp với giới tính sinh viên.",
                    51122 => "Phòng mới đã đầy.",
                    51123 => "Phòng mới phải khác phòng hiện tại!",
                    51124 => "Không tìm thấy phòng hiện tại.",
                    _ => "Không thể chuyển phòng. Vui lòng tải lại danh sách."
                };
            }
            catch
            {
                return "Không thể chuyển phòng. Vui lòng thử lại.";
            }
        }

        private static string GetDangKyError(SqlException ex) => ex.Number switch
        {
            51110 => "Không tìm thấy sinh viên.",
            51111 or 2601 or 2627 => "Sinh viên này đang có phiếu đăng ký còn hiệu lực.",
            51112 => "Phòng không tồn tại hoặc không phù hợp với giới tính sinh viên.",
            51113 => "Phòng đã đầy.",
            _ => "Không thể hoàn tất đăng ký. Vui lòng tải lại danh sách."
        };
    }
}