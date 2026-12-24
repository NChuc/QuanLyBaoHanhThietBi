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
    public class NhanSuRepository : INhanSuRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public NhanSuRepository(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public List<VaiTroModel> LayTatCaVaiTro()
        {
            string sql = "SELECT * FROM VaiTro ORDER BY MaVaiTro";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<VaiTroModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy vai trò: " + ex.Message);
                return new List<VaiTroModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<VaiTroModel>();
            }
        }

        public List<NhanVienModel> LayTatCaNhanVien()
        {
            string sql = "SELECT * FROM NhanVien ORDER BY MaNhanVien DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<NhanVienModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách nhân viên: " + ex.Message);
                return new List<NhanVienModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<NhanVienModel>();
            }
        }

        public NhanVienModel? TimNhanVienTheoId(int maNhanVien)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<NhanVienModel>(sql, new { MaNhanVien = maNhanVien });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm nhân viên theo ID: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public NhanVienModel? TimNhanVienTheoKyHieuHoacEmail(string kyHieu, string? email)
        {
            string sql = @"
                SELECT TOP 1 * FROM NhanVien
                WHERE KyHieuNhanVien = @KyHieu
                   OR (Email IS NOT NULL AND Email = @Email)";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<NhanVienModel>(sql, new { KyHieu = kyHieu, Email = email });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm nhân viên: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public int ThemNhanVien(NhanVienModel nv)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaNhanVien), 0) + 1 FROM NhanVien);
                INSERT INTO NhanVien
                    (MaNhanVien, KyHieuNhanVien, HoTen, SoDienThoai, Email, BoPhan, TrangThaiLamViec)
                VALUES
                    (@NewId, @KyHieuNhanVien, @HoTen, @SoDienThoai, @Email, @BoPhan, @TrangThaiLamViec);
                SELECT @NewId;";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, nv);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi thêm nhân viên: " + ex.Message);
            }
        }

        public bool CapNhatNhanVien(NhanVienModel nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET KyHieuNhanVien = @KyHieuNhanVien,
                    HoTen = @HoTen,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    BoPhan = @BoPhan,
                    TrangThaiLamViec = @TrangThaiLamViec
                WHERE MaNhanVien = @MaNhanVien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, nv) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi cập nhật nhân viên: " + ex.Message);
            }
        }

        public bool XoaNhanVien(int maNhanVien)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaNhanVien = maNhanVien }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xóa nhân viên: " + ex.Message);
            }
        }

        public List<TaiKhoanModel> LayTatCaTaiKhoan()
        {
            string sql = @"
                SELECT tk.MaTaiKhoan, tk.MaNhanVien, tk.TenDangNhap, tk.MaVaiTro, tk.BiKhoa,
                       nv.KyHieuNhanVien, nv.HoTen,
                       vt.KyHieuVaiTro, vt.TenVaiTro
                FROM TaiKhoan tk
                INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                INNER JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                ORDER BY tk.MaTaiKhoan DESC";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Query<TaiKhoanModel>(sql).ToList();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi lấy danh sách tài khoản: " + ex.Message);
                return new List<TaiKhoanModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return new List<TaiKhoanModel>();
            }
        }

        public TaiKhoanModel? TimTaiKhoanTheoTenDangNhap(string tenDangNhap)
        {
            string sql = @"
                SELECT tk.MaTaiKhoan, tk.MaNhanVien, tk.TenDangNhap, tk.MatKhauMaHoa, tk.MaVaiTro, tk.BiKhoa,
                       nv.KyHieuNhanVien, nv.HoTen,
                       vt.KyHieuVaiTro, vt.TenVaiTro
                FROM TaiKhoan tk
                INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                INNER JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                WHERE tk.TenDangNhap = @TenDangNhap";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<TaiKhoanModel>(sql, new { TenDangNhap = tenDangNhap });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm tài khoản: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public TaiKhoanModel? TimTaiKhoanTheoMaNhanVien(int maNhanVien)
        {
            string sql = "SELECT * FROM TaiKhoan WHERE MaNhanVien = @MaNhanVien";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.QueryFirstOrDefault<TaiKhoanModel>(sql, new { MaNhanVien = maNhanVien });
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi tìm tài khoản theo nhân viên: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi hệ thống: " + ex.Message);
                return null;
            }
        }

        public int ThemTaiKhoan(TaiKhoanModel tk)
        {
            string sql = @"
                DECLARE @NewId INT = (SELECT ISNULL(MAX(MaTaiKhoan), 0) + 1 FROM TaiKhoan);
                INSERT INTO TaiKhoan
                    (MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauMaHoa, MaVaiTro, BiKhoa)
                VALUES
                    (@NewId, @MaNhanVien, @TenDangNhap, @MatKhauMaHoa, @MaVaiTro, @BiKhoa);
                SELECT @NewId;";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.ExecuteScalar<int>(sql, tk);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi thêm tài khoản: " + ex.Message);
            }
        }

        public bool PhanQuyen(int maTaiKhoan, int maVaiTro, bool biKhoa)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET MaVaiTro = @MaVaiTro,
                    BiKhoa = @BiKhoa
                WHERE MaTaiKhoan = @MaTaiKhoan";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaTaiKhoan = maTaiKhoan, MaVaiTro = maVaiTro, BiKhoa = biKhoa }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi phân quyền: " + ex.Message);
            }
        }

        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            string sql = "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
            try
            {
                using (IDbConnection conn = _dbFactory.CreateConnection())
                {
                    return conn.Execute(sql, new { MaTaiKhoan = maTaiKhoan }) > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception(XuLyLoiSql(ex));
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi hệ thống khi xóa tài khoản: " + ex.Message);
            }
        }

        private string XuLyLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Dữ liệu bị trùng (ký hiệu nhân viên hoặc tên đăng nhập đã tồn tại).";
            }
            else if (ex.Number == 547)
            {
                return "Dữ liệu đang được tham chiếu hoặc vi phạm ràng buộc khóa ngoại / CHECK.";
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