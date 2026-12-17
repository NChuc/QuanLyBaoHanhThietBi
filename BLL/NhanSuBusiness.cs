using BLL.Interfaces;
using DAL.Interfaces;
using Model;
using System.Security.Cryptography;
using System.Text;

namespace BLL
{
    public class NhanSuBusiness : INhanSuBusiness
    {
        private readonly INhanSuRepository _repo;

        public NhanSuBusiness(INhanSuRepository repo)
        {
            _repo = repo;
        }

        // Hàm mã hóa mật khẩu SHA256
        private string MaHoaMatKhau(string matKhau)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
            return Convert.ToHexString(bytes).ToLower();
        }

        public List<VaiTroModel> LayTatCaVaiTro()
        {
            return _repo.LayTatCaVaiTro();
        }

        public List<NhanVienModel> LayTatCaNhanVien()
        {
            return _repo.LayTatCaNhanVien();
        }

        public NhanVienModel? TimNhanVienTheoId(int maNhanVien)
        {
            return _repo.TimNhanVienTheoId(maNhanVien);
        }

        public NhanVienModel? TimNhanVienTheoKyHieuHoacEmail(string kyHieu, string? email)
        {
            return _repo.TimNhanVienTheoKyHieuHoacEmail(kyHieu, email);
        }

        public int ThemNhanVien(NhanVienModel nv)
        {
            return _repo.ThemNhanVien(nv);
        }

        public bool CapNhatNhanVien(NhanVienModel nv)
        {
            return _repo.CapNhatNhanVien(nv);
        }

        public bool XoaNhanVien(int maNhanVien)
        {
            return _repo.XoaNhanVien(maNhanVien);
        }

        public List<TaiKhoanModel> LayTatCaTaiKhoan()
        {
            return _repo.LayTatCaTaiKhoan();
        }

        public TaiKhoanModel? TimTaiKhoanTheoTenDangNhap(string tenDangNhap)
        {
            return _repo.TimTaiKhoanTheoTenDangNhap(tenDangNhap);
        }

        public TaiKhoanModel? TimTaiKhoanTheoMaNhanVien(int maNhanVien)
        {
            return _repo.TimTaiKhoanTheoMaNhanVien(maNhanVien);
        }

        public TaiKhoanModel? DangNhap(string tenDangNhap, string matKhau)
        {
            var tk = _repo.TimTaiKhoanTheoTenDangNhap(tenDangNhap);
            if (tk == null || tk.BiKhoa)
            {
                return null;
            }

            string matKhauDaMaHoa = MaHoaMatKhau(matKhau);
            if (tk.MatKhauMaHoa != matKhauDaMaHoa && tk.MatKhauMaHoa != matKhau)
            {
                return null;
            }

            tk.MatKhauMaHoa = ""; // Không trả mật khẩu về cho client
            return tk;
        }

        public int TaoTaiKhoan(TaiKhoanModel tk)
        {
            tk.MatKhauMaHoa = MaHoaMatKhau(tk.MatKhauMaHoa);
            return _repo.ThemTaiKhoan(tk);
        }

        public bool PhanQuyen(int maTaiKhoan, int maVaiTro, bool biKhoa)
        {
            return _repo.PhanQuyen(maTaiKhoan, maVaiTro, biKhoa);
        }

        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            return _repo.XoaTaiKhoan(maTaiKhoan);
        }
    }
}