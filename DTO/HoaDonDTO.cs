namespace DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public string MaPhong { get; set; } = string.Empty;
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int DienCu { get; set; }
        public int DienMoi { get; set; }
        public int NuocCu { get; set; }
        public int NuocMoi { get; set; }
        public decimal TienPhong { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }
}