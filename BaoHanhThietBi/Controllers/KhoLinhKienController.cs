using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BaoHanhThietBi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhoLinhKienController : ControllerBase
    {
        private readonly IKhoLinhKienBusiness _bll;

        public KhoLinhKienController(IKhoLinhKienBusiness bll)
        {
            _bll = bll;
        }

        // 1. Lấy danh sách linh kiện
        [HttpGet("linh-kien")]
        public IActionResult LayDanhSachLinhKien()
        {
            return Ok(_bll.LayTatCaLinhKien());
        }

        // 2. Lấy lịch sử giao dịch kho
        [HttpGet("giao-dich")]
        public IActionResult LayLichSuGiaoDich()
        {
            return Ok(_bll.LayTatCaGiaoDich());
        }

        // 3. Cảnh báo các linh kiện tồn kho <= định mức tối thiểu
        [HttpGet("canh-bao-ton-toi-thieu")]
        public IActionResult CanhBao()
        {
            var ds = _bll.CanhBaoTonToiThieu();
            return Ok(new
            {
                SoLuongCanhBao = ds.Count,
                DanhSach = ds
            });
        }

        // 4. Lập kế hoạch nhập bổ sung cho các linh kiện sắp hết
        [HttpGet("ke-hoach-nhap-bo-sung")]
        public IActionResult KeHoachNhap()
        {
            var ds = _bll.LapKeHoachNhapBoSung();
            return Ok(ds);
        }

        // 11. Lấy danh sách tất cả phiếu đề xuất linh kiện
        [HttpGet("de-xuat")]
        public IActionResult LayDanhSachDeXuat()
        {
            return Ok(_bll.LayTatCaDeXuat());
        }

        // 12. Lấy danh sách đề xuất theo mã phiếu bảo trì
        [HttpGet("de-xuat/phieu/{maPhieu}")]
        public IActionResult LayDeXuatTheoPhieu(int maPhieu)
        {
            return Ok(_bll.LayDeXuatTheoMaPhieu(maPhieu));
        }

        // 13. Tạo phiếu đề xuất linh kiện khi chuyển giao sửa chữa
        [HttpPost("de-xuat")]
        public IActionResult TaoDeXuat([FromBody] DeXuatLinhKienModel dx)
        {
            try
            {
                int idMoi = _bll.TaoDeXuatLinhKien(dx);
                return Ok(new { MaDeXuat = idMoi, Message = "Tạo phiếu đề xuất linh kiện thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 14. Thủ kho duyệt phiếu đề xuất (tự động trừ tồn kho + ghi giao dịch kho)
        [HttpPut("de-xuat/duyet/{maDeXuat}")]
        public IActionResult DuyetDeXuat(int maDeXuat, [FromQuery] string kyHieuThuKho)
        {
            try
            {
                bool ok = _bll.DuyetDeXuat(maDeXuat, kyHieuThuKho);
                if (!ok) return BadRequest(new { Message = "Duyệt đề xuất thất bại." });
                return Ok(new { Message = "Đã duyệt đề xuất và trừ tồn kho!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 15. Thủ kho từ chối phiếu đề xuất
        [HttpPut("de-xuat/tu-choi/{maDeXuat}")]
        public IActionResult TuChoiDeXuat(int maDeXuat, [FromQuery] string kyHieuThuKho)
        {
            try
            {
                bool ok = _bll.TuChoiDeXuat(maDeXuat, kyHieuThuKho);
                if (!ok) return BadRequest(new { Message = "Từ chối đề xuất thất bại." });
                return Ok(new { Message = "Đã từ chối phiếu đề xuất." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }


        // 5. Thêm linh kiện mới
        [HttpPost("linh-kien")]
        public IActionResult ThemLinhKien([FromBody] LinhKienModel lk)
        {
            try
            {
                int idMoi = _bll.ThemLinhKien(lk);
                return Ok(new { MaLinhKien = idMoi, Message = "Thêm linh kiện thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 6. Sửa linh kiện
        [HttpPut("linh-kien")]
        public IActionResult SuaLinhKien([FromBody] LinhKienModel lk)
        {
            try
            {
                bool ok = _bll.CapNhatLinhKien(lk);
                if (!ok) return NotFound(new { Message = "Không tìm thấy linh kiện." });
                return Ok(new { Message = "Cập nhật linh kiện thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 7. Xóa linh kiện
        [HttpDelete("linh-kien/{id}")]
        public IActionResult XoaLinhKien(int id)
        {
            try
            {
                bool ok = _bll.XoaLinhKien(id);
                if (!ok) return NotFound(new { Message = "Không tìm thấy linh kiện." });
                return Ok(new { Message = "Xóa linh kiện thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Không thể xóa (linh kiện đã có giao dịch kho): " + ex.Message });
            }
        }

        // 8. Nhập kho bổ sung (tự động cộng tồn)
        [HttpPost("nhap-kho")]
        public IActionResult NhapKho([FromBody] GiaoDichKhoModel gd)
        {
            try
            {
                bool ok = _bll.NhapKho(gd);
                if (!ok) return NotFound(new { Message = "Không tìm thấy linh kiện để nhập kho." });
                return Ok(new { Message = "Nhập kho và cộng tồn thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 9. Xuất kho sửa chữa (tự động trừ tồn)
        [HttpPost("xuat-kho")]
        public IActionResult XuatKho([FromBody] GiaoDichKhoModel gd)
        {
            try
            {
                bool ok = _bll.XuatKhoSuaChua(gd);
                if (!ok) return BadRequest(new { Message = "Xuất kho thất bại." });
                return Ok(new { Message = "Xuất kho và trừ tồn thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 10. Hoàn trả kho khi hủy (tự động cộng lại tồn)
        [HttpPost("hoan-tra-kho")]
        public IActionResult HoanTra([FromBody] GiaoDichKhoModel gd)
        {
            try
            {
                bool ok = _bll.HoanTraKhiHuy(gd);
                if (!ok) return NotFound(new { Message = "Không tìm thấy linh kiện để hoàn trả." });
                return Ok(new { Message = "Hoàn trả kho và cộng lại tồn thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }
    }
}