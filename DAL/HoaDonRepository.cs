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
    public class HoaDonRepository : IHoaDonRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public HoaDonRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public List<HoaDonBaoHanhModel> LayTatCaHoaDon()
        {
            string sql = "SELECT * FROM HoaDonBaoHanh ORDER BY MaHoaDon DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<HoaDonBaoHanhModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách hóa đơn: " + ex.Message);
                return new List<HoaDonBaoHanhModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<HoaDonBaoHanhModel>();
            }
        }

        public HoaDonBaoHanhModel? TimHoaDonTheoId(int maHoaDon)
        {
            string sql = "SELECT * FROM HoaDonBaoHanh WHERE MaHoaDon = @MaHoaDon";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<HoaDonBaoHanhModel>(sql, new { MaHoaDon = maHoaDon });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm hóa đơn: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public List<ChiTietHoaDonModel> LayChiTietTheoMaHoaDon(int maHoaDon)
        {
            string sql = "SELECT * FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon ORDER BY MaChiTiet ASC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<ChiTietHoaDonModel>(sql, new { MaHoaDon = maHoaDon }).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy chi tiết hóa đơn: " + ex.Message);
                return new List<ChiTietHoaDonModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<ChiTietHoaDonModel>();
            }
        }

        public int TaoHoaDon(HoaDonBaoHanhModel hd, List<ChiTietHoaDonModel> chiTiet)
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
                            string sqlHoaDon = @"
                                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaHoaDon), 0) + 1 FROM HoaDonBaoHanh);
                                INSERT INTO HoaDonBaoHanh
                                    (MaHoaDon, KyHieuHoaDon, KyHieuPhieu, SoSerial, TenKhachHang, SoDienThoaiKhach,
                                     DuocMienPhiBaoHanh, TienLinhKien, TienCongSuaChua, TienGiamTru, ThanhTien,
                                     HinhThucThanhToan, TrangThaiHoaDon, GhiChu, KyHieuNhanVienLap, NgayLapHoaDon)
                                VALUES
                                    (@NewId, @KyHieuHoaDon, @KyHieuPhieu, @SoSerial, @TenKhachHang, @SoDienThoaiKhach,
                                     @DuocMienPhiBaoHanh, @TienLinhKien, @TienCongSuaChua, @TienGiamTru, @ThanhTien,
                                     @HinhThucThanhToan, @TrangThaiHoaDon, @GhiChu, @KyHieuNhanVienLap, GETDATE());
                                SELECT @NewId;";

                            int maHoaDonMoi = conn.ExecuteScalar<int>(sqlHoaDon, hd, tran);

                            if (chiTiet != null && chiTiet.Count > 0)
                            {
                                string sqlMaxCT = "SELECT ISNULL(MAX(MaChiTiet), 0) FROM ChiTietHoaDon";
                                int nextMaCT = conn.ExecuteScalar<int>(sqlMaxCT, null, tran) + 1;

                                string sqlCT = @"
                                    INSERT INTO ChiTietHoaDon
                                        (MaChiTiet, MaHoaDon, TenHangMuc, SoLuong, DonGia, TongTien)
                                    VALUES
                                        (@MaChiTiet, @MaHoaDon, @TenHangMuc, @SoLuong, @DonGia, @TongTien);";

                                foreach (ChiTietHoaDonModel item in chiTiet)
                                {
                                    item.MaChiTiet = nextMaCT;
                                    item.MaHoaDon = maHoaDonMoi;
                                    conn.Execute(sqlCT, item, tran);
                                    nextMaCT++;
                                }
                            }

                            tran.Commit();
                            return maHoaDonMoi;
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
                throw new Exception("Lỗi hệ thống khi tạo hóa đơn: " + ex.Message);
            }
        }

        public bool CapNhatGhiChuVaGiamTru(int maHoaDon, decimal tienGiamTru, decimal thanhTienMoi, string? ghiChu)
        {
            string sql = @"
                UPDATE HoaDonBaoHanh
                SET TienGiamTru = @TienGiamTru,
                    ThanhTien = @ThanhTienMoi,
                    GhiChu = @GhiChu
                WHERE MaHoaDon = @MaHoaDon";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new
                    {
                        MaHoaDon = maHoaDon,
                        TienGiamTru = tienGiamTru,
                        ThanhTienMoi = thanhTienMoi,
                        GhiChu = ghiChu
                    }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật hóa đơn: " + ex.Message);
            }
        }

        public bool CapNhatTrangThaiThanhToan(int maHoaDon, string trangThaiMoi, string? hinhThucThanhToan)
        {
            string sql = @"
                UPDATE HoaDonBaoHanh
                SET TrangThaiHoaDon = @TrangThaiMoi,
                    HinhThucThanhToan = @HinhThucThanhToan
                WHERE MaHoaDon = @MaHoaDon";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new
                    {
                        MaHoaDon = maHoaDon,
                        TrangThaiMoi = trangThaiMoi,
                        HinhThucThanhToan = hinhThucThanhToan
                    }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật trạng thái thanh toán: " + ex.Message);
            }
        }

        public bool XoaHoaDon(int maHoaDon)
        {
            string sql = "DELETE FROM HoaDonBaoHanh WHERE MaHoaDon = @MaHoaDon";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaHoaDon = maHoaDon }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xóa hóa đơn: " + ex.Message);
            }
        }

        private string XuLyLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Ký hiệu hóa đơn đã tồn tại trên hệ thống.";
            }
            else if (ex.Number == 547)
            {
                return "Dữ liệu hóa đơn hoặc chi tiết vi phạm ràng buộc khóa ngoại / CHECK.";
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