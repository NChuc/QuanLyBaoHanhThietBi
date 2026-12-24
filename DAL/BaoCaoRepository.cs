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
    public class BaoCaoRepository : IBaoCaoRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public BaoCaoRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public BaoCaoTongQuanModel LayBaoCaoTongQuan()
        {
            BaoCaoTongQuanModel kq = new BaoCaoTongQuanModel();
            string sqlPhieu = @"
                SELECT
                    COUNT(*) AS TongSoPhieu,
                    SUM(CASE WHEN DuocBaoHanh = 1 THEN 1 ELSE 0 END) AS SoPhieuMienPhi,
                    SUM(CASE WHEN DuocBaoHanh = 0 THEN 1 ELSE 0 END) AS SoPhieuTinhPhi,
                    ISNULL(SUM(ThoiGianDungMayGio), 0) AS TongDowntimeGio
                FROM PhieuBaoTri
                WHERE TrangThaiPhieu <> 'HUY'";

            string sqlHoaDon = @"
                SELECT
                    COUNT(*) AS TongSoHoaDonDaThanhToan,
                    ISNULL(SUM(ThanhTien), 0) AS TongDoanhThu
                FROM HoaDonBaoHanh
                WHERE TrangThaiHoaDon = 'DA_THANH_TOAN'";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    BaoCaoTongQuanModel? p = conn.QueryFirstOrDefault<BaoCaoTongQuanModel>(sqlPhieu);
                    if (p != null)
                    {
                        kq.TongSoPhieu = p.TongSoPhieu;
                        kq.SoPhieuMienPhi = p.SoPhieuMienPhi;
                        kq.SoPhieuTinhPhi = p.SoPhieuTinhPhi;
                        kq.TongDowntimeGio = p.TongDowntimeGio;
                    }

                    BaoCaoTongQuanModel? hd = conn.QueryFirstOrDefault<BaoCaoTongQuanModel>(sqlHoaDon);
                    if (hd != null)
                    {
                        kq.TongSoHoaDonDaThanhToan = hd.TongSoHoaDonDaThanhToan;
                        kq.TongDoanhThu = hd.TongDoanhThu;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy báo cáo tổng quan: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
            }

            return kq;
        }

        public List<ThongKeNhomLoiModel> LayThongKeNhomLoi()
        {
            string sql = @"
                SELECT
                    ISNULL(NULLIF(LTRIM(RTRIM(NhomLoi)), ''), N'Chưa phân loại') AS NhomLoi,
                    COUNT(*) AS SoLuong
                FROM PhieuBaoTri
                WHERE TrangThaiPhieu <> 'HUY'
                GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(NhomLoi)), ''), N'Chưa phân loại')
                ORDER BY SoLuong DESC";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<ThongKeNhomLoiModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi thống kê nhóm lỗi: " + ex.Message);
                return new List<ThongKeNhomLoiModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<ThongKeNhomLoiModel>();
            }
        }

        public List<BaoCaoThietBiModel> LayBaoCaoDowntimeVaChiPhiTheoThietBi()
        {
            string sql = @"
                SELECT
                    p.SoSerial,
                    ISNULL(tb.TenModel, N'Không rõ model') AS TenModel,
                    COUNT(p.MaPhieu) AS SoLanSuCo,
                    ISNULL(SUM(p.ThoiGianDungMayGio), 0) AS TongDowntimeGio,
                    ISNULL(SUM(p.TongChiPhi), 0) AS TongChiPhi
                FROM PhieuBaoTri p
                LEFT JOIN ThietBiBaoHanh tb ON p.SoSerial = tb.SoSerial
                WHERE p.TrangThaiPhieu <> 'HUY'
                GROUP BY p.SoSerial, tb.TenModel
                ORDER BY TongChiPhi DESC, TongDowntimeGio DESC";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<BaoCaoThietBiModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy báo cáo downtime và chi phí: " + ex.Message);
                return new List<BaoCaoThietBiModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<BaoCaoThietBiModel>();
            }
        }

        public ChiSoMTBFMTTRModel LayChiSoMTBFVaMTTR(int soNgay)
        {
            ChiSoMTBFMTTRModel kq = new ChiSoMTBFMTTRModel();
            kq.SoNgayPhanTich = soNgay;

            string sqlThietBi = "SELECT COUNT(*) FROM ThietBiBaoHanh";
            string sqlSuCo = @"
                SELECT
                    COUNT(*) AS TongSoLanHongCM,
                    ISNULL(SUM(ThoiGianDungMayGio), 0) AS TongDowntimeGio
                FROM PhieuBaoTri
                WHERE LoaiPhieu = 'CM'
                  AND TrangThaiPhieu <> 'HUY'
                  AND NgayTiepNhan >= DATEADD(DAY, -@SoNgay, GETDATE())";

            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    kq.SoLuongThietBi = conn.ExecuteScalar<int>(sqlThietBi);
                    ChiSoMTBFMTTRModel? sc = conn.QueryFirstOrDefault<ChiSoMTBFMTTRModel>(sqlSuCo, new { SoNgay = soNgay });
                    if (sc != null)
                    {
                        kq.TongSoLanHongCM = sc.TongSoLanHongCM;
                        kq.TongDowntimeGio = sc.TongDowntimeGio;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tính chỉ số MTBF/MTTR: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
            }

            return kq;
        }
    }
}