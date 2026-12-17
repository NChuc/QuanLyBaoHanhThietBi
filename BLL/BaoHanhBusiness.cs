using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL
{
    public class BaoHanhBusiness : IBaoHanhBusiness
    {
        private readonly IBaoHanhRepository _repo;

        public BaoHanhBusiness(IBaoHanhRepository repo)
        {
            _repo = repo;
        }

        public List<ChinhSachBaoHanhModel> LayTatCaChinhSach()
        {
            return _repo.LayTatCaChinhSach();
        }

        public List<ThietBiBaoHanhModel> LayTatCaThietBi()
        {
            // Tự động quét máy quá hạn trước khi xem danh sách
            _repo.TuDongDungQuaHan();
            return _repo.LayTatCaThietBi();
        }

        public ThietBiBaoHanhModel? TimThietBiTheoSerial(string soSerial)
        {
            _repo.TuDongDungQuaHan();
            return _repo.TimThietBiTheoSerial(soSerial);
        }

        public List<LichSuBaoHanhModel> LayLichSuTheoMaThietBi(int maThietBi)
        {
            return _repo.LayLichSuTheoMaThietBi(maThietBi);
        }

        // Kích hoạt bảo hành: tự tính ngày hết hạn = NgayMua + số tháng của chính sách
        public int KichHoatBaoHanh(ThietBiBaoHanhModel tb)
        {
            var cs = _repo.LayChinhSachTheoId(tb.MaChinhSach);
            if (cs == null)
            {
                throw new Exception("Mã chính sách bảo hành không tồn tại.");
            }

            tb.NgayHetHanBaoHanh = tb.NgayMua.AddMonths(cs.ThoiHanThang);

            if (tb.NgayHetHanBaoHanh.Date < DateTime.Today)
            {
                tb.TrangThaiBaoHanh = "HET_HAN";
                tb.LyDoDungBaoHanh = "Quá hạn bảo hành";
            }
            else
            {
                tb.TrangThaiBaoHanh = "CON_BAO_HANH";
                tb.LyDoDungBaoHanh = null;
            }

            return _repo.ThemThietBi(tb);
        }

        // Gia hạn bảo hành: cộng thêm số tháng
        public bool GiaHanBaoHanh(int maThietBi, int soThangThem)
        {
            if (soThangThem <= 0)
            {
                throw new Exception("Số tháng gia hạn phải lớn hơn 0.");
            }

            var tb = _repo.TimThietBiTheoId(maThietBi);
            if (tb == null)
            {
                return false;
            }

            DateTime ngayHetHanMoi;
            if (tb.NgayHetHanBaoHanh.Date < DateTime.Today)
            {
                // Nếu đã hết hạn thì tính từ hôm nay
                ngayHetHanMoi = DateTime.Today.AddMonths(soThangThem);
            }
            else
            {
                // Nếu còn hạn thì cộng nối tiếp từ ngày hết hạn cũ
                ngayHetHanMoi = tb.NgayHetHanBaoHanh.AddMonths(soThangThem);
            }

            return _repo.GiaHan(maThietBi, ngayHetHanMoi);
        }

        // Dừng thủ công
        public bool DungBaoHanhThuCong(int maThietBi, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                throw new Exception("Bạn chưa nhập lý do dừng bảo hành.");
            }

            return _repo.DungThuCong(maThietBi, lyDo);
        }

        // Dừng tự động khi quá hạn
        public int TuDongDungQuaHan()
        {
            return _repo.TuDongDungQuaHan();
        }
    }
}