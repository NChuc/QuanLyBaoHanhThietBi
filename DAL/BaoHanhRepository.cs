using DAL.Helper.Interfaces;
using DAL.Interfaces;
using Dapper;
using Model;

namespace DAL
{
    public class BaoHanhRepository : IBaoHanhRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public BaoHanhRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Lấy danh sách chính sách bảo hành
        public List<ChinhSachBaoHanhModel> LayTatCaChinhSach()
        {
            string sql = "SELECT * FROM ChinhSachBaoHanh";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<ChinhSachBaoHanhModel>(sql).ToList();
        }

        // Tìm 1 chính sách theo mã
        public ChinhSachBaoHanhModel? LayChinhSachTheoId(int maChinhSach)
        {
            string sql = "SELECT * FROM ChinhSachBaoHanh WHERE MaChinhSach = @MaChinhSach";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<ChinhSachBaoHanhModel>(sql, new { MaChinhSach = maChinhSach });
        }

        // Lấy tất cả thiết bị
        public List<ThietBiBaoHanhModel> LayTatCaThietBi()
        {
            string sql = "SELECT * FROM ThietBiBaoHanh ORDER BY MaThietBi DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<ThietBiBaoHanhModel>(sql).ToList();
        }

        // Tìm thiết bị theo số Serial
        public ThietBiBaoHanhModel? TimThietBiTheoSerial(string soSerial)
        {
            string sql = "SELECT * FROM ThietBiBaoHanh WHERE SoSerial = @SoSerial";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<ThietBiBaoHanhModel>(sql, new { SoSerial = soSerial });
        }

        // Tìm thiết bị theo mã
        public ThietBiBaoHanhModel? TimThietBiTheoId(int maThietBi)
        {
            string sql = "SELECT * FROM ThietBiBaoHanh WHERE MaThietBi = @MaThietBi";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<ThietBiBaoHanhModel>(sql, new { MaThietBi = maThietBi });
        }

        // Lấy lịch sử sửa chữa của 1 thiết bị
        public List<LichSuBaoHanhModel> LayLichSuTheoMaThietBi(int maThietBi)
        {
            string sql = "SELECT * FROM LichSuBaoHanh WHERE MaThietBi = @MaThietBi ORDER BY NgaySuaChua DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<LichSuBaoHanhModel>(sql, new { MaThietBi = maThietBi }).ToList();
        }

        // Thêm thiết bị mới (tự tăng MaThietBi)
        public int ThemThietBi(ThietBiBaoHanhModel tb)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaThietBi), 0) + 1 FROM ThietBiBaoHanh);
                INSERT INTO ThietBiBaoHanh
                    (MaThietBi, SoSerial, TenModel, TenKhachHang, SoDienThoaiKhach,
                     MaChinhSach, NgayMua, NgayHetHanBaoHanh, TrangThaiBaoHanh, LyDoDungBaoHanh)
                VALUES
                    (@NewId, @SoSerial, @TenModel, @TenKhachHang, @SoDienThoaiKhach,
                     @MaChinhSach, @NgayMua, @NgayHetHanBaoHanh, @TrangThaiBaoHanh, @LyDoDungBaoHanh);
                SELECT @NewId;";

            using var conn = _dbFactory.CreateConnection();
            return conn.ExecuteScalar<int>(sql, tb);
        }

        // Cập nhật ngày hết hạn mới và mở lại trạng thái CON_BAO_HANH
        public bool GiaHan(int maThietBi, DateTime ngayHetHanMoi)
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET NgayHetHanBaoHanh = @NgayHetHanMoi,
                    TrangThaiBaoHanh = 'CON_BAO_HANH',
                    LyDoDungBaoHanh = NULL
                WHERE MaThietBi = @MaThietBi";

            using var conn = _dbFactory.CreateConnection();
            int soDong = conn.Execute(sql, new { MaThietBi = maThietBi, NgayHetHanMoi = ngayHetHanMoi });
            return soDong > 0;
        }

        // Dừng bảo hành thủ công
        public bool DungThuCong(int maThietBi, string lyDo)
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET TrangThaiBaoHanh = 'DUNG_BAO_HANH',
                    LyDoDungBaoHanh = @LyDo
                WHERE MaThietBi = @MaThietBi";

            using var conn = _dbFactory.CreateConnection();
            int soDong = conn.Execute(sql, new { MaThietBi = maThietBi, LyDo = lyDo });
            return soDong > 0;
        }

        // Tự động chuyển các máy quá hạn sang HET_HAN
        public int TuDongDungQuaHan()
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET TrangThaiBaoHanh = 'HET_HAN',
                    LyDoDungBaoHanh = N'Quá hạn bảo hành'
                WHERE TrangThaiBaoHanh = 'CON_BAO_HANH'
                  AND NgayHetHanBaoHanh < CAST(GETDATE() AS DATE)";

            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql); // Trả về số lượng máy vừa bị dừng tự động
        }
    }
}