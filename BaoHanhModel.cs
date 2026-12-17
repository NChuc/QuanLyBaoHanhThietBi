namespace Model
{
    public class ChinhSachBaoHanhModel
    {
        public int MaChinhSach { get; set; }
        public string KyHieuChinhSach { get; set; } = "";
        public string TenChinhSach { get; set; } = "";
        public int ThoiHanThang { get; set; }
    }

    public class ThietBiBaoHanhModel
    {
        public int MaThietBi { get; set; }
        public string SoSerial { get; set; } = "";
        public string TenModel { get; set; } = "";
        public string TenKhachHang { get; set; } = "";
        public string SoDienThoaiKhach { get; set; } = "";
        public int MaChinhSach { get; set; }
        public DateTime NgayMua { get; set; }
        public DateTime NgayHetHanBaoHanh { get; set; }
        public string TrangThaiBaoHanh { get; set; } = "CON_BAO_HANH";
        public string? LyDoDungBaoHanh { get; set; }
    }

    public class LichSuBaoHanhModel
    {
        public int MaLichSu { get; set; }
        public int MaThietBi { get; set; }
        public string KyHieuPhieu { get; set; } = "";
        public DateTime NgaySuaChua { get; set; }
        public string TomTatLoi { get; set; } = "";
        public bool DuocMienPhiBaoHanh { get; set; }
    }
}