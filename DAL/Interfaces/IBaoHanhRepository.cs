using Model;

namespace DAL.Interfaces
{
    public interface IBaoHanhRepository
    {
        List<ChinhSachBaoHanhModel> LayTatCaChinhSach();
        ChinhSachBaoHanhModel? LayChinhSachTheoId(int maChinhSach);

        List<ThietBiBaoHanhModel> LayTatCaThietBi();
        ThietBiBaoHanhModel? TimThietBiTheoSerial(string soSerial);
        ThietBiBaoHanhModel? TimThietBiTheoId(int maThietBi);
        List<LichSuBaoHanhModel> LayLichSuTheoMaThietBi(int maThietBi);

        int ThemThietBi(ThietBiBaoHanhModel tb);
        bool GiaHan(int maThietBi, DateTime ngayHetHanMoi);
        bool DungThuCong(int maThietBi, string lyDo);
        int TuDongDungQuaHan();
    }
}