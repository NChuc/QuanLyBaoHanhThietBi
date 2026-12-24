using System;
using System.Collections.Generic;
using BLL.Interfaces;
using DAL.Interfaces;
using Model;

namespace BLL
{
    public class BaoCaoBusiness : IBaoCaoBusiness
    {
        private readonly IBaoCaoRepository _repo;

        public BaoCaoBusiness(IBaoCaoRepository repo)
        {
            _repo = repo;
        }

        public BaoCaoTongQuanModel LayBaoCaoTongQuan()
        {
            BaoCaoTongQuanModel kq = _repo.LayBaoCaoTongQuan();
            if (kq.TongSoPhieu > 0)
            {
                kq.TiLeBaoHanhMienPhi = Math.Round((decimal)kq.SoPhieuMienPhi * 100 / kq.TongSoPhieu, 2);
            }
            else
            {
                kq.TiLeBaoHanhMienPhi = 0;
            }
            return kq;
        }

        public List<ThongKeNhomLoiModel> LayThongKeNhomLoi()
        {
            List<ThongKeNhomLoiModel> ds = _repo.LayThongKeNhomLoi();
            int tong = 0;
            foreach (ThongKeNhomLoiModel item in ds)
            {
                tong = tong + item.SoLuong;
            }

            if (tong > 0)
            {
                foreach (ThongKeNhomLoiModel item in ds)
                {
                    item.TiLePhanTram = Math.Round((decimal)item.SoLuong * 100 / tong, 2);
                }
            }

            return ds;
        }

        public List<BaoCaoThietBiModel> LayBaoCaoDowntimeVaChiPhiTheoThietBi()
        {
            return _repo.LayBaoCaoDowntimeVaChiPhiTheoThietBi();
        }

        public ChiSoMTBFMTTRModel LayChiSoMTBFVaMTTR(int soNgay)
        {
            if (soNgay <= 0)
            {
                soNgay = 30;
            }

            ChiSoMTBFMTTRModel kq = _repo.LayChiSoMTBFVaMTTR(soNgay);
            decimal tongGioKeHoach = kq.SoLuongThietBi * soNgay * 24m;
            decimal tongGioVanHanh = tongGioKeHoach - kq.TongDowntimeGio;
            if (tongGioVanHanh < 0)
            {
                tongGioVanHanh = 0;
            }

            if (kq.TongSoLanHongCM > 0)
            {
                kq.MTTR_Gio = Math.Round(kq.TongDowntimeGio / kq.TongSoLanHongCM, 2);
                kq.MTBF_Gio = Math.Round(tongGioVanHanh / kq.TongSoLanHongCM, 2);
            }
            else
            {
                kq.MTTR_Gio = 0;
                kq.MTBF_Gio = Math.Round(tongGioVanHanh, 2);
            }

            return kq;
        }
    }
}