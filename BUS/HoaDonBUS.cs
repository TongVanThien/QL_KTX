using System.Data;
using DAL;
using DTO;
using Microsoft.Data.SqlClient;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();
        private const decimal GIA_DIEN = 3500;
        private const decimal GIA_NUOC = 15000;

        public DataTable GetAllHoaDon() => dal.GetAllHoaDon();
        public DataTable GetThongKeTongQuan() => dal.GetThongKeTongQuan();

        public string TaoHoaDon(HoaDonDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaPhong)) return "Vui lòng chọn phòng!";
            if (hd.Thang < 1 || hd.Thang > 12 || hd.Nam < 2000 || hd.Nam > 9999) return "Tháng hoặc năm không hợp lệ.";
            if (hd.DienCu < 0 || hd.NuocCu < 0) return "Chỉ số cũ không được âm.";
            if (hd.DienMoi < hd.DienCu) return "Chỉ số điện mới không được nhỏ hơn điện cũ!";
            if (hd.NuocMoi < hd.NuocCu) return "Chỉ số nước mới không được nhỏ hơn nước cũ!";
            if (hd.TienPhong < 0) return "Tiền phòng không được âm.";

            decimal tienDien = (hd.DienMoi - hd.DienCu) * GIA_DIEN;
            decimal tienNuoc = (hd.NuocMoi - hd.NuocCu) * GIA_NUOC;
            hd.TongTien = hd.TienPhong + tienDien + tienNuoc;

            try
            {
                if (dal.ExistsHoaDonForPeriod(hd.MaPhong, hd.Thang, hd.Nam))
                    return "Phòng này đã có hóa đơn trong tháng/năm đã chọn.";
                return dal.InsertHoaDon(hd) ? "SUCCESS" : "Lập hóa đơn thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 51105 || ex.Number == 2601 || ex.Number == 2627)
            {
                return "Phòng này đã có hóa đơn trong tháng/năm đã chọn.";
            }
            catch
            {
                return "Không thể lập hóa đơn. Vui lòng kiểm tra dữ liệu và thử lại.";
            }
        }

        public bool ThanhToan(int maHD) => dal.ThanhToanHoaDon(maHD);
    }
}