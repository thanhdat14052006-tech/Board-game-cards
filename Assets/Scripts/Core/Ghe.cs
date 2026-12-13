using System;
using System.Collections.Generic;

public abstract class Ghe
{
    public NguoiChoi Nguoi { get; }

    public string Ten => Nguoi.Ten;
    public bool LaNguoiThat => Nguoi.LaNguoiThat;

    protected Ghe(NguoiChoi nguoi)
    {
        Nguoi = nguoi;
    }

    public override string ToString() => Ten;
}

public abstract class GheCoTay<TBai> : Ghe where TBai : Bai
{
    private readonly TayBai<TBai> tay = new TayBai<TBai>();

    protected GheCoTay(NguoiChoi nguoi) : base(nguoi) { }

    public IReadOnlyList<TBai> BaiTrenTay => tay.Bai;
    public int SoLa => tay.SoLa;
    public bool DaHetBai => tay.DaHet;
    public bool CoBai(TBai la) => tay.Chua(la);

    public virtual void NhanBai(TBai la) => tay.NhanBai(la);

    public virtual bool DanhBai(TBai la) => tay.DanhBai(la);

    protected int XoaBaiNeu(Predicate<TBai> dieuKien) => tay.DanhCacLa(dieuKien);

    protected void SapXepBai(Comparison<TBai> soSanh) => tay.SapXep(soSanh);
}
