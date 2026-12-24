using System.Collections.Generic;
using Model;

namespace BLL.Interfaces
{
    public interface IPhieuBaoTriBusiness
    {
        List<PhieuBaoTriModel> LayTatCa();
        PhieuBaoTriModel? TimTheoId(int maPhieu);
        List<NhatKyTrangThaiPhieuModel> LayNhatKyTheoPhieu(int maPhieu);
        string ThemPhieu(PhieuBaoTriModel p);
        string CapNhatTrangThai(CapNhatTrangThaiModel req);
        string PhanCongKyThuatVien(PhanCongKyThuatModel req);
        string CapNhatChanDoan(ChanDoanLoiModel req);
        string HoanTatKyThuat(HoanTatKyThuatModel req);
        string NghiemThuVaBanGiao(BanGiaoPhieuModel req);
    }
}