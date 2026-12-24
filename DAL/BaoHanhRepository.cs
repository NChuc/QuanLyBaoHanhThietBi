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
    public class BaoHanhRepository : IBaoHanhRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public BaoHanhRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public List<ChinhSachBaoHanhModel> LayTatCaChinhSach()
        {
            string sql = "SELECT * FROM ChinhSachBaoHanh";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<ChinhSachBaoHanhModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy chính sách bảo hành: " + ex.Message);
                return new List<ChinhSachBaoHanhModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<ChinhSachBaoHanhModel>();
            }
        }

        public ChinhSachBaoHanhModel? LayChinhSachTheoId(int maChinhSach)
        {
            string sql = "SELECT * FROM ChinhSachBaoHanh WHERE MaChinhSach = @MaChinhSach";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<ChinhSachBaoHanhModel>(sql, new { MaChinhSach = maChinhSach });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm chính sách: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public List<ThietBiBaoHanhModel> LayTatCaThietBi()
        {
            string sql = "SELECT * FROM ThietBiBaoHanh ORDER BY MaThietBi DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<ThietBiBaoHanhModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách thiết bị: " + ex.Message);
                return new List<ThietBiBaoHanhModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<ThietBiBaoHanhModel>();
            }
        }

        public ThietBiBaoHanhModel? TimThietBiTheoSerial(string soSerial)
        {
            string sql = "SELECT * FROM ThietBiBaoHanh WHERE SoSerial = @SoSerial";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<ThietBiBaoHanhModel>(sql, new { SoSerial = soSerial });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm thiết bị theo Serial: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public ThietBiBaoHanhModel? TimThietBiTheoId(int maThietBi)
        {
            string sql = "SELECT * FROM ThietBiBaoHanh WHERE MaThietBi = @MaThietBi";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<ThietBiBaoHanhModel>(sql, new { MaThietBi = maThietBi });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm thiết bị theo ID: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public List<LichSuBaoHanhModel> LayLichSuTheoMaThietBi(int maThietBi)
        {
            string sql = "SELECT * FROM LichSuBaoHanh WHERE MaThietBi = @MaThietBi ORDER BY NgaySuaChua DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<LichSuBaoHanhModel>(sql, new { MaThietBi = maThietBi }).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy lịch sử bảo hành: " + ex.Message);
                return new List<LichSuBaoHanhModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<LichSuBaoHanhModel>();
            }
        }

        public int ThemThietBi(ThietBiBaoHanhModel tb)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaThietBi), 0) + 1 FROM ThietBiBaoHanh);
                INSERT INTO ThietBiBaoHanh
                    (MaThietBi, SoSerial, TenModel, ViTri, TenKhachHang, SoDienThoaiKhach,
                     MaChinhSach, NgayMua, NgayHetHanBaoHanh, TrangThaiBaoHanh, LyDoDungBaoHanh)
                VALUES
                    (@NewId, @SoSerial, @TenModel, @ViTri, @TenKhachHang, @SoDienThoaiKhach,
                     @MaChinhSach, @NgayMua, @NgayHetHanBaoHanh, @TrangThaiBaoHanh, @LyDoDungBaoHanh);
                SELECT @NewId;";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, tb);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi thêm thiết bị: " + ex.Message);
            }
        }

        public bool GiaHan(int maThietBi, DateTime ngayHetHanMoi)
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET NgayHetHanBaoHanh = @NgayHetHanMoi,
                    TrangThaiBaoHanh = 'CON_BAO_HANH',
                    LyDoDungBaoHanh = NULL
                WHERE MaThietBi = @MaThietBi";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    int soDong = conn.Execute(sql, new { MaThietBi = maThietBi, NgayHetHanMoi = ngayHetHanMoi });
                    return soDong > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi gia hạn bảo hành: " + ex.Message);
            }
        }

        public bool DungThuCong(int maThietBi, string lyDo)
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET TrangThaiBaoHanh = 'DUNG_BAO_HANH',
                    LyDoDungBaoHanh = @LyDo
                WHERE MaThietBi = @MaThietBi";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    int soDong = conn.Execute(sql, new { MaThietBi = maThietBi, LyDo = lyDo });
                    return soDong > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi dừng bảo hành: " + ex.Message);
            }
        }

        public int TuDongDungQuaHan()
        {
            string sql = @"
                UPDATE ThietBiBaoHanh
                SET TrangThaiBaoHanh = 'HET_HAN',
                    LyDoDungBaoHanh = N'Quá hạn bảo hành'
                WHERE TrangThaiBaoHanh = 'CON_BAO_HANH'
                  AND NgayHetHanBaoHanh < CAST(GETDATE() AS DATE)";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tự động dừng quá hạn: " + ex.Message);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return 0;
            }
        }

        private string XuLyLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Số serial thiết bị đã tồn tại trên hệ thống.";
            }
            else if (ex.Number == 547)
            {
                return "Mã chính sách bảo hành không tồn tại hoặc trạng thái không hợp lệ.";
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