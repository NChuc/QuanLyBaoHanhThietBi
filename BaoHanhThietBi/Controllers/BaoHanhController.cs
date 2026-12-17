using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BaoHanhThietBi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaoHanhController : ControllerBase
    {
        private readonly IBaoHanhBusiness _bll;

        public BaoHanhController(IBaoHanhBusiness bll)
        {
            _bll = bll;
        }

        // 1. Lấy danh sách chính sách bảo hành
        [HttpGet("chinh-sach")]
        public IActionResult LayChinhSach()
        {
            return Ok(_bll.LayTatCaChinhSach());
        }

        // 2. Lấy danh sách thiết bị bảo hành
        [HttpGet("thiet-bi")]
        public IActionResult LayDanhSachThietBi()
        {
            return Ok(_bll.LayTatCaThietBi());
        }

        // 3. Tra cứu hồ sơ thiết bị + lịch sử sửa chữa theo số Serial
        [HttpGet("tra-cuu/{soSerial}")]
        public IActionResult TraCuu(string soSerial)
        {
            var tb = _bll.TimThietBiTheoSerial(soSerial);
            if (tb == null)
            {
                return NotFound(new { Message = "Không tìm thấy thiết bị." });
            }

            var lichSu = _bll.LayLichSuTheoMaThietBi(tb.MaThietBi);
            return Ok(new { ThietBi = tb, LichSuSuaChua = lichSu });
        }

        // 4. Tạo mới & kích hoạt bảo hành
        [HttpPost("kich-hoat")]
        public IActionResult KichHoat([FromBody] ThietBiBaoHanhModel tb)
        {
            try
            {
                // Kiểm tra xem số Serial này đã được kích hoạt bảo hành chưa
                var thietBiCu = _bll.TimThietBiTheoSerial(tb.SoSerial);
                if (thietBiCu != null)
                {
                    return BadRequest(new
                    {
                        Message = "Thiết bị này đã được kích hoạt bảo hành trước đó!",
                        
                    });
                }

                int idMoi = _bll.KichHoatBaoHanh(tb);
                return Ok(new { MaThietBi = idMoi, Message = "Kích hoạt thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi " + ex.Message });
            }
        }

        // 5. Sửa / gia hạn bảo hành
        [HttpPut("gia-han/{maThietBi}")]
        public IActionResult GiaHan(int maThietBi, [FromQuery] int soThang)
        {
            try
            {
                bool ok = _bll.GiaHanBaoHanh(maThietBi, soThang);
                if (!ok) return NotFound(new { Message = "Không tìm thấy thiết bị." });
                return Ok(new { Message = "Gia hạn thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 6. Dừng bảo hành thủ công
        [HttpPut("dung-thu-cong/{maThietBi}")]
        public IActionResult DungThuCong(int maThietBi, [FromQuery] string lyDo)
        {
            try
            {
                bool ok = _bll.DungBaoHanhThuCong(maThietBi, lyDo);
                if (!ok) return NotFound(new { Message = "Không tìm thấy thiết bị." });
                return Ok(new { Message = "Đã dừng bảo hành!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Lỗi: " + ex.Message });
            }
        }

        // 7. Quét và dừng bảo hành tự động khi quá hạn
        [HttpPost("dung-tu-dong")]
        public IActionResult DungTuDong()
        {
            int soLuong = _bll.TuDongDungQuaHan();
            return Ok(new { SoLuong = soLuong, Message = "Đã cập nhật xong các máy quá hạn." });
        }
    }
}