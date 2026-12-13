using System;
using System.Collections.Generic;

public sealed class BoBaiUno : BoBai<LaBaiUno>
{
    private readonly List<LaBaiUno> chongBo = new List<LaBaiUno>();

    public BoBaiUno(Random ngauNhien = null) : base(TaoBo(), ngauNhien) { }

    private static IEnumerable<LaBaiUno> TaoBo()
    {
        MauBai[] cacMau = { MauBai.Do, MauBai.Vang, MauBai.XanhLa, MauBai.XanhDuong };
        foreach (MauBai mau in cacMau)
        {
            yield return new LaSo(mau, 0);
            for (int n = 1; n <= 9; n++)
            {
                yield return new LaSo(mau, n);
                yield return new LaSo(mau, n);
            }
            for (int i = 0; i < 2; i++)
            {
                yield return new LaMatLuot(mau);
                yield return new LaDaoChieu(mau);
                yield return new LaRut2(mau);
            }
        }
        for (int i = 0; i < 4; i++)
        {
            yield return new LaDoiMau();
            yield return new LaDoiMauRut4();
        }
    }

    public override LaBaiUno Rut()
    {
        if (SoLa == 0) XaoLaiTuChongBo();
        return base.Rut();
    }

    public void Bo(LaBaiUno la) => chongBo.Add(la);

    private void XaoLaiTuChongBo()
    {
        if (chongBo.Count <= 1) return;
        LaBaiUno laTrenCung = chongBo[chongBo.Count - 1];
        chongBo.RemoveAt(chongBo.Count - 1);
        NapThem(chongBo);
        chongBo.Clear();
        chongBo.Add(laTrenCung);
    }
}
