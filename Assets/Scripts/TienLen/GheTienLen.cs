using System.Collections.Generic;

public sealed class GheTienLen : GheCoTay<LaBaiTay>
{
    private readonly List<BoTienLen> cacBoCoThe = new List<BoTienLen>();

    public bool DaBoVong { get; private set; }

    public IReadOnlyList<BoTienLen> CacBoCoThe => cacBoCoThe;

    public GheTienLen(NguoiChoi nguoi) : base(nguoi) { }

    public void NhanBaiLucChia(IEnumerable<LaBaiTay> cacLa)
    {
        foreach (LaBaiTay la in cacLa) NhanBai(la);
        SapXepBai((a, b) => a.ThuTuTienLen.CompareTo(b.ThuTuTienLen));
        if (!LaNguoiThat) TimCacBoCoThe();
    }

    public void DanhBo(BoTienLen bo)
    {
        XoaBaiNeu(la => (bo.MatNa & la.Bit) != 0);
        if (!LaNguoiThat) cacBoCoThe.RemoveAll(cach => (cach.MatNa & bo.MatNa) != 0);
    }

    public void BoVong() => DaBoVong = true;
    public void MoVongMoi() => DaBoVong = false;

    private void TimCacBoCoThe()
    {
        cacBoCoThe.Clear();
        IReadOnlyList<LaBaiTay> bai = BaiTrenTay;
        var chon = new List<LaBaiTay>(bai.Count);
        for (int matNa = 1; matNa < (1 << bai.Count); matNa++)
        {
            chon.Clear();
            for (int i = 0; i < bai.Count; i++)
                if ((matNa & (1 << i)) != 0) chon.Add(bai[i]);

            BoTienLen bo = BoTienLen.NhanDien(chon);
            if (bo != null) cacBoCoThe.Add(bo);
        }
    }
}
