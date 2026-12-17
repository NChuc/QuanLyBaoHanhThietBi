namespace Model
{
    public class NhanVienModel
    {
        public int MaNhanVien { get; set; }
        public string KyHieuNhanVien { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? BoPhan { get; set; }
        public string TrangThaiLamViec { get; set; } = "DANG_LAM_VIEC";
    }
}