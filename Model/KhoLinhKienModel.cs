namespace Model
{
    public class LinhKienModel
    {
        public int MaLinhKien { get; set; }
        public string KyHieuLinhKien { get; set; } = "";
        public string TenLinhKien { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int TonToiThieu { get; set; }
    }

    public class GiaoDichKhoModel
    {
        public int MaGiaoDich { get; set; }
        public int MaLinhKien { get; set; }
        public string LoaiGiaoDich { get; set; } = ""; // NHAP_KHO | XUAT_SUA_CHUA | HOAN_TRA_KHO
        public int SoLuong { get; set; }
        public string MaChungTuThamChieu { get; set; } = "";
        public string KyHieuThuKho { get; set; } = "";
        public DateTime NgayGiaoDich { get; set; }
    }

    // Lớp dùng để trả về cảnh báo tồn kho tối thiểu và đề xuất nhập bổ sung
    public class KeHoachNhapBoSungModel
    {
        public int MaLinhKien { get; set; }
        public string KyHieuLinhKien { get; set; } = "";
        public string TenLinhKien { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public int SoLuongTon { get; set; }
        public int TonToiThieu { get; set; }
        public int SoLuongCanNhap { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal DuKienChiPhi { get; set; }
    }

    public class DeXuatLinhKienModel
    {
        public int MaDeXuat { get; set; }
        public int MaPhieu { get; set; }
        public string KyHieuLinhKien { get; set; } = "";
        public string TenLinhKien { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string TrangThaiDeXuat { get; set; } = "CHO_DUYET"; // CHO_DUYET | DA_XUAT_KHO | TU_CHOI
        public string KyHieuKyThuatVien { get; set; } = "";
        public string? KyHieuThuKho { get; set; }
    }
}