using System.Collections.Generic;
using Model;

namespace DAL.Interfaces
{
    public interface IBaoCaoRepository
    {
        BaoCaoTongQuanModel LayBaoCaoTongQuan();
        List<ThongKeNhomLoiModel> LayThongKeNhomLoi();
        List<BaoCaoThietBiModel> LayBaoCaoDowntimeVaChiPhiTheoThietBi();
        ChiSoMTBFMTTRModel LayChiSoMTBFVaMTTR(int soNgay);
    }
}