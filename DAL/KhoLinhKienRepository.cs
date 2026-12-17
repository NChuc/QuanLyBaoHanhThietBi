using DAL.Helper.Interfaces;
using DAL.Interfaces;
using Dapper;
using Model;

namespace DAL
{
    public class KhoLinhKienRepository : IKhoLinhKienRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public KhoLinhKienRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Lấy danh sách tất cả linh kiện
        public List<LinhKienModel> LayTatCaLinhKien()
        {
            string sql = "SELECT * FROM LinhKien ORDER BY MaLinhKien DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<LinhKienModel>(sql).ToList();
        }

        // Tìm 1 linh kiện theo mã
        public LinhKienModel? TimLinhKienTheoId(int maLinhKien)
        {
            string sql = "SELECT * FROM LinhKien WHERE MaLinhKien = @MaLinhKien";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<LinhKienModel>(sql, new { MaLinhKien = maLinhKien });
        }

        // Lấy danh sách linh kiện có tồn kho <= định mức tối thiểu (cảnh báo)
        public List<LinhKienModel> LayDanhSachSapHetHang()
        {
            string sql = "SELECT * FROM LinhKien WHERE SoLuongTon <= TonToiThieu ORDER BY SoLuongTon ASC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<LinhKienModel>(sql).ToList();
        }

        // Lấy lịch sử giao dịch kho
        public List<GiaoDichKhoModel> LayTatCaGiaoDich()
        {
            string sql = "SELECT * FROM GiaoDichKho ORDER BY MaGiaoDich DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<GiaoDichKhoModel>(sql).ToList();
        }

        // Tìm linh kiện theo ký hiệu (để tự lấy TenLinhKien và DonGia khi tạo đề xuất)
        public LinhKienModel? TimLinhKienTheoKyHieu(string kyHieuLinhKien)
        {
            string sql = "SELECT * FROM LinhKien WHERE KyHieuLinhKien = @KyHieuLinhKien";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<LinhKienModel>(sql, new { KyHieuLinhKien = kyHieuLinhKien });
        }

        // Lấy tất cả phiếu đề xuất linh kiện
        public List<DeXuatLinhKienModel> LayTatCaDeXuat()
        {
            string sql = "SELECT * FROM DeXuatLinhKien ORDER BY MaDeXuat DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<DeXuatLinhKienModel>(sql).ToList();
        }

        // Lấy đề xuất linh kiện theo mã phiếu bảo trì
        public List<DeXuatLinhKienModel> LayDeXuatTheoMaPhieu(int maPhieu)
        {
            string sql = "SELECT * FROM DeXuatLinhKien WHERE MaPhieu = @MaPhieu ORDER BY MaDeXuat DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<DeXuatLinhKienModel>(sql, new { MaPhieu = maPhieu }).ToList();
        }

        // Tìm 1 đề xuất theo mã
        public DeXuatLinhKienModel? TimDeXuatTheoId(int maDeXuat)
        {
            string sql = "SELECT * FROM DeXuatLinhKien WHERE MaDeXuat = @MaDeXuat";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<DeXuatLinhKienModel>(sql, new { MaDeXuat = maDeXuat });
        }

        // Tạo phiếu đề xuất linh kiện mới
        public int TaoDeXuatLinhKien(DeXuatLinhKienModel dx)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaDeXuat), 0) + 1 FROM DeXuatLinhKien);
                INSERT INTO DeXuatLinhKien
                    (MaDeXuat, MaPhieu, KyHieuLinhKien, TenLinhKien, SoLuong, DonGia,
                     TrangThaiDeXuat, KyHieuKyThuatVien, KyHieuThuKho)
                VALUES
                    (@NewId, @MaPhieu, @KyHieuLinhKien, @TenLinhKien, @SoLuong, @DonGia,
                     @TrangThaiDeXuat, @KyHieuKyThuatVien, @KyHieuThuKho);
                SELECT @NewId;";
            using var conn = _dbFactory.CreateConnection();
            return conn.ExecuteScalar<int>(sql, dx);
        }

        // Cập nhật trạng thái phiếu đề xuất (DA_DUYET / TU_CHOI)
        public bool CapNhatTrangThaiDeXuat(int maDeXuat, string trangThaiMoi, string kyHieuThuKho)
        {
            string sql = @"
                UPDATE DeXuatLinhKien
                SET TrangThaiDeXuat = @TrangThaiMoi,
                    KyHieuThuKho = @KyHieuThuKho
                WHERE MaDeXuat = @MaDeXuat";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, new
            {
                MaDeXuat = maDeXuat,
                TrangThaiMoi = trangThaiMoi,
                KyHieuThuKho = kyHieuThuKho
            }) > 0;
        }


        // Thêm linh kiện mới
        public int ThemLinhKien(LinhKienModel lk)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaLinhKien), 0) + 1 FROM LinhKien);
                INSERT INTO LinhKien
                    (MaLinhKien, KyHieuLinhKien, TenLinhKien, DonViTinh, GiaNhap, GiaBan, SoLuongTon, TonToiThieu)
                VALUES
                    (@NewId, @KyHieuLinhKien, @TenLinhKien, @DonViTinh, @GiaNhap, @GiaBan, @SoLuongTon, @TonToiThieu);
                SELECT @NewId;";
            using var conn = _dbFactory.CreateConnection();
            return conn.ExecuteScalar<int>(sql, lk);
        }

        // Sửa thông tin linh kiện
        public bool CapNhatLinhKien(LinhKienModel lk)
        {
            string sql = @"
                UPDATE LinhKien
                SET KyHieuLinhKien = @KyHieuLinhKien,
                    TenLinhKien = @TenLinhKien,
                    DonViTinh = @DonViTinh,
                    GiaNhap = @GiaNhap,
                    GiaBan = @GiaBan,
                    TonToiThieu = @TonToiThieu
                WHERE MaLinhKien = @MaLinhKien";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, lk) > 0;
        }

        // Xóa linh kiện
        public bool XoaLinhKien(int maLinhKien)
        {
            string sql = "DELETE FROM LinhKien WHERE MaLinhKien = @MaLinhKien";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, new { MaLinhKien = maLinhKien }) > 0;
        }

        // NHẬP KHO BỔ SUNG: tự động cộng SoLuongTon + ghi GiaoDichKho
        public bool NhapKho(GiaoDichKhoModel gd)
        {
            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                string sqlUpdate = @"
                    UPDATE LinhKien
                    SET SoLuongTon = SoLuongTon + @SoLuong
                    WHERE MaLinhKien = @MaLinhKien";

                int soDong = conn.Execute(sqlUpdate, gd, tran);
                if (soDong == 0)
                {
                    tran.Rollback();
                    return false;
                }

                string sqlInsert = @"
                    DECLARE @NewGD INT = (SELECT ISNULL(MAX(MaGiaoDich), 0) + 1 FROM GiaoDichKho);
                    INSERT INTO GiaoDichKho
                        (MaGiaoDich, MaLinhKien, LoaiGiaoDich, SoLuong, MaChungTuThamChieu, KyHieuThuKho)
                    VALUES
                        (@NewGD, @MaLinhKien, 'NHAP_KHO', @SoLuong, @MaChungTuThamChieu, @KyHieuThuKho);";

                conn.Execute(sqlInsert, gd, tran);
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // XUẤT KHO SỬA CHỮA: tự động trừ SoLuongTon (chỉ trừ nếu đủ hàng) + ghi GiaoDichKho
        public bool XuatKhoSuaChua(GiaoDichKhoModel gd)
        {
            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                string sqlUpdate = @"
                    UPDATE LinhKien
                    SET SoLuongTon = SoLuongTon - @SoLuong
                    WHERE MaLinhKien = @MaLinhKien
                      AND SoLuongTon >= @SoLuong";

                int soDong = conn.Execute(sqlUpdate, gd, tran);
                if (soDong == 0)
                {
                    tran.Rollback();
                    return false; // Không đủ tồn kho hoặc không tìm thấy linh kiện
                }

                string sqlInsert = @"
                    DECLARE @NewGD INT = (SELECT ISNULL(MAX(MaGiaoDich), 0) + 1 FROM GiaoDichKho);
                    INSERT INTO GiaoDichKho
                        (MaGiaoDich, MaLinhKien, LoaiGiaoDich, SoLuong, MaChungTuThamChieu, KyHieuThuKho)
                    VALUES
                        (@NewGD, @MaLinhKien, 'XUAT_SUA_CHUA', @SoLuong, @MaChungTuThamChieu, @KyHieuThuKho);";

                conn.Execute(sqlInsert, gd, tran);
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // HOÀN TRẢ KHO KHI HỦY: tự động cộng lại SoLuongTon + ghi GiaoDichKho
        public bool HoanTraKhiHuy(GiaoDichKhoModel gd)
        {
            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                string sqlUpdate = @"
                    UPDATE LinhKien
                    SET SoLuongTon = SoLuongTon + @SoLuong
                    WHERE MaLinhKien = @MaLinhKien";

                int soDong = conn.Execute(sqlUpdate, gd, tran);
                if (soDong == 0)
                {
                    tran.Rollback();
                    return false;
                }

                string sqlInsert = @"
                    DECLARE @NewGD INT = (SELECT ISNULL(MAX(MaGiaoDich), 0) + 1 FROM GiaoDichKho);
                    INSERT INTO GiaoDichKho
                        (MaGiaoDich, MaLinhKien, LoaiGiaoDich, SoLuong, MaChungTuThamChieu, KyHieuThuKho)
                    VALUES
                        (@NewGD, @MaLinhKien, 'HOAN_TRA_KHO', @SoLuong, @MaChungTuThamChieu, @KyHieuThuKho);";

                conn.Execute(sqlInsert, gd, tran);
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}