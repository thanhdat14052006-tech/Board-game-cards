using System;
using System.Collections.Generic;

public sealed class TayBai<TBai> where TBai : Bai
{
    private readonly List<TBai> bai = new List<TBai>();

    public IReadOnlyList<TBai> Bai => bai;
    public int SoLa => bai.Count;
    public bool DaHet => bai.Count == 0;

    public void NhanBai(TBai la)
    {
        if (la == null) return;
        bai.Add(la);
    }

    public bool Chua(TBai la) => bai.Contains(la);

    public bool DanhBai(TBai la) => bai.Remove(la);

    public int DanhCacLa(Predicate<TBai> dieuKien) => bai.RemoveAll(dieuKien);

    public void SapXep(Comparison<TBai> soSanh) => bai.Sort(soSanh);
}
