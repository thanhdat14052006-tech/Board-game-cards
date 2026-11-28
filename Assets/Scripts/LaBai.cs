public enum MauBai { Do, Vang, XanhLa, XanhDuong, DaNang }
public enum LoaiBai { So, MatLuot, DaoChieu, Rut2, DoiMau, DoiMauRut4 }

public class LaBai
{
    public MauBai Mau { get; set; }
    public LoaiBai Loai { get; }
    public int GiaTri { get; }   // chỉ có nghĩa khi Loại là Số

    public LaBai(MauBai mau, LoaiBai loai, int giaTri = -1)
    {
        Mau = mau;
        Loai = loai;
        GiaTri = giaTri;
    }

    public bool CoTheDanhLenTren(LaBai laTrenCung, MauBai mauHienTai)
    {
        if (Loai == LoaiBai.DoiMau || Loai == LoaiBai.DoiMauRut4) return true;
        if (Mau == mauHienTai) return true;
        if (Loai == laTrenCung.Loai && Loai != LoaiBai.So) return true;
        if (Loai == LoaiBai.So && laTrenCung.Loai == LoaiBai.So && GiaTri == laTrenCung.GiaTri) return true;
        return false;
    }
    public override string ToString()
    {
        if (Loai == LoaiBai.So) return Mau + " " + GiaTri;
        return Mau + " " + Loai;
    }
}