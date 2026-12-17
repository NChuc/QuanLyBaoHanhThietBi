using Model;

namespace BLL.Interfaces
{
    public interface INhanSuBusiness
    {
        List<VaiTroModel> LayTatCaVaiTro();

        List<NhanVienModel> LayTatCaNhanVien();
        NhanVienModel? TimNhanVienTheoId(int maNhanVien);
        NhanVienModel? TimNhanVienTheoKyHieuHoacEmail(string kyHieu, string? email);
        int ThemNhanVien(NhanVienModel nv);
        bool CapNhatNhanVien(NhanVienModel nv);
        bool XoaNhanVien(int maNhanVien);

        List<TaiKhoanModel> LayTatCaTaiKhoan();
        TaiKhoanModel? DangNhap(string tenDangNhap, string matKhau);
        TaiKhoanModel? TimTaiKhoanTheoTenDangNhap(string tenDangNhap);
        TaiKhoanModel? TimTaiKhoanTheoMaNhanVien(int maNhanVien);
        int TaoTaiKhoan(TaiKhoanModel tk);
        bool PhanQuyen(int maTaiKhoan, int maVaiTro, bool biKhoa);
        bool XoaTaiKhoan(int maTaiKhoan);
    }
}