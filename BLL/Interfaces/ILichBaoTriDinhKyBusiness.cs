using System.Collections.Generic;
using Model;

namespace BLL.Interfaces
{
    public interface ILichBaoTriDinhKyBusiness
    {
        List<LichBaoTriDinhKyModel> LayTatCa();
        List<LichBaoTriDinhKyModel> LayTheoMaThietBi(int maThietBi);
        LichBaoTriDinhKyModel? TimTheoId(int maLichPM);
        int ThemLich(LichBaoTriDinhKyModel lich);
        bool CapNhatLich(LichBaoTriDinhKyModel lich);
        bool HoanThanhKyBaoTri(int maLichPM);
        int CapNhatTrangThaiQuaHan();
        bool XoaLich(int maLichPM);
        string SinhPhieuTuLichPM(int maLichPM, string? kyHieuNhanVienTiepNhan);
    }
}