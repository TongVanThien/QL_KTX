using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class PhongBUS
    {
        private PhongDAL dal = new PhongDAL();

        public DataTable GetAllPhong() => dal.GetAllPhong();

        public DataTable SearchPhong(string kw) => dal.SearchPhong(kw);

        public string AddPhong(PhongDTO phong)
        {
            if (string.IsNullOrWhiteSpace(phong.MaPhong) || string.IsNullOrWhiteSpace(phong.TenPhong))
                return "Mã phòng và Tên phòng không được để trống!";
            if (phong.SucChua <= 0 || phong.GiaPhong <= 0)
                return "Sức chứa và Giá phòng phải lớn hơn 0!";

            try
            {
                phong.MaPhong = phong.MaPhong.Trim();
                if (dal.ExistsPhong(phong.MaPhong))
                    return "Mã phòng này đã tồn tại.";
                return dal.InsertPhong(phong) ? "SUCCESS" : "Thêm phòng thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        public string UpdatePhong(PhongDTO phong)
        {
            if (string.IsNullOrWhiteSpace(phong.MaPhong))
                return "Vui lòng chọn phòng cần sửa!";

            return dal.UpdatePhong(phong) ? "SUCCESS" : "Cập nhật phòng thất bại!";
        }

        public string DeletePhong(string maPhong)
        {
            if (string.IsNullOrWhiteSpace(maPhong))
                return "Vui lòng chọn phòng cần xóa!";

            try
            {
                return dal.DeletePhong(maPhong) ? "SUCCESS" : "Xóa thất bại!";
            }
            catch
            {
                return "Không thể xóa phòng này do đang có sinh viên đăng ký ở!";
            }
        }
    }
}