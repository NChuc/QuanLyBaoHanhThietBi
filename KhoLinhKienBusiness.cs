using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL
{
    public class KhoLinhKienBusiness : IKhoLinhKienBusiness
    {
        private readonly IKhoLinhKienRepository _repo;

        public KhoLinhKienBusiness(IKhoLinhKienRepository repo)
        {
            _repo = repo;
        }

        public List<LinhKienModel> LayTatCaLinhKien()
        {
            return _repo.LayTatCaLinhKien();
        }


        public List<GiaoDichKhoModel> LayTatCaGiaoDich()
        {
            return _repo.LayTatCaGiaoDich();
        }

        // Cảnh báo danh sách linh kiện chạm hoặc dưới định mức tối thiểu
        public List<LinhKienModel> CanhBaoTonToiThieu()
        {
            return _repo.LayDanhSachSapHetHang();
        }

        // Lập kế hoạch nhập bổ sung: mặc định đề xuất nhập gấp đôi mức tối thiểu (TonToiThieu * 2 - SoLuongTon)
        public List<KeHoachNhapBoSungModel> LapKeHoachNhapBoSung()
        {
            List<LinhKienModel> dsSapHet = _repo.LayDanhSachSapHetHang();
            List<KeHoachNhapBoSungModel> keHoach = new List<KeHoachNhapBoSungModel>();

            foreach (var lk in dsSapHet)
            {
                int mucTieu = lk.TonToiThieu * 2;
                int soLuongCanNhap = mucTieu - lk.SoLuongTon;
                if (soLuongCanNhap <= 0)
                {
                    soLuongCanNhap = lk.TonToiThieu;
                }

                KeHoachNhapBoSungModel dong = new KeHoachNhapBoSungModel();
                dong.MaLinhKien = lk.MaLinhKien;
                dong.KyHieuLinhKien = lk.KyHieuLinhKien;
                dong.TenLinhKien = lk.TenLinhKien;
                dong.DonViTinh = lk.DonViTinh;
                dong.SoLuongTon = lk.SoLuongTon;
                dong.TonToiThieu = lk.TonToiThieu;
                dong.SoLuongCanNhap = soLuongCanNhap;
                dong.GiaNhap = lk.GiaNhap;
                dong.DuKienChiPhi = soLuongCanNhap * lk.GiaNhap;

                keHoach.Add(dong);
            }

            return keHoach;
        }

        public List<DeXuatLinhKienModel> LayTatCaDeXuat()
        {
            return _repo.LayTatCaDeXuat();
        }

        public List<DeXuatLinhKienModel> LayDeXuatTheoMaPhieu(int maPhieu)
        {
            return _repo.LayDeXuatTheoMaPhieu(maPhieu);
        }

        // Tạo phiếu đề xuất linh kiện khi kỹ thuật viên kiểm tra/sửa chữa
        public int TaoDeXuatLinhKien(DeXuatLinhKienModel dx)
        {
            if (dx.MaPhieu <= 0)
            {
                throw new Exception("Mã phiếu bảo trì không hợp lệ.");
            }
            if (dx.SoLuong <= 0)
            {
                throw new Exception("Số lượng đề xuất phải lớn hơn 0.");
            }

            var lk = _repo.TimLinhKienTheoKyHieu(dx.KyHieuLinhKien);
            if (lk == null)
            {
                throw new Exception("Không tìm thấy linh kiện có ký hiệu: " + dx.KyHieuLinhKien);
            }

            // Tự động lấy tên và đơn giá bán từ bảng LinhKien
            dx.TenLinhKien = lk.TenLinhKien;
            dx.DonGia = lk.GiaBan;
            dx.TrangThaiDeXuat = "CHO_DUYET";

            return _repo.TaoDeXuatLinhKien(dx);
        }

        // Thủ kho duyệt đề xuất -> tự động trừ tồn kho + ghi GiaoDichKho
        public bool DuyetDeXuat(int maDeXuat, string kyHieuThuKho)
        {
            var dx = _repo.TimDeXuatTheoId(maDeXuat);
            if (dx == null)
            {
                throw new Exception("Không tìm thấy phiếu đề xuất.");
            }
            if (dx.TrangThaiDeXuat != "CHO_DUYET")
            {
                throw new Exception("Phiếu đề xuất này đã được xử lý trước đó.");
            }

            var lk = _repo.TimLinhKienTheoKyHieu(dx.KyHieuLinhKien);
            if (lk == null)
            {
                throw new Exception("Không tìm thấy linh kiện trong kho.");
            }
            if (lk.SoLuongTon < dx.SoLuong)
            {
                throw new Exception("Tồn kho không đủ để duyệt xuất (hiện còn: " + lk.SoLuongTon + ").");
            }

            GiaoDichKhoModel gd = new GiaoDichKhoModel();
            gd.MaLinhKien = lk.MaLinhKien;
            gd.SoLuong = dx.SoLuong;
            gd.MaChungTuThamChieu = "DX-" + dx.MaDeXuat;
            gd.KyHieuThuKho = kyHieuThuKho;

            bool daXuat = _repo.XuatKhoSuaChua(gd);
            if (!daXuat)
            {
                return false;
            }

            return _repo.CapNhatTrangThaiDeXuat(maDeXuat, "DA_DUYET", kyHieuThuKho);
        }

        // Thủ kho từ chối đề xuất
        public bool TuChoiDeXuat(int maDeXuat, string kyHieuThuKho)
        {
            var dx = _repo.TimDeXuatTheoId(maDeXuat);
            if (dx == null)
            {
                throw new Exception("Không tìm thấy phiếu đề xuất.");
            }
            if (dx.TrangThaiDeXuat != "CHO_DUYET")
            {
                throw new Exception("Phiếu đề xuất này đã được xử lý trước đó.");
            }

            return _repo.CapNhatTrangThaiDeXuat(maDeXuat, "TU_CHOI", kyHieuThuKho);
        }


        public int ThemLinhKien(LinhKienModel lk)
        {
            return _repo.ThemLinhKien(lk);
        }

        public bool CapNhatLinhKien(LinhKienModel lk)
        {
            return _repo.CapNhatLinhKien(lk);
        }

        public bool XoaLinhKien(int maLinhKien)
        {
            return _repo.XoaLinhKien(maLinhKien);
        }

        public bool NhapKho(GiaoDichKhoModel gd)
        {
            if (gd.SoLuong <= 0)
            {
                throw new Exception("Số lượng nhập phải lớn hơn 0.");
            }
            return _repo.NhapKho(gd);
        }

        public bool XuatKhoSuaChua(GiaoDichKhoModel gd)
        {
            if (gd.SoLuong <= 0)
            {
                throw new Exception("Số lượng xuất phải lớn hơn 0.");
            }

            var lk = _repo.TimLinhKienTheoId(gd.MaLinhKien);
            if (lk == null)
            {
                throw new Exception("Không tìm thấy linh kiện.");
            }
            if (lk.SoLuongTon < gd.SoLuong)
            {
                throw new Exception("Số lượng tồn kho không đủ (hiện còn: " + lk.SoLuongTon + ").");
            }

            return _repo.XuatKhoSuaChua(gd);
        }

        public bool HoanTraKhiHuy(GiaoDichKhoModel gd)
        {
            if (gd.SoLuong <= 0)
            {
                throw new Exception("Số lượng hoàn trả phải lớn hơn 0.");
            }
            return _repo.HoanTraKhiHuy(gd);
        }
    }
}