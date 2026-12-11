using System;

namespace DTO
{
    public class SinhVienDTO
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public string Lop { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
    }
}