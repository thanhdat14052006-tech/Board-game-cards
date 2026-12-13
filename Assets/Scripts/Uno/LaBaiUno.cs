public enum MauBai { Do, Vang, XanhLa, XanhDuong, DaNang }
public enum LoaiBai { So, MatLuot, DaoChieu, Rut2, DoiMau, DoiMauRut4 }

public abstract class LaBaiUno : Bai
{
    public MauBai Mau { get; }
    public abstract LoaiBai Loai { get; }
    public virtual int GiaTri => -1;

    protected LaBaiUno(MauBai mau)
    {
        Mau = mau;
    }

    public virtual bool CoTheDanhLenTren(LaBaiUno laTrenCung, MauBai mauHienTai)
        => Mau == mauHienTai || CungKyHieuVoi(laTrenCung);

    protected virtual bool CungKyHieuVoi(LaBaiUno laKhac) => Loai == laKhac.Loai;

    public abstract void AnDung(IBanUno ban, GheUno nguoiDanh, MauBai? mauChon);

    public override string TenHienThi => Mau + " " + Loai;
}
