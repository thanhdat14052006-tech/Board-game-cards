using System;
using System.Collections.Generic;
using System.Linq;

public sealed class VanUno : VanBai<GheUno>, IBanUno
{
    private const int SoLaChiaDau = 7;

    private readonly Random ngauNhien;
    private BoBaiUno bo;
    private int huong = 1;
    private LaBaiUno laVuaRut;
    private bool cheDoTuDong;
    private int soBuocLuotNay = 1;

    public VanUno(IReadOnlyList<NguoiChoi> nguoiChoi, Random ngauNhien = null)
        : base(nguoiChoi, nguoi => new GheUno(nguoi))
    {
        this.ngauNhien = ngauNhien;
    }

    public GheUno GheThang { get; private set; }
    public LaBaiUno LaTrenCung { get; private set; }
    public MauBai MauHienTai { get; private set; }
    public bool DaRutTrongLuot { get; private set; }
    public int SoLaConLai => bo.SoLa;

    public override bool KetThuc => GheThang != null;

    public bool CoTheHoUno
    {
        get
        {
            GheUno ghe = GheNguoiThat;
            return !KetThuc && ghe != null && ghe.CanHoUno;
        }
    }

    private GheUno GheNguoiThat => DanhSachGhe.FirstOrDefault(g => g.LaNguoiThat);

    public void BatDau()
    {
        bo = new BoBaiUno(ngauNhien);
        huong = 1;
        Luot = 0;
        GheThang = null;
        DaRutTrongLuot = false;
        laVuaRut = null;

        foreach (GheUno nguoi in DanhSachGhe)
            for (int i = 0; i < SoLaChiaDau; i++)
                nguoi.NhanBai(bo.Rut());

        LaBaiUno la = bo.Rut();
        while (la.Loai != LoaiBai.So)
        {
            bo.Bo(la);
            la = bo.Rut();
        }
        LaTrenCung = la;
        bo.Bo(la);
        MauHienTai = la.Mau;

        GhiNhan("Đã lật lá UNO đầu tiên.");
        BaoThayDoi();
    }


    public bool CoTheDanh(LaBaiUno la)
    {
        if (!LaLuotNguoiThat) return false;
        if (!GheHienTai.CoBai(la)) return false;
        if (DaRutTrongLuot && la != laVuaRut) return false;
        return la.CoTheDanhLenTren(LaTrenCung, MauHienTai);
    }

    public bool NguoiDanh(LaBaiUno la, MauBai? mauChon)
    {
        if (!CoTheDanh(la)) return false;
        DanhLa(GheHienTai, la, mauChon);
        return true;
    }

    public void NguoiRut()
    {
        if (!LaLuotNguoiThat) return;

        if (DaRutTrongLuot)
        {
            GhiNhan(GheHienTai.Ten + " bỏ lượt.");
            KetThucLuot(1);
            return;
        }

        LaBaiUno la = bo.Rut();
        if (la == null)
        {
            GhiNhan("Hết bài để rút.");
            KetThucLuot(1);
            return;
        }

        GheHienTai.NhanBai(la);
        DaRutTrongLuot = true;
        laVuaRut = la;
        GhiNhan(GheHienTai.Ten + " rút 1 lá.");
        PhatAmThanh(HanhDongAmThanh.RutBai);

        if (!la.CoTheDanhLenTren(LaTrenCung, MauHienTai))
            KetThucLuot(1);
        else
            BaoThayDoi();
    }

    public void NguoiHoUno()
    {
        if (!CoTheHoUno) return;
        GheUno nguoi = GheNguoiThat;
        nguoi.HoUno();
        GhiNhan(nguoi.Ten + " hô UNO!");
        PhatAmThanh(HanhDongAmThanh.HoUno);
        BaoThayDoi();
    }


    protected override void XuLyLuotBot()
    {
        KiemTraQuenHoUno();
        DiLuotBot();
    }

    private void KiemTraQuenHoUno()
    {
        foreach (GheUno nguoi in DanhSachGhe)
        {
            if (nguoi != GheHienTai && nguoi.CanHoUno)
            {
                GhiNhan(GheHienTai.Ten + " phát hiện " + nguoi.Ten + " quên hô UNO!");
                RutBai(nguoi, 2);
            }
        }
    }

    public void ChayTuDong(int toiDaLuot = 500)
    {
        cheDoTuDong = true;
        int luot = 0;
        while (GheThang == null && luot < toiDaLuot)
        {
            DiLuotBot();
            luot++;
        }

        if (GheThang != null)
            GhiNhan("=== " + GheThang.Ten + " THANG sau " + luot + " luot ===");
        else
            GhiNhan("Dung vi qua " + toiDaLuot + " luot");
    }

    private void DiLuotBot()
    {
        GheUno nguoi = GheHienTai;
        List<LaBaiUno> danhDuoc = nguoi.LayBaiCoTheDanh(LaTrenCung, MauHienTai);
        LaBaiUno laChon = null;

        if (danhDuoc.Count > 0)
        {
            laChon = ChonLa(danhDuoc);
        }
        else
        {
            LaBaiUno laRut = bo.Rut();
            if (laRut != null)
            {
                nguoi.NhanBai(laRut);
                GhiNhan(nguoi.Ten + " rút 1 lá.");
                PhatAmThanh(HanhDongAmThanh.RutBai);
                if (laRut.CoTheDanhLenTren(LaTrenCung, MauHienTai))
                    laChon = laRut;
            }
        }

        if (laChon == null)
        {
            GhiNhan(nguoi.Ten + " bỏ lượt.");
            KetThucLuot(1);
            return;
        }

        DanhLa(nguoi, laChon, null);
    }


    private void DanhLa(GheUno nguoi, LaBaiUno la, MauBai? mauChon)
    {
        nguoi.DanhBai(la);
        bo.Bo(la);
        LaTrenCung = la;
        GhiNhan(nguoi.Ten + " đánh bài · Còn " + nguoi.SoLa + " lá.");
        PhatAmThanh(HanhDongAmThanh.DanhBai);

        if (nguoi.DaHetBai)
        {
            GheThang = nguoi;
            DaRutTrongLuot = false;
            laVuaRut = null;
            PhatAmThanhKetQua(nguoi);
            BaoThayDoi();
            return;
        }

        if (nguoi.SoLa == 1 && (!nguoi.LaNguoiThat || cheDoTuDong))
        {
            nguoi.HoUno();
            GhiNhan("  " + nguoi.Ten + ": UNO!");
            PhatAmThanh(HanhDongAmThanh.HoUno);
        }

        soBuocLuotNay = 1;
        la.AnDung(this, nguoi, mauChon);
        KetThucLuot(soBuocLuotNay);
    }

    private void KetThucLuot(int soBuoc)
    {
        DaRutTrongLuot = false;
        laVuaRut = null;
        Luot = TinhChiSo(Luot, soBuoc);
        BaoThayDoi();
    }

    private void RutBai(GheUno nguoi, int soLa)
    {
        for (int i = 0; i < soLa; i++) nguoi.NhanBai(bo.Rut());
        GhiNhan(nguoi.Ten + " phải rút " + soLa + " lá.");
        PhatAmThanh(HanhDongAmThanh.RutBai);
    }

    private LaBaiUno ChonLa(List<LaBaiUno> danhDuoc)
    {
        foreach (LaBaiUno la in danhDuoc)
            if (la.Mau != MauBai.DaNang) return la;
        return danhDuoc[0];
    }

    private int TinhChiSo(int tuChiSo, int soBuoc)
    {
        int n = SoGhe;
        return ((tuChiSo + huong * soBuoc) % n + n) % n;
    }


    void IBanUno.DatMau(MauBai mau) => MauHienTai = mau;

    void IBanUno.DaoChieu()
    {
        huong = -huong;
        if (SoGhe == 2) soBuocLuotNay = 2;
    }

    void IBanUno.BoQuaNguoiKe() => soBuocLuotNay = 2;

    void IBanUno.PhatNguoiKeRutBai(int soLa)
        => RutBai(DanhSachGhe[TinhChiSo(Luot, 1)], soLa);

    void IBanUno.ThongBao(string noiDung) => GhiNhan(noiDung);
}