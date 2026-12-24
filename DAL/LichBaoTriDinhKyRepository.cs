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
    public class LichBaoTriDinhKyRepository : ILichBaoTriDinhKyRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public LichBaoTriDinhKyRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public List<LichBaoTriDinhKyModel> LayTatCa()
        {
            string sql = "SELECT * FROM LichBaoTriDinhKy ORDER BY NgayBaoTriTiepTheo ASC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<LichBaoTriDinhKyModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách lịch bảo trì: " + ex.Message);
                return new List<LichBaoTriDinhKyModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<LichBaoTriDinhKyModel>();
            }
        }

        public List<LichBaoTriDinhKyModel> LayTheoMaThietBi(int maThietBi)
        {
            string sql = "SELECT * FROM LichBaoTriDinhKy WHERE MaThietBi = @MaThietBi ORDER BY NgayBaoTriTiepTheo ASC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<LichBaoTriDinhKyModel>(sql, new { MaThietBi = maThietBi }).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy lịch theo thiết bị: " + ex.Message);
                return new List<LichBaoTriDinhKyModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<LichBaoTriDinhKyModel>();
            }
        }

        public LichBaoTriDinhKyModel? TimTheoId(int maLichPM)
        {
            string sql = "SELECT * FROM LichBaoTriDinhKy WHERE MaLichPM = @MaLichPM";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<LichBaoTriDinhKyModel>(sql, new { MaLichPM = maLichPM });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm lịch bảo trì: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public int ThemLich(LichBaoTriDinhKyModel lich)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaLichPM), 0) + 1 FROM LichBaoTriDinhKy);
                INSERT INTO LichBaoTriDinhKy
                    (MaLichPM, MaThietBi, ChuKyThang, NgayBaoTriGanNhat, NgayBaoTriTiepTheo,
                     NoiDungChecklist, KyHieuKyThuatVien, TrangThaiLich)
                VALUES
                    (@NewId, @MaThietBi, @ChuKyThang, @NgayBaoTriGanNhat, @NgayBaoTriTiepTheo,
                     @NoiDungChecklist, @KyHieuKyThuatVien, @TrangThaiLich);
                SELECT @NewId;";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, lich);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi thêm lịch bảo trì: " + ex.Message);
            }
        }

        public bool CapNhatLich(LichBaoTriDinhKyModel lich)
        {
            string sql = @"
                UPDATE LichBaoTriDinhKy
                SET MaThietBi = @MaThietBi,
                    ChuKyThang = @ChuKyThang,
                    NgayBaoTriGanNhat = @NgayBaoTriGanNhat,
                    NgayBaoTriTiepTheo = @NgayBaoTriTiepTheo,
                    NoiDungChecklist = @NoiDungChecklist,
                    KyHieuKyThuatVien = @KyHieuKyThuatVien,
                    TrangThaiLich = @TrangThaiLich
                WHERE MaLichPM = @MaLichPM";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, lich) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật lịch bảo trì: " + ex.Message);
            }
        }

        public bool HoanThanhKyBaoTri(int maLichPM, DateTime ngayHoanThanh, DateTime ngayTiepTheo)
        {
            string sql = @"
                UPDATE LichBaoTriDinhKy
                SET NgayBaoTriGanNhat = @NgayHoanThanh,
                    NgayBaoTriTiepTheo = @NgayTiepTheo,
                    TrangThaiLich = 'CHO_THUC_HIEN'
                WHERE MaLichPM = @MaLichPM";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new
                    {
                        MaLichPM = maLichPM,
                        NgayHoanThanh = ngayHoanThanh,
                        NgayTiepTheo = ngayTiepTheo
                    }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi hoàn thành kỳ bảo trì: " + ex.Message);
            }
        }

        public int CapNhatTrangThaiQuaHan()
        {
            string sql = @"
                UPDATE LichBaoTriDinhKy
                SET TrangThaiLich = 'QUA_HAN'
                WHERE TrangThaiLich = 'CHO_THUC_HIEN'
                  AND NgayBaoTriTiepTheo < CAST(GETDATE() AS DATE)";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi cập nhật lịch quá hạn: " + ex.Message);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return 0;
            }
        }

        public bool XoaLich(int maLichPM)
        {
            string sql = "DELETE FROM LichBaoTriDinhKy WHERE MaLichPM = @MaLichPM";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaLichPM = maLichPM }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xóa lịch bảo trì: " + ex.Message);
            }
        }

        private string XuLyLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Dữ liệu lịch bảo trì bị trùng khóa.";
            }
            else if (ex.Number == 547)
            {
                return "Mã thiết bị không tồn tại, chu kỳ tháng <= 0 hoặc trạng thái lịch không hợp lệ.";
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