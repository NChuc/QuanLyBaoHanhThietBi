namespace Model
{
    public class TaiKhoanModel
    {
        public int MaTaiKhoan { get; set; }
        public int MaNhanVien { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauMaHoa { get; set; } = string.Empty;
        public int MaVaiTro { get; set; }
        public bool BiKhoa { get; set; } = false;

        // Thuộc tính mở rộng (join)
        public string? KyHieuNhanVien { get; set; }
        public string? HoTen { get; set; }
        public string? KyHieuVaiTro { get; set; }
        public string? TenVaiTro { get; set; }
    }

    public class DangNhapModel
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }
}