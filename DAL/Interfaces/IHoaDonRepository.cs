using System.Collections.Generic;
using Model;

namespace DAL.Interfaces
{
    public interface IHoaDonRepository
    {
        List<HoaDonBaoHanhModel> LayTatCaHoaDon();
        HoaDonBaoHanhModel? TimHoaDonTheoId(int maHoaDon);
        List<ChiTietHoaDonModel> LayChiTietTheoMaHoaDon(int maHoaDon);
        int TaoHoaDon(HoaDonBaoHanhModel hd, List<ChiTietHoaDonModel> chiTiet);
        bool CapNhatGhiChuVaGiamTru(int maHoaDon, decimal tienGiamTru, decimal thanhTienMoi, string? ghiChu);
        bool CapNhatTrangThaiThanhToan(int maHoaDon, string trangThaiMoi, string? hinhThucThanhToan);
        bool XoaHoaDon(int maHoaDon);
    }
}