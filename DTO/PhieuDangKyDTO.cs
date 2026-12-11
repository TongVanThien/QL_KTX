using System;

namespace DTO
{
    public class PhieuDangKyDTO
    {
        public int MaPhieu { get; set; }
        public string MaSV { get; set; } = string.Empty;
        public string MaPhong { get; set; } = string.Empty;
        public DateTime NgayDangKy { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }
}