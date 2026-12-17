using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BaoHanhThietBi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanSuController : ControllerBase
    {
        private readonly INhanSuBusiness _bll;

        public NhanSuController(INhanSuBusiness bll)
        {
            _bll = bll;
        }

        // --- VAI TRÒ ---
        [HttpGet("vai-tro")]
        public IActionResult LayVaiTro()
        {
            return Ok(_bll.LayTatCaVaiTro());
        }

        // --- NHÂN VIÊN ---
        [HttpGet("nhan-vien")]
        public IActionResult LayDanhSachNhanVien()
        {
            return Ok(_bll.LayTatCaNhanVien());
        }

        [HttpGet("nhan-vien/{id}")]
        public IActionResult LayNhanVienTheoId(int id)
        {
            var nv = _bll.TimNhanVienTheoId(id);
            if (nv == null) return NotFound(new { Message = "Không tìm thấy nhân viên." });
            return Ok(nv);
        }

        [HttpPost("nhan-vien")]
        public IActionResult ThemNhanVien([FromBody] NhanVienModel nv)
        {
            try
            {
                // Kiểm tra trùng ký hiệu nhân viên hoặc email trước khi thêm
                var daTonTai = _bll.TimNhanVienTheoKyHieuHoacEmail(nv.KyHieuNhanVien, nv.Email);
                if (daTonTai != null)
                {
                    return BadRequest(new
                    {
                        Message = "Ký hiệu nhân viên hoặc Email này đã tồn tại trước đó!",
                        MaNhanVien = daTonTai.MaNhanVien
                    });
                }

                int idMoi = _bll.ThemNhanVien(nv);
                return Ok(new { MaNhanVien = idMoi, Message = "Thêm nhân viên thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPut("nhan-vien")]
        public IActionResult CapNhatNhanVien([FromBody] NhanVienModel nv)
        {
            try
            {
                bool ok = _bll.CapNhatNhanVien(nv);
                if (!ok) return NotFound(new { Message = "Không tìm thấy nhân viên để cập nhật." });
                return Ok(new { Message = "Cập nhật nhân viên thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        [HttpDelete("nhan-vien/{id}")]
        public IActionResult XoaNhanVien(int id)
        {
            try
            {
                bool ok = _bll.XoaNhanVien(id);
                if (!ok) return NotFound(new { Message = "Không tìm thấy nhân viên để xóa." });
                return Ok(new { Message = "Xóa nhân viên thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Không thể xóa (nhân viên đang gắn với tài khoản): " + ex.Message });
            }
        }

        // --- TÀI KHOẢN & PHÂN QUYỀN ---
        [HttpGet("tai-khoan")]
        public IActionResult LayDanhSachTaiKhoan()
        {
            return Ok(_bll.LayTatCaTaiKhoan());
        }

        [HttpPost("dang-nhap")]
        public IActionResult DangNhap([FromBody] DangNhapModel req)
        {
            var tk = _bll.DangNhap(req.TenDangNhap, req.MatKhau);
            if (tk == null)
            {
                return Unauthorized(new { Message = "Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa." });
            }
            return Ok(tk);
        }

        [HttpPost("tai-khoan")]
        public IActionResult TaoTaiKhoan([FromBody] TaiKhoanModel tk)
        {
            try
            {
                // Kiểm tra trùng tên đăng nhập
                var trungTen = _bll.TimTaiKhoanTheoTenDangNhap(tk.TenDangNhap);
                if (trungTen != null)
                {
                    return BadRequest(new { Message = "Tên đăng nhập này đã tồn tại!" });
                }

                // Kiểm tra nhân viên này đã được cấp tài khoản chưa
                var daCoTK = _bll.TimTaiKhoanTheoMaNhanVien(tk.MaNhanVien);
                if (daCoTK != null)
                {
                    return BadRequest(new { Message = "Nhân viên này đã có tài khoản trước đó!" });
                }

                int idMoi = _bll.TaoTaiKhoan(tk);
                return Ok(new { MaTaiKhoan = idMoi, Message = "Tạo tài khoản thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPut("phan-quyen/{maTaiKhoan}")]
        public IActionResult PhanQuyen(int maTaiKhoan, [FromQuery] int maVaiTro, [FromQuery] bool biKhoa)
        {
            try
            {
                bool ok = _bll.PhanQuyen(maTaiKhoan, maVaiTro, biKhoa);
                if (!ok) return NotFound(new { Message = "Không tìm thấy tài khoản." });
                return Ok(new { Message = "Cập nhật phân quyền thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        [HttpDelete("tai-khoan/{id}")]
        public IActionResult XoaTaiKhoan(int id)
        {
            try
            {
                bool ok = _bll.XoaTaiKhoan(id);
                if (!ok) return NotFound(new { Message = "Không tìm thấy tài khoản để xóa." });
                return Ok(new { Message = "Xóa tài khoản thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }
    }
}