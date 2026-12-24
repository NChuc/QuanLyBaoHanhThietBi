using System.Collections.Generic;
using Model;

namespace BLL.Interfaces
{
    public interface IHoaDonBusiness
    {
        List<HoaDonBaoHanhModel> LayTatCaHoaDon();
        HoaDonBaoHanhModel? TimHoaDonTheoId(int maHoaDon);
        List<ChiTietHoaDonModel> LayChiTietTheoMaHoaDon(int maHoaDon);
        int TaoHoaDon(HoaDonBaoHanhModel hd, List<ChiTietHoaDonModel> chiTiet);
        bool CapNhatGhiChuVaGiamTru(int maHoaDon, decimal tienGiamTru, string? ghiChu);
        bool ThanhToanHoaDon(int maHoaDon, string hinhThucThanhToan);
        bool HuyHoaDon(int maHoaDon);
        bool XoaHoaDon(int maHoaDon);
    }
}