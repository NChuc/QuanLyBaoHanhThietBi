using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DAL.Helper.Interfaces;
using DAL.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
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

        public List<LinhKienModel> LayTatCaLinhKien()
        {
            string sql = "SELECT * FROM LinhKien ORDER BY MaLinhKien DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<LinhKienModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách linh kiện: " + ex.Message);
                return new List<LinhKienModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<LinhKienModel>();
            }
        }

        public LinhKienModel? TimLinhKienTheoId(int maLinhKien)
        {
            string sql = "SELECT * FROM LinhKien WHERE MaLinhKien = @MaLinhKien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<LinhKienModel>(sql, new { MaLinhKien = maLinhKien });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm linh kiện theo ID: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public List<LinhKienModel> LayDanhSachSapHetHang()
        {
            string sql = "SELECT * FROM LinhKien WHERE SoLuongTon <= TonToiThieu ORDER BY SoLuongTon ASC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<LinhKienModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy linh kiện sắp hết hàng: " + ex.Message);
                return new List<LinhKienModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<LinhKienModel>();
            }
        }

        public List<GiaoDichKhoModel> LayTatCaGiaoDich()
        {
            string sql = "SELECT * FROM GiaoDichKho ORDER BY MaGiaoDich DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<GiaoDichKhoModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy giao dịch kho: " + ex.Message);
                return new List<GiaoDichKhoModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<GiaoDichKhoModel>();
            }
        }

        public LinhKienModel? TimLinhKienTheoKyHieu(string kyHieuLinhKien)
        {
            string sql = "SELECT * FROM LinhKien WHERE KyHieuLinhKien = @KyHieuLinhKien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<LinhKienModel>(sql, new { KyHieuLinhKien = kyHieuLinhKien });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm linh kiện theo ký hiệu: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public List<DeXuatLinhKienModel> LayTatCaDeXuat()
        {
            string sql = "SELECT * FROM DeXuatLinhKien ORDER BY MaDeXuat DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<DeXuatLinhKienModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách đề xuất: " + ex.Message);
                return new List<DeXuatLinhKienModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<DeXuatLinhKienModel>();
            }
        }

        public List<DeXuatLinhKienModel> LayDeXuatTheoMaPhieu(int maPhieu)
        {
            string sql = "SELECT * FROM DeXuatLinhKien WHERE MaPhieu = @MaPhieu ORDER BY MaDeXuat DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<DeXuatLinhKienModel>(sql, new { MaPhieu = maPhieu }).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy đề xuất theo phiếu: " + ex.Message);
                return new List<DeXuatLinhKienModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<DeXuatLinhKienModel>();
            }
        }

        public DeXuatLinhKienModel? TimDeXuatTheoId(int maDeXuat)
        {
            string sql = "SELECT * FROM DeXuatLinhKien WHERE MaDeXuat = @MaDeXuat";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<DeXuatLinhKienModel>(sql, new { MaDeXuat = maDeXuat });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm đề xuất theo ID: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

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
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, dx);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi tạo đề xuất linh kiện: " + ex.Message);
            }
        }

        public bool CapNhatTrangThaiDeXuat(int maDeXuat, string trangThaiMoi, string kyHieuThuKho)
        {
            string sql = @"
                UPDATE DeXuatLinhKien
                SET TrangThaiDeXuat = @TrangThaiMoi,
                    KyHieuThuKho = @KyHieuThuKho
                WHERE MaDeXuat = @MaDeXuat";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new
                    {
                        MaDeXuat = maDeXuat,
                        TrangThaiMoi = trangThaiMoi,
                        KyHieuThuKho = kyHieuThuKho
                    }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật đề xuất: " + ex.Message);
            }
        }

        public int ThemLinhKien(LinhKienModel lk)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaLinhKien), 0) + 1 FROM LinhKien);
                INSERT INTO LinhKien
                    (MaLinhKien, KyHieuLinhKien, TenLinhKien, DonViTinh, GiaNhap, GiaBan, SoLuongTon, TonToiThieu)
                VALUES
                    (@NewId, @KyHieuLinhKien, @TenLinhKien, @DonViTinh, @GiaNhap, @GiaBan, @SoLuongTon, @TonToiThieu);
                SELECT @NewId;";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, lk);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi thêm linh kiện: " + ex.Message);
            }
        }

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
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, lk) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật linh kiện: " + ex.Message);
            }
        }

        public bool XoaLinhKien(int maLinhKien)
        {
            string sql = "DELETE FROM LinhKien WHERE MaLinhKien = @MaLinhKien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaLinhKien = maLinhKien }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xóa linh kiện: " + ex.Message);
            }
        }

        public bool NhapKho(GiaoDichKhoModel gd)
        {
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    conn.Open();
                    using (IDbTransaction tran = conn.BeginTransaction())
                    {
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
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi nhập kho: " + ex.Message);
            }
        }

        public bool XuatKhoSuaChua(GiaoDichKhoModel gd)
        {
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    conn.Open();
                    using (IDbTransaction tran = conn.BeginTransaction())
                    {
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
                                return false;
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
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xuất kho: " + ex.Message);
            }
        }

        public bool HoanTraKhiHuy(GiaoDichKhoModel gd)
        {
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    conn.Open();
                    using (IDbTransaction tran = conn.BeginTransaction())
                    {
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
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi hoàn trả kho: " + ex.Message);
            }
        }

        public bool DuyetDeXuatVaXuatKho(int maDeXuat, int maLinhKien, int soLuong, string kyHieuThuKho)
        {
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    conn.Open();
                    using (IDbTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sqlTruKho = @"
                                UPDATE LinhKien
                                SET SoLuongTon = SoLuongTon - @SoLuong
                                WHERE MaLinhKien = @MaLinhKien
                                  AND SoLuongTon >= @SoLuong";

                            int dongKho = conn.Execute(sqlTruKho, new
                            {
                                MaLinhKien = maLinhKien,
                                SoLuong = soLuong
                            }, tran);

                            if (dongKho == 0)
                            {
                                tran.Rollback();
                                return false;
                            }

                            string sqlGiaoDich = @"
                                DECLARE @NewGD INT = (SELECT ISNULL(MAX(MaGiaoDich), 0) + 1 FROM GiaoDichKho);
                                INSERT INTO GiaoDichKho
                                    (MaGiaoDich, MaLinhKien, LoaiGiaoDich, SoLuong, MaChungTuThamChieu, KyHieuThuKho)
                                VALUES
                                    (@NewGD, @MaLinhKien, 'XUAT_SUA_CHUA', @SoLuong, @MaChungTu, @KyHieuThuKho);";

                            conn.Execute(sqlGiaoDich, new
                            {
                                MaLinhKien = maLinhKien,
                                SoLuong = soLuong,
                                MaChungTu = "DX-" + maDeXuat,
                                KyHieuThuKho = kyHieuThuKho
                            }, tran);

                            string sqlCapNhatDX = @"
                                UPDATE DeXuatLinhKien
                                SET TrangThaiDeXuat = 'DA_XUAT_KHO',
                                    KyHieuThuKho = @KyHieuThuKho
                                WHERE MaDeXuat = @MaDeXuat
                                  AND TrangThaiDeXuat = 'CHO_DUYET'";

                            int dongDX = conn.Execute(sqlCapNhatDX, new
                            {
                                MaDeXuat = maDeXuat,
                                KyHieuThuKho = kyHieuThuKho
                            }, tran);

                            if (dongDX == 0)
                            {
                                tran.Rollback();
                                return false;
                            }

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
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi duyệt đề xuất: " + ex.Message);
            }
        }
        private string XuLyLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Ký hiệu linh kiện đã tồn tại trên hệ thống.";
            }
            else if (ex.Number == 547)
            {
                return "Dữ liệu vi phạm ràng buộc khóa ngoại hoặc CHECK trạng thái.";
            }
            else if (ex.Number == 515)
            {
                return "Vui lòng nhập đầy đủ các trường bắt buộc.";
            }
            else
            {
                return "Lỗi SQL (Mã " + ex.Number + "): " + ex.Message;
            }
        }
    }
}