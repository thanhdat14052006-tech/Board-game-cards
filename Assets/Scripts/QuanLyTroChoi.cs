using System;
using System.Collections.Generic;

public class QuanLyTroChoi
{
    public List<NguoiChoi> DanhSachNguoiChoi { get; } = new List<NguoiChoi>();
    public NguoiChoi NguoiThang { get; private set; }

    // Nơi in log, để class này không phụ thuộc Unity
    public Action<string> GhiLog;

    private BoBai bo;
    private int chiSoHienTai;
    private int huong = 1;          // 1 = xuôi, -1 = ngược
    private LaBai laTrenCung;
    private MauBai mauHienTai;

    public QuanLyTroChoi(List<string> tenNguoiChoi)
    {
        foreach (string ten in tenNguoiChoi)
            DanhSachNguoiChoi.Add(new NguoiChoi(ten));
    }

    public void BatDau()
    {
        bo = new BoBai();

        // Chia 7 lá cho mỗi người
        foreach (var nguoi in DanhSachNguoiChoi)
            for (int i = 0; i < 7; i++)
                nguoi.NhanBai(bo.Rut());

        // Lá đầu tiên phải là lá số, lá khác thì bỏ sang chồng bỏ
        LaBai la = bo.Rut();
        while (la.Loai != LoaiBai.So)
        {
            bo.Bo(la);
            la = bo.Rut();
        }
        laTrenCung = la;
        bo.Bo(la);
        mauHienTai = la.Mau;
        Log("La dau tien: " + la);
    }

    public void ChayTuDong(int toiDaLuot = 500)
    {
        int luot = 0;
        while (NguoiThang == null && luot < toiDaLuot)
        {
            XuLyLuot();
            luot++;
        }

        if (NguoiThang != null)
            Log("=== " + NguoiThang.Ten + " THANG sau " + luot + " luot ===");
        else
            Log("Dung vi qua " + toiDaLuot + " luot");
    }

    private void XuLyLuot()
    {
        NguoiChoi nguoi = DanhSachNguoiChoi[chiSoHienTai];
        List<LaBai> danhDuoc = nguoi.LayBaiCoTheDanh(laTrenCung, mauHienTai);
        LaBai laChon = null;

        if (danhDuoc.Count > 0)
        {
            laChon = ChonLa(danhDuoc);
        }
        else
        {
            // Không có lá hợp lệ: rút 1 lá, nếu đánh được thì đánh luôn
            LaBai laRut = bo.Rut();
            if (laRut != null)
            {
                nguoi.NhanBai(laRut);
                Log(nguoi.Ten + " rut 1 la");
                if (laRut.CoTheDanhLenTren(laTrenCung, mauHienTai))
                    laChon = laRut;
            }
        }

        if (laChon == null)
        {
            Log(nguoi.Ten + " bo luot");
            chiSoHienTai = TinhChiSo(chiSoHienTai, 1);
            return;
        }

        DanhLa(nguoi, laChon);
    }

    private void DanhLa(NguoiChoi nguoi, LaBai la)
    {
        nguoi.DanhBai(la);
        bo.Bo(la);
        laTrenCung = la;
        Log(nguoi.Ten + " danh " + la + " (con " + nguoi.BaiTrenTay.Count + " la)");

        if (nguoi.DaHetBai)
        {
            NguoiThang = nguoi;
            return;
        }

        int soBuoc = 1;   // bước nhảy sang người tiếp theo
        int n = DanhSachNguoiChoi.Count;

        switch (la.Loai)
        {
            case LoaiBai.So:
                mauHienTai = la.Mau;
                break;

            case LoaiBai.MatLuot:
                mauHienTai = la.Mau;
                soBuoc = 2;
                break;

            case LoaiBai.DaoChieu:
                mauHienTai = la.Mau;
                huong = -huong;
                if (n == 2) soBuoc = 2;   // 2 người: Reverse như Skip
                break;

            case LoaiBai.Rut2:
                mauHienTai = la.Mau;
                RutBai(DanhSachNguoiChoi[TinhChiSo(chiSoHienTai, 1)], 2);
                soBuoc = 2;
                break;

            case LoaiBai.DoiMau:
                mauHienTai = ChonMau(nguoi);
                Log("  doi sang mau " + mauHienTai);
                break;

            case LoaiBai.DoiMauRut4:
                mauHienTai = ChonMau(nguoi);
                Log("  doi sang mau " + mauHienTai);
                RutBai(DanhSachNguoiChoi[TinhChiSo(chiSoHienTai, 1)], 4);
                soBuoc = 2;
                break;
        }

        chiSoHienTai = TinhChiSo(chiSoHienTai, soBuoc);
    }

    private void RutBai(NguoiChoi nguoi, int soLa)
    {
        for (int i = 0; i < soLa; i++) nguoi.NhanBai(bo.Rut());
        Log("  " + nguoi.Ten + " bi rut " + soLa + " la");
    }

    // Bot basic: ưu tiên lá thường, để dành lá Wild
    private LaBai ChonLa(List<LaBai> danhDuoc)
    {
        foreach (var la in danhDuoc)
            if (la.Mau != MauBai.DaNang) return la;
        return danhDuoc[0];
    }

    // Chọn màu mà người chơi còn nhiều lá nhất
    private MauBai ChonMau(NguoiChoi nguoi)
    {
        int[] dem = new int[5];
        foreach (var la in nguoi.BaiTrenTay)
            if (la.Mau != MauBai.DaNang) dem[(int)la.Mau]++;

        MauBai tot = MauBai.Do;
        int max = -1;
        for (int i = 0; i < 4; i++)
        {
            if (dem[i] > max) { max = dem[i]; tot = (MauBai)i; }
        }
        return tot;
    }

    // Chỉ số vòng tròn: nhảy 'soBuoc' người theo chiều hiện tại
    private int TinhChiSo(int tuChiSo, int soBuoc)
    {
        int n = DanhSachNguoiChoi.Count;
        return ((tuChiSo + huong * soBuoc) % n + n) % n;
    }

    private void Log(string noiDung)
    {
        GhiLog?.Invoke(noiDung);
    }
}