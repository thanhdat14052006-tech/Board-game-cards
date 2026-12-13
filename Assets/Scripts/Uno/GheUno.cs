using System.Collections.Generic;

public sealed class GheUno : GheCoTay<LaBaiUno>
{
    public bool DaHoUno { get; private set; }

    public GheUno(NguoiChoi nguoi) : base(nguoi) { }

    public bool CanHoUno => SoLa == 1 && !DaHoUno;

    public void HoUno() => DaHoUno = true;

    public override void NhanBai(LaBaiUno la)
    {
        if (la == null) return;
        base.NhanBai(la);
        if (SoLa > 1) DaHoUno = false;
    }

    public List<LaBaiUno> LayBaiCoTheDanh(LaBaiUno laTrenCung, MauBai mauHienTai)
    {
        var ketQua = new List<LaBaiUno>();
        foreach (LaBaiUno la in BaiTrenTay)
            if (la.CoTheDanhLenTren(laTrenCung, mauHienTai)) ketQua.Add(la);
        return ketQua;
    }

    public MauBai ChonMauNhieuNhat()
    {
        int[] dem = new int[5];
        foreach (LaBaiUno la in BaiTrenTay)
            if (la.Mau != MauBai.DaNang) dem[(int)la.Mau]++;

        MauBai tot = MauBai.Do;
        int max = -1;
        for (int i = 0; i < 4; i++)
            if (dem[i] > max) { max = dem[i]; tot = (MauBai)i; }
        return tot;
    }
}
