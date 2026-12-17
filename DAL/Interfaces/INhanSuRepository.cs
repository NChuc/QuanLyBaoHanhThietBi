using Model;

namespace DAL.Interfaces
{
    public interface INhanSuRepository
    {
        // Vai trò
        List<VaiTroModel> LayTatCaVaiTro();

        // Nhân viên
        List<NhanVienModel> LayTatCaNhanVien();
        NhanVienModel? TimNhanVienTheoId(int maNhanVien);
        NhanVienModel? TimNhanVienTheoKyHieuHoacEmail(string kyHieu, string? email);
        int ThemNhanVien(NhanVienModel nv);
        bool CapNhatNhanVien(NhanVienModel nv);
        bool XoaNhanVien(int maNhanVien);

        // Tài khoản & Phân quyền
        List<TaiKhoanModel> LayTatCaTaiKhoan();
        TaiKhoanModel? TimTaiKhoanTheoTenDangNhap(string tenDangNhap);
        TaiKhoanModel? TimTaiKhoanTheoMaNhanVien(int maNhanVien);
        int ThemTaiKhoan(TaiKhoanModel tk);
        bool PhanQuyen(int maTaiKhoan, int maVaiTro, bool biKhoa);
        bool XoaTaiKhoan(int maTaiKhoan);
    }
}