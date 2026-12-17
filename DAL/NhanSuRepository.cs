using DAL.Helper.Interfaces;
using DAL.Interfaces;
using Dapper;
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

        // ================= 1. VAI TRÒ =================
        public List<VaiTroModel> LayTatCaVaiTro()
        {
            string sql = "SELECT * FROM VaiTro ORDER BY MaVaiTro";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<VaiTroModel>(sql).ToList();
        }

        // ================= 2. NHÂN VIÊN =================
        public List<NhanVienModel> LayTatCaNhanVien()
        {
            string sql = "SELECT * FROM NhanVien ORDER BY MaNhanVien DESC";
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<NhanVienModel>(sql).ToList();
        }

        public NhanVienModel? TimNhanVienTheoId(int maNhanVien)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<NhanVienModel>(sql, new { MaNhanVien = maNhanVien });
        }

        public NhanVienModel? TimNhanVienTheoKyHieuHoacEmail(string kyHieu, string? email)
        {
            string sql = @"
                SELECT TOP 1 * FROM NhanVien
                WHERE KyHieuNhanVien = @KyHieu
                   OR (Email IS NOT NULL AND Email = @Email)";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<NhanVienModel>(sql, new { KyHieu = kyHieu, Email = email });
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
            using var conn = _dbFactory.CreateConnection();
            return conn.ExecuteScalar<int>(sql, nv);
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
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, nv) > 0;
        }

        public bool XoaNhanVien(int maNhanVien)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, new { MaNhanVien = maNhanVien }) > 0;
        }

        // ================= 3. TÀI KHOẢN & PHÂN QUYỀN =================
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
            using var conn = _dbFactory.CreateConnection();
            return conn.Query<TaiKhoanModel>(sql).ToList();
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
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<TaiKhoanModel>(sql, new { TenDangNhap = tenDangNhap });
        }

        public TaiKhoanModel? TimTaiKhoanTheoMaNhanVien(int maNhanVien)
        {
            string sql = "SELECT * FROM TaiKhoan WHERE MaNhanVien = @MaNhanVien";
            using var conn = _dbFactory.CreateConnection();
            return conn.QueryFirstOrDefault<TaiKhoanModel>(sql, new { MaNhanVien = maNhanVien });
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
            using var conn = _dbFactory.CreateConnection();
            return conn.ExecuteScalar<int>(sql, tk);
        }

        public bool PhanQuyen(int maTaiKhoan, int maVaiTro, bool biKhoa)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET MaVaiTro = @MaVaiTro,
                    BiKhoa = @BiKhoa
                WHERE MaTaiKhoan = @MaTaiKhoan";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, new { MaTaiKhoan = maTaiKhoan, MaVaiTro = maVaiTro, BiKhoa = biKhoa }) > 0;
        }

        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            string sql = "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
            using var conn = _dbFactory.CreateConnection();
            return conn.Execute(sql, new { MaTaiKhoan = maTaiKhoan }) > 0;
        }
    }
}