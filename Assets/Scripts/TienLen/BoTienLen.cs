using System;
using System.Collections.Generic;

public enum KieuBoTienLen { Le, Doi, Sam, TuQuy, Sanh, BaDoiThong, BonDoiThong }

public abstract class BoTienLen
{
    public LaBaiTay LaCaoNhat { get; }
    public int SoLa { get; }
    public ulong MatNa { get; }
    public abstract KieuBoTienLen Kieu { get; }
    public abstract string Ten { get; }

    public bool LaMotHeo => Kieu == KieuBoTienLen.Le && LaCaoNhat.So == 2;
    public bool LaDoiHeo => Kieu == KieuBoTienLen.Doi && LaCaoNhat.So == 2;

    internal BoTienLen(LaBaiTay laCaoNhat, int soLa, ulong matNa)
    {
        LaCaoNhat = laCaoNhat;
        SoLa = soLa;
        MatNa = matNa;
    }

    public bool ChanDuoc(BoTienLen truoc)
    {
        if (truoc == null) return true;
        if (Kieu == truoc.Kieu && SoLa == truoc.SoLa)
            return LaCaoNhat.ThuTuTienLen > truoc.LaCaoNhat.ThuTuTienLen;
        return ChanDacBiet(truoc);
    }

    protected virtual bool ChanDacBiet(BoTienLen truoc) => false;

    public static BoTienLen NhanDien(IReadOnlyList<LaBaiTay> bai)
    {
        if (bai.Count == 0) return null;

        Span<int> dem = stackalloc int[15];
        dem.Clear();
        int nhoNhat = 15;
        LaBaiTay caoNhat = bai[0];
        ulong matNa = 0;
        foreach (LaBaiTay la in bai)
        {
            ulong bit = la.Bit;
            if ((matNa & bit) != 0) return null;
            matNa |= bit;
            dem[la.So]++;
            nhoNhat = Math.Min(nhoNhat, la.So);
            if (la.ThuTuTienLen > caoNhat.ThuTuTienLen) caoNhat = la;
        }

        int soLa = bai.Count;
        if (soLa == 1) return new BoLe(caoNhat, soLa, matNa);
        if (soLa == 2 && dem[caoNhat.So] == 2) return new BoDoi(caoNhat, soLa, matNa);
        if (soLa == 3 && dem[caoNhat.So] == 3) return new BoSam(caoNhat, soLa, matNa);
        if (soLa == 4 && dem[caoNhat.So] == 4) return new BoTuQuy(caoNhat, soLa, matNa);

        if (dem[2] > 0 || soLa < 3) return null;

        int doDai = caoNhat.So - nhoNhat + 1;
        BoTienLen bo;
        if (doDai == soLa) bo = new BoSanh(caoNhat, soLa, matNa);
        else if (doDai == 3 && soLa == 6) bo = new BoBaDoiThong(caoNhat, soLa, matNa);
        else if (doDai == 4 && soLa == 8) bo = new BoBonDoiThong(caoNhat, soLa, matNa);
        else return null;

        int soLaMoiSo = soLa / doDai;
        for (int so = nhoNhat; so <= caoNhat.So; so++)
            if (dem[so] != soLaMoiSo) return null;

        return bo;
    }
}

public sealed class BoLe : BoTienLen
{
    internal BoLe(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.Le;
    public override string Ten => "Lẻ";
}

public sealed class BoDoi : BoTienLen
{
    internal BoDoi(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.Doi;
    public override string Ten => "Đôi";
}

public sealed class BoSam : BoTienLen
{
    internal BoSam(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.Sam;
    public override string Ten => "Sám";
}

public sealed class BoSanh : BoTienLen
{
    internal BoSanh(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.Sanh;
    public override string Ten => "Sảnh";
}

public sealed class BoTuQuy : BoTienLen
{
    internal BoTuQuy(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.TuQuy;
    public override string Ten => "Tứ quý";

    protected override bool ChanDacBiet(BoTienLen truoc)
        => truoc.LaMotHeo || truoc.LaDoiHeo || truoc.Kieu == KieuBoTienLen.BaDoiThong;
}

public sealed class BoBaDoiThong : BoTienLen
{
    internal BoBaDoiThong(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.BaDoiThong;
    public override string Ten => "Ba đôi thông";

    protected override bool ChanDacBiet(BoTienLen truoc) => truoc.LaMotHeo;
}

public sealed class BoBonDoiThong : BoTienLen
{
    internal BoBonDoiThong(LaBaiTay laCaoNhat, int soLa, ulong matNa) : base(laCaoNhat, soLa, matNa) { }
    public override KieuBoTienLen Kieu => KieuBoTienLen.BonDoiThong;
    public override string Ten => "Bốn đôi thông";

    protected override bool ChanDacBiet(BoTienLen truoc)
        => truoc.LaMotHeo || truoc.LaDoiHeo ||
           truoc.Kieu == KieuBoTienLen.BaDoiThong || truoc.Kieu == KieuBoTienLen.TuQuy;
}
