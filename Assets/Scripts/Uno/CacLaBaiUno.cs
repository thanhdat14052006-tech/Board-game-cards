
public sealed class LaSo : LaBaiUno
{
    private readonly int giaTri;

    public LaSo(MauBai mau, int giaTri) : base(mau)
    {
        this.giaTri = giaTri;
    }

    public override LoaiBai Loai => LoaiBai.So;
    public override int GiaTri => giaTri;
    public override string TenHienThi => Mau + " " + giaTri;

    protected override bool CungKyHieuVoi(LaBaiUno laKhac)
        => laKhac is LaSo laSo && laSo.giaTri == giaTri;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(Mau);
    }
}

public sealed class LaMatLuot : LaBaiUno
{
    public LaMatLuot(MauBai mau) : base(mau) { }
    public override LoaiBai Loai => LoaiBai.MatLuot;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(Mau);
        ban.BoQuaNguoiKe();
    }
}

public sealed class LaDaoChieu : LaBaiUno
{
    public LaDaoChieu(MauBai mau) : base(mau) { }
    public override LoaiBai Loai => LoaiBai.DaoChieu;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(Mau);
        ban.DaoChieu();
    }
}

public sealed class LaRut2 : LaBaiUno
{
    public LaRut2(MauBai mau) : base(mau) { }
    public override LoaiBai Loai => LoaiBai.Rut2;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(Mau);
        ban.PhatNguoiKeRutBai(2);
        ban.BoQuaNguoiKe();
    }
}

public abstract class LaDaNang : LaBaiUno
{
    protected LaDaNang() : base(MauBai.DaNang) { }

    public override bool CoTheDanhLenTren(LaBaiUno laTrenCung, MauBai mauHienTai) => true;
}

public sealed class LaDoiMau : LaDaNang
{
    public override LoaiBai Loai => LoaiBai.DoiMau;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(mauChon ?? nguoiDanh.ChonMauNhieuNhat());
        ban.ThongBao(nguoiDanh.Ten + " đổi màu.");
    }
}

public sealed class LaDoiMauRut4 : LaDaNang
{
    public override LoaiBai Loai => LoaiBai.DoiMauRut4;

    public override void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon)
    {
        ban.DatMau(mauChon ?? nguoiDanh.ChonMauNhieuNhat());
        ban.PhatNguoiKeRutBai(4);
        ban.BoQuaNguoiKe();
    }
}
