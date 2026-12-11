using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class SinhVienBUS
    {
        private SinhVienDAL dal = new SinhVienDAL();

        public DataTable GetAllSinhVien() => dal.GetAllSinhVien();

        public DataTable SearchSinhVien(string kw) => dal.SearchSinhVien(kw);

        public string AddSinhVien(SinhVienDTO sv)
        {
            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen))
                return "Mã sinh viên và Họ tên không được để trống!";

            try
            {
                sv.MaSV = sv.MaSV.Trim();
                if (dal.ExistsSinhVien(sv.MaSV))
                    return "Mã sinh viên đã tồn tại.";
                return dal.InsertSinhVien(sv) ? "SUCCESS" : "Thêm sinh viên thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public string UpdateSinhVien(SinhVienDTO sv)
        {
            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen))
                return "Vui lòng chọn sinh viên cần sửa!";

            return dal.UpdateSinhVien(sv) ? "SUCCESS" : "Cập nhật sinh viên thất bại!";
        }

        public string DeleteSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                return "Vui lòng chọn sinh viên cần xóa!";

            try
            {
                return dal.DeleteSinhVien(maSV) ? "SUCCESS" : "Xóa thất bại!";
            }
            catch
            {
                return "Không thể xóa sinh viên này do đang có lịch sử đăng ký ở KTX!";
            }
        }
    }
}