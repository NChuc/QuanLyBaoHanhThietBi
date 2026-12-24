using System.Collections.Generic;
using Model;

namespace BLL.Interfaces
{
    public interface IBaoCaoBusiness
    {
        BaoCaoTongQuanModel LayBaoCaoTongQuan();
        List<ThongKeNhomLoiModel> LayThongKeNhomLoi();
        List<BaoCaoThietBiModel> LayBaoCaoDowntimeVaChiPhiTheoThietBi();
        ChiSoMTBFMTTRModel LayChiSoMTBFVaMTTR(int soNgay);
    }
}