using System;
using System.Collections.Generic;
using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL
{
    public class HoaDonBusiness : IHoaDonBusiness
    {
        private readonly IHoaDonRepository _repo;

        public HoaDonBusiness(IHoaDonRepository repo)
        {
            _repo = repo;
        }

        public List<HoaDonBaoHanhModel> LayTatCaHoaDon()
        {
            return _repo.LayTatCaHoaDon();
        }

        public HoaDonBaoHanhModel? TimHoaDonTheoId(int maHoaDon)
        {
            return _repo.TimHoaDonTheoId(maHoaDon);
        }

        public List<ChiTietHoaDonModel> LayChiTietTheoMaHoaDon(int maHoaDon)
        {
            return _repo.LayChiTietTheoMaHoaDon(maHoaDon);
        }

        public int TaoHoaDon(HoaDonBaoHanhModel hd, List<ChiTietHoaDonModel> chiTiet)
        {
            if (string.IsNullOrWhiteSpace(hd.KyHieuHoaDon))
            {
                throw new Exception("Ký hiệu hóa đơn không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(hd.KyHieuPhieu))
            {
                throw new Exception("Ký hiệu phiếu không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(hd.SoSerial))
            {
                throw new Exception("Số serial thiết bị không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(hd.TenKhachHang))
            {
                throw new Exception("Tên khách hàng không được để trống.");
            }
            if (hd.TienGiamTru < 0)
            {
                throw new Exception("Tiền giảm trừ không được nhỏ hơn 0.");
            }

            decimal tongTienChiTiet = 0;
            if (chiTiet != null && chiTiet.Count > 0)
            {
                foreach (ChiTietHoaDonModel item in chiTiet)
                {
                    if (item.SoLuong <= 0)
                    {
                        throw new Exception("Số lượng hạng mục chi tiết phải lớn hơn 0.");
                    }
                    if (item.DonGia < 0)
                    {
                        throw new Exception("Đơn giá hạng mục chi tiết không được âm.");
                    }
                    item.TongTien = item.SoLuong * item.DonGia;
                    tongTienChiTiet = tongTienChiTiet + item.TongTien;
                }
            }

            if (hd.DuocMienPhiBaoHanh)
            {
                hd.ThanhTien = 0;
            }
            else
            {
                decimal tongTruocGiam = hd.TienLinhKien + hd.TienCongSuaChua;
                if (tongTruocGiam == 0 && tongTienChiTiet > 0)
                {
                    tongTruocGiam = tongTienChiTiet;
                }

                decimal thanhTien = tongTruocGiam - hd.TienGiamTru;
                if (thanhTien < 0)
                {
                    thanhTien = 0;
                }
                hd.ThanhTien = thanhTien;
            }

            hd.TrangThaiHoaDon = "CHUA_THANH_TOAN";
            return _repo.TaoHoaDon(hd, chiTiet ?? new List<ChiTietHoaDonModel>());
        }

        public bool ThanhToanHoaDon(int maHoaDon, string hinhThucThanhToan)
        {
            if (string.IsNullOrWhiteSpace(hinhThucThanhToan))
            {
                throw new Exception("Vui lòng nhập hình thức thanh toán.");
            }

            HoaDonBaoHanhModel? hd = _repo.TimHoaDonTheoId(maHoaDon);
            if (hd == null)
            {
                throw new Exception("Không tìm thấy hóa đơn.");
            }
            if (hd.TrangThaiHoaDon == "DA_THANH_TOAN")
            {
                throw new Exception("Hóa đơn này đã được thanh toán trước đó.");
            }
            if (hd.TrangThaiHoaDon == "DA_HUY")
            {
                throw new Exception("Không thể thanh toán hóa đơn đã hủy.");
            }

            return _repo.CapNhatTrangThaiThanhToan(maHoaDon, "DA_THANH_TOAN", hinhThucThanhToan);
        }

        public bool HuyHoaDon(int maHoaDon)
        {
            HoaDonBaoHanhModel? hd = _repo.TimHoaDonTheoId(maHoaDon);
            if (hd == null)
            {
                throw new Exception("Không tìm thấy hóa đơn.");
            }
            if (hd.TrangThaiHoaDon == "DA_THANH_TOAN")
            {
                throw new Exception("Không thể hủy hóa đơn đã thanh toán.");
            }

            return _repo.CapNhatTrangThaiThanhToan(maHoaDon, "DA_HUY", hd.HinhThucThanhToan);
        }

        public bool CapNhatGhiChuVaGiamTru(int maHoaDon, decimal tienGiamTru, string? ghiChu)
        {
            if (tienGiamTru < 0)
            {
                throw new Exception("Tiền giảm trừ không được nhỏ hơn 0.");
            }

            HoaDonBaoHanhModel? hd = _repo.TimHoaDonTheoId(maHoaDon);
            if (hd == null)
            {
                throw new Exception("Không tìm thấy hóa đơn.");
            }
            if (hd.TrangThaiHoaDon != "CHUA_THANH_TOAN")
            {
                throw new Exception("Chỉ được sửa ghi chú hoặc giảm trừ khi hóa đơn chưa thanh toán.");
            }

            decimal thanhTienMoi = 0;
            if (!hd.DuocMienPhiBaoHanh)
            {
                decimal tongTruocGiam = hd.TienLinhKien + hd.TienCongSuaChua;
                if (tongTruocGiam == 0)
                {
                    List<ChiTietHoaDonModel> chiTiet = _repo.LayChiTietTheoMaHoaDon(maHoaDon);
                    foreach (ChiTietHoaDonModel item in chiTiet)
                    {
                        tongTruocGiam = tongTruocGiam + item.TongTien;
                    }
                }

                thanhTienMoi = tongTruocGiam - tienGiamTru;
                if (thanhTienMoi < 0)
                {
                    thanhTienMoi = 0;
                }
            }

            return _repo.CapNhatGhiChuVaGiamTru(maHoaDon, tienGiamTru, thanhTienMoi, ghiChu);
        }

        public bool XoaHoaDon(int maHoaDon)
        {
            if (maHoaDon <= 0)
            {
                throw new Exception("Mã hóa đơn không hợp lệ.");
            }

            HoaDonBaoHanhModel? hd = _repo.TimHoaDonTheoId(maHoaDon);
            if (hd == null)
            {
                return false;
            }
            if (hd.TrangThaiHoaDon == "DA_THANH_TOAN")
            {
                throw new Exception("Không thể xóa hóa đơn đã thanh toán.");
            }

            return _repo.XoaHoaDon(maHoaDon);
        }
    }
}