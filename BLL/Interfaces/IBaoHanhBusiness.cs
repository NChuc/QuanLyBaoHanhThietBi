using Model;

namespace BLL.Interfaces
{
    public interface IBaoHanhBusiness
    {
        List<ChinhSachBaoHanhModel> LayTatCaChinhSach();
        List<ThietBiBaoHanhModel> LayTatCaThietBi();
        ThietBiBaoHanhModel? TimThietBiTheoSerial(string soSerial);
        List<LichSuBaoHanhModel> LayLichSuTheoMaThietBi(int maThietBi);
        int KichHoatBaoHanh(ThietBiBaoHanhModel tb);
        bool GiaHanBaoHanh(int maThietBi, int soThangThem);
        bool DungBaoHanhThuCong(int maThietBi, string lyDo);
        int TuDongDungQuaHan();
    }
}