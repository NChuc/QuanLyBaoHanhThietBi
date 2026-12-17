using Model;

namespace BLL.Interfaces
{
    public interface IKhoLinhKienBusiness
    {
        List<LinhKienModel> LayTatCaLinhKien();
        List<GiaoDichKhoModel> LayTatCaGiaoDich();
        List<LinhKienModel> CanhBaoTonToiThieu();
        List<KeHoachNhapBoSungModel> LapKeHoachNhapBoSung();

        List<DeXuatLinhKienModel> LayTatCaDeXuat();
        List<DeXuatLinhKienModel> LayDeXuatTheoMaPhieu(int maPhieu);
        int TaoDeXuatLinhKien(DeXuatLinhKienModel dx);
        bool DuyetDeXuat(int maDeXuat, string kyHieuThuKho);
        bool TuChoiDeXuat(int maDeXuat, string kyHieuThuKho);

        int ThemLinhKien(LinhKienModel lk);
        bool CapNhatLinhKien(LinhKienModel lk);
        bool XoaLinhKien(int maLinhKien);

        bool NhapKho(GiaoDichKhoModel gd);
        bool XuatKhoSuaChua(GiaoDichKhoModel gd);
        bool HoanTraKhiHuy(GiaoDichKhoModel gd);
    }
}