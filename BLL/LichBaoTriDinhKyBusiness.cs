using System;
using System.Collections.Generic;
using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL
{
    public class LichBaoTriDinhKyBusiness : ILichBaoTriDinhKyBusiness
    {
        private readonly ILichBaoTriDinhKyRepository _repo;
        private readonly IBaoHanhRepository _baoHanhRepo;
        private readonly IPhieuBaoTriRepository _phieuRepo;

        public LichBaoTriDinhKyBusiness(
            ILichBaoTriDinhKyRepository repo,
            IBaoHanhRepository baoHanhRepo,
            IPhieuBaoTriRepository phieuRepo)
        {
            _repo = repo;
            _baoHanhRepo = baoHanhRepo;
            _phieuRepo = phieuRepo;
        }

        public List<LichBaoTriDinhKyModel> LayTatCa()
        {
            _repo.CapNhatTrangThaiQuaHan();
            return _repo.LayTatCa();
        }

        public List<LichBaoTriDinhKyModel> LayTheoMaThietBi(int maThietBi)
        {
            _repo.CapNhatTrangThaiQuaHan();
            return _repo.LayTheoMaThietBi(maThietBi);
        }

        public LichBaoTriDinhKyModel? TimTheoId(int maLichPM)
        {
            return _repo.TimTheoId(maLichPM);
        }

        public int ThemLich(LichBaoTriDinhKyModel lich)
        {
            if (lich.MaThietBi <= 0)
            {
                throw new Exception("Mã thiết bị không hợp lệ.");
            }
            if (lich.ChuKyThang <= 0)
            {
                throw new Exception("Chu kỳ bảo trì phải lớn hơn 0 tháng.");
            }

            if (lich.NgayBaoTriTiepTheo == DateTime.MinValue)
            {
                DateTime mocTinh;
                if (lich.NgayBaoTriGanNhat != null)
                {
                    mocTinh = lich.NgayBaoTriGanNhat.Value;
                }
                else
                {
                    mocTinh = DateTime.Today;
                }
                lich.NgayBaoTriTiepTheo = mocTinh.AddMonths(lich.ChuKyThang);
            }

            if (string.IsNullOrWhiteSpace(lich.TrangThaiLich))
            {
                lich.TrangThaiLich = "CHO_THUC_HIEN";
            }

            return _repo.ThemLich(lich);
        }

        public bool CapNhatLich(LichBaoTriDinhKyModel lich)
        {
            if (lich.MaLichPM <= 0)
            {
                throw new Exception("Mã lịch bảo trì không hợp lệ.");
            }
            if (lich.ChuKyThang <= 0)
            {
                throw new Exception("Chu kỳ bảo trì phải lớn hơn 0 tháng.");
            }

            return _repo.CapNhatLich(lich);
        }

        public bool HoanThanhKyBaoTri(int maLichPM)
        {
            LichBaoTriDinhKyModel? lich = _repo.TimTheoId(maLichPM);
            if (lich == null)
            {
                throw new Exception("Không tìm thấy lịch bảo trì cần hoàn thành.");
            }

            DateTime ngayHoanThanh = DateTime.Today;
            DateTime ngayTiepTheo = ngayHoanThanh.AddMonths(lich.ChuKyThang);
            return _repo.HoanThanhKyBaoTri(maLichPM, ngayHoanThanh, ngayTiepTheo);
        }

        public int CapNhatTrangThaiQuaHan()
        {
            return _repo.CapNhatTrangThaiQuaHan();
        }

        public bool XoaLich(int maLichPM)
        {
            if (maLichPM <= 0)
            {
                throw new Exception("Mã lịch bảo trì không hợp lệ.");
            }
            return _repo.XoaLich(maLichPM);
        }

        public string SinhPhieuTuLichPM(int maLichPM, string? kyHieuNhanVienTiepNhan)
        {
            LichBaoTriDinhKyModel? lich = _repo.TimTheoId(maLichPM);
            if (lich == null)
            {
                return "Không tìm thấy lịch bảo trì định kỳ.";
            }

            ThietBiBaoHanhModel? tb = _baoHanhRepo.TimThietBiTheoId(lich.MaThietBi);
            if (tb == null)
            {
                return "Không tìm thấy thiết bị của lịch bảo trì này.";
            }

            PhieuBaoTriModel p = new PhieuBaoTriModel();
            p.KyHieuPhieu = "PM-" + maLichPM + "-" + DateTime.Now.ToString("yyyyMMddHHmm");
            p.LoaiPhieu = "PM";
            p.SoSerial = tb.SoSerial;
            p.TenKhachHang = tb.TenKhachHang;
            p.SoDienThoaiKhach = tb.SoDienThoaiKhach;
            p.KyHieuNhanVienTiepNhan = kyHieuNhanVienTiepNhan;
            p.KyHieuKyThuatVien = lich.KyHieuKyThuatVien;
            p.MucDoUuTien = "TRUNG_BINH";
            p.HanSLA = lich.NgayBaoTriTiepTheo.AddDays(1);
            p.MoTaLoiBanDau = "Bảo trì định kỳ (PM) - Checklist: " + lich.NoiDungChecklist;
            p.DuocBaoHanh = (tb.TrangThaiBaoHanh == "CON_BAO_HANH");

            return _phieuRepo.ThemPhieu(p);
        }
    }
}