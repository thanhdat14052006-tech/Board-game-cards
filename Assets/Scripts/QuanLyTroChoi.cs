using System;
using System.Collections.Generic;

// Cac hanh dong can am thanh
public enum HanhDongAmThanh { DanhBai, RutBai, HoUno, Thang, Thua }

public class QuanLyTroChoi
{
    public List<NguoiChoi> DanhSachNguoiChoi { get; } = new List<NguoiChoi>();
    public NguoiChoi NguoiThang { get; private set; }
    public LaBai LaTrenCung { get; private set; }
    public MauBai MauHienTai { get; private set; }
    public int ChiSoHienTai { get; private set; }
    public bool DaRutTrongLuot { get; private set; }

    public NguoiChoi NguoiHienTai => DanhSachNguoiChoi[ChiSoHienTai];
    public int SoLaConLai => bo.SoLa;

    public bool LaLuotNguoiThat => NguoiThang == null && ChiSoHienTai == 0;

    public Action<string> GhiLog;   // in log (Console hoặc UI)
    public Action ThayDoi;          // báo cho UI vẽ lại
    public Action<HanhDongAmThanh> AmThanh;   // báo cho UI phát âm thanh

    private BoBai bo;
    private int huong = 1;          // 1 = xuôi, -1 = ngược
    private LaBai laVuaRut;
    private bool cheDoTuDong;       // true khi chạy thử toàn bot (ChayTuDong)

    public QuanLyTroChoi(List<string> tenNguoiChoi)
    {
        foreach (string ten in tenNguoiChoi)
            DanhSachNguoiChoi.Add(new NguoiChoi(ten));
    }

    public void BatDau()
    {
        bo = new BoBai();
        huong = 1;
        ChiSoHienTai = 0;
        NguoiThang = null;
        DaRutTrongLuot = false;
        laVuaRut = null;

        foreach (var nguoi in DanhSachNguoiChoi)
            for (int i = 0; i < 7; i++)
                nguoi.NhanBai(bo.Rut());

        // Lá đầu tiên phải là lá số
        LaBai la = bo.Rut();
        while (la.Loai != LoaiBai.So)
        {
            bo.Bo(la);
            la = bo.Rut();
        }
        LaTrenCung = la;
        bo.Bo(la);
        MauHienTai = la.Mau;

        Log("Đã lật lá UNO đầu tiên.");
        ThayDoi?.Invoke();
    }

    // Dành cho người chơi thật 

    public bool CoTheDanh(LaBai la)
    {
        if (!LaLuotNguoiThat) return false;
        if (!NguoiHienTai.BaiTrenTay.Contains(la)) return false;
        if (DaRutTrongLuot && la != laVuaRut) return false;   // sau khi rút chỉ được đánh lá vừa rút
        return la.CoTheDanhLenTren(LaTrenCung, MauHienTai);
    }

    // mauChon chỉ dùng cho lá Wild
    public bool NguoiDanh(LaBai la, MauBai? mauChon)
    {
        if (!CoTheDanh(la)) return false;
        DanhLa(NguoiHienTai, la, mauChon);
        return true;
    }

    // Bấm lần 1: rút 1 lá. Nếu lá đó đánh được thì được chọn đánh hoặc bấm lần 2 để bỏ lượt.
    public void NguoiRut()
    {
        if (!LaLuotNguoiThat) return;

        if (DaRutTrongLuot)
        {
            Log(NguoiHienTai.Ten + " bỏ lượt.");
            KetThucLuot(1);
            return;
        }

        LaBai la = bo.Rut();
        if (la == null)
        {
            Log("Hết bài để rút.");
            KetThucLuot(1);
            return;
        }

        NguoiHienTai.NhanBai(la);
        DaRutTrongLuot = true;
        laVuaRut = la;
        Log(NguoiHienTai.Ten + " rút 1 lá.");
        PhatAmThanh(HanhDongAmThanh.RutBai);

        if (!la.CoTheDanhLenTren(LaTrenCung, MauHienTai))
            KetThucLuot(1);          // lá rút không đánh được, tự hết lượt
        else
            ThayDoi?.Invoke();
    }

    // Nút UNO: bấm được khi người chơi còn 1 lá (hô kịp trước khi bot đi)
    public bool CoTheHoUno => NguoiThang == null &&
        DanhSachNguoiChoi[0].BaiTrenTay.Count == 1 && !DanhSachNguoiChoi[0].DaHoUno;

    public void NguoiHoUno()
    {
        if (!CoTheHoUno) return;
        NguoiChoi nguoi = DanhSachNguoiChoi[0];
        nguoi.DaHoUno = true;
        Log(nguoi.Ten + " hô UNO!");
        PhatAmThanh(HanhDongAmThanh.HoUno);
        ThayDoi?.Invoke();
    }

    // Dành cho bot 

    public void LuotBot()
    {
        if (NguoiThang != null || LaLuotNguoiThat) return;
        KiemTraQuenHoUno();   // bot bắt lỗi trước khi đi
        XuLyLuotBot();
    }

    // Ai còn đúng 1 lá mà chưa hô UNO thì bị phạt rút 2 lá
    private void KiemTraQuenHoUno()
    {
        foreach (NguoiChoi nguoi in DanhSachNguoiChoi)
        {
            if (nguoi != NguoiHienTai && nguoi.BaiTrenTay.Count == 1 && !nguoi.DaHoUno)
            {
                Log(NguoiHienTai.Ten + " phát hiện " + nguoi.Ten + " quên hô UNO!");
                RutBai(nguoi, 2);
            }
        }
    }

    public void ChayTuDong(int toiDaLuot = 500)
    {
        cheDoTuDong = true;
        int luot = 0;
        while (NguoiThang == null && luot < toiDaLuot)
        {
            XuLyLuotBot();
            luot++;
        }

        if (NguoiThang != null)
            Log("=== " + NguoiThang.Ten + " THANG sau " + luot + " luot ===");
        else
            Log("Dung vi qua " + toiDaLuot + " luot");
    }

    private void XuLyLuotBot()
    {
        NguoiChoi nguoi = NguoiHienTai;
        List<LaBai> danhDuoc = nguoi.LayBaiCoTheDanh(LaTrenCung, MauHienTai);
        LaBai laChon = null;

        if (danhDuoc.Count > 0)
        {
            laChon = ChonLa(danhDuoc);
        }
        else
        {
            LaBai laRut = bo.Rut();
            if (laRut != null)
            {
                nguoi.NhanBai(laRut);
                Log(nguoi.Ten + " rút 1 lá.");
                PhatAmThanh(HanhDongAmThanh.RutBai);
                if (laRut.CoTheDanhLenTren(LaTrenCung, MauHienTai))
                    laChon = laRut;
            }
        }

        if (laChon == null)
        {
            Log(nguoi.Ten + " bỏ lượt.");
            KetThucLuot(1);
            return;
        }

        DanhLa(nguoi, laChon, null);
    }

    // Xử lý chung 

    private void DanhLa(NguoiChoi nguoi, LaBai la, MauBai? mauChon)
    {
        nguoi.DanhBai(la);
        bo.Bo(la);
        LaTrenCung = la;
        Log(nguoi.Ten + " đánh bài · Còn " + nguoi.BaiTrenTay.Count + " lá.");
        PhatAmThanh(HanhDongAmThanh.DanhBai);

        if (nguoi.DaHetBai)
        {
            NguoiThang = nguoi;
            DaRutTrongLuot = false;
            laVuaRut = null;
            PhatAmThanh(nguoi == DanhSachNguoiChoi[0] ? HanhDongAmThanh.Thang : HanhDongAmThanh.Thua);
            ThayDoi?.Invoke();
            return;
        }

        // Bot luôn tự hô UNO khi còn 1 lá
        if (nguoi.BaiTrenTay.Count == 1 && (ChiSoHienTai != 0 || cheDoTuDong))
        {
            nguoi.DaHoUno = true;
            Log("  " + nguoi.Ten + ": UNO!");
            PhatAmThanh(HanhDongAmThanh.HoUno);
        }

        int soBuoc = 1;
        int n = DanhSachNguoiChoi.Count;

        switch (la.Loai)
        {
            case LoaiBai.So:
                MauHienTai = la.Mau;
                break;

            case LoaiBai.MatLuot:
                MauHienTai = la.Mau;
                soBuoc = 2;
                break;

            case LoaiBai.DaoChieu:
                MauHienTai = la.Mau;
                huong = -huong;
                if (n == 2) soBuoc = 2;   // 2 người: Reverse như Skip
                break;

            case LoaiBai.Rut2:
                MauHienTai = la.Mau;
                RutBai(DanhSachNguoiChoi[TinhChiSo(ChiSoHienTai, 1)], 2);
                soBuoc = 2;
                break;

            case LoaiBai.DoiMau:
                MauHienTai = mauChon ?? ChonMau(nguoi);
                Log(nguoi.Ten + " đổi màu.");
                break;

            case LoaiBai.DoiMauRut4:
                MauHienTai = mauChon ?? ChonMau(nguoi);
                RutBai(DanhSachNguoiChoi[TinhChiSo(ChiSoHienTai, 1)], 4);
                soBuoc = 2;
                break;
        }

        KetThucLuot(soBuoc);
    }

    private void KetThucLuot(int soBuoc)
    {
        DaRutTrongLuot = false;
        laVuaRut = null;
        ChiSoHienTai = TinhChiSo(ChiSoHienTai, soBuoc);
        ThayDoi?.Invoke();
    }

    private void RutBai(NguoiChoi nguoi, int soLa)
    {
        for (int i = 0; i < soLa; i++) nguoi.NhanBai(bo.Rut());
        Log(nguoi.Ten + " phải rút " + soLa + " lá.");
        PhatAmThanh(HanhDongAmThanh.RutBai);
    }

    private LaBai ChonLa(List<LaBai> danhDuoc)
    {
        foreach (var la in danhDuoc)
            if (la.Mau != MauBai.DaNang) return la;
        return danhDuoc[0];
    }

    private MauBai ChonMau(NguoiChoi nguoi)
    {
        int[] dem = new int[5];
        foreach (var la in nguoi.BaiTrenTay)
            if (la.Mau != MauBai.DaNang) dem[(int)la.Mau]++;

        MauBai tot = MauBai.Do;
        int max = -1;
        for (int i = 0; i < 4; i++)
            if (dem[i] > max) { max = dem[i]; tot = (MauBai)i; }
        return tot;
    }

    private int TinhChiSo(int tuChiSo, int soBuoc)
    {
        int n = DanhSachNguoiChoi.Count;
        return ((tuChiSo + huong * soBuoc) % n + n) % n;
    }

    private void Log(string noiDung)
    {
        GhiLog?.Invoke(noiDung);
    }

    private void PhatAmThanh(HanhDongAmThanh suKien)
    {
        AmThanh?.Invoke(suKien);
    }
}
