using System;
using System.Collections.Generic;
using Model;

namespace DAL.Interfaces
{
    public interface ILichBaoTriDinhKyRepository
    {
        List<LichBaoTriDinhKyModel> LayTatCa();
        List<LichBaoTriDinhKyModel> LayTheoMaThietBi(int maThietBi);
        LichBaoTriDinhKyModel? TimTheoId(int maLichPM);
        int ThemLich(LichBaoTriDinhKyModel lich);
        bool CapNhatLich(LichBaoTriDinhKyModel lich);
        bool HoanThanhKyBaoTri(int maLichPM, DateTime ngayHoanThanh, DateTime ngayTiepTheo);
        int CapNhatTrangThaiQuaHan();
        bool XoaLich(int maLichPM);
    }
}