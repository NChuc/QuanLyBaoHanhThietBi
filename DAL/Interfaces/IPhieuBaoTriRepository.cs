using System.Collections.Generic;
using Model;

namespace DAL.Interfaces
{
    public interface IPhieuBaoTriRepository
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