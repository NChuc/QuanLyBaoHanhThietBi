using Model;

namespace DAL.Interfaces
{
    public interface IKhoLinhKienRepository
    {
        List<LinhKienModel> LayTatCaLinhKien();
        LinhKienModel? TimLinhKienTheoId(int maLinhKien);
        List<LinhKienModel> LayDanhSachSapHetHang();
        List<GiaoDichKhoModel> LayTatCaGiaoDich();

        // Đề xuất linh kiện khi sửa chữa
        List<DeXuatLinhKienModel> LayTatCaDeXuat();
        List<DeXuatLinhKienModel> LayDeXuatTheoMaPhieu(int maPhieu);
        DeXuatLinhKienModel? TimDeXuatTheoId(int maDeXuat);

        int TaoDeXuatLinhKien(DeXuatLinhKienModel dx);
        bool CapNhatTrangThaiDeXuat(int maDeXuat, string trangThaiMoi, string kyHieuThuKho);
        LinhKienModel? TimLinhKienTheoKyHieu(string kyHieuLinhKien);

        int ThemLinhKien(LinhKienModel lk);
        bool CapNhatLinhKien(LinhKienModel lk);
        bool XoaLinhKien(int maLinhKien);

        // Các thao tác có Transaction để tự động cộng/trừ tồn kho an toàn
        bool NhapKho(GiaoDichKhoModel gd);
        bool XuatKhoSuaChua(GiaoDichKhoModel gd);
        bool HoanTraKhiHuy(GiaoDichKhoModel gd);
        bool DuyetDeXuatVaXuatKho(int maDeXuat, int maLinhKien, int soLuong, string kyHieuThuKho);
    }
}