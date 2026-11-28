using System;
using System.Collections.Generic;

public class BoBai
{
    private List<LaBai> chongRut = new List<LaBai>();
    private List<LaBai> chongBo = new List<LaBai>();
    private static Random ngauNhien = new Random();

    public BoBai()
    {
        TaoBo();
        Tron(chongRut);
    }

    private void TaoBo()
    {
        MauBai[] cacMau = { MauBai.Do, MauBai.Vang, MauBai.XanhLa, MauBai.XanhDuong };
        foreach (var mau in cacMau)
        {
            chongRut.Add(new LaBai(mau, LoaiBai.So, 0));      // 1 lá số 0
            for (int n = 1; n <= 9; n++)                       // 2 lá mỗi số 1-9
            {
                chongRut.Add(new LaBai(mau, LoaiBai.So, n));
                chongRut.Add(new LaBai(mau, LoaiBai.So, n));
            }
            for (int i = 0; i < 2; i++)                        // 2 lá mỗi loại chức năng
            {
                chongRut.Add(new LaBai(mau, LoaiBai.MatLuot));
                chongRut.Add(new LaBai(mau, LoaiBai.DaoChieu));
                chongRut.Add(new LaBai(mau, LoaiBai.Rut2));
            }
        }
        for (int i = 0; i < 4; i++)                            // 8 lá đổi màu
        {
            chongRut.Add(new LaBai(MauBai.DaNang, LoaiBai.DoiMau));
            chongRut.Add(new LaBai(MauBai.DaNang, LoaiBai.DoiMauRut4));
        }
    }

    // Thuật toán Fisher-Yates
    private void Tron(List<LaBai> danhSach)
    {
        for (int i = danhSach.Count - 1; i > 0; i--)
        {
            int j = ngauNhien.Next(i + 1);
            (danhSach[i], danhSach[j]) = (danhSach[j], danhSach[i]);
        }
    }

    public LaBai Rut()
    {
        if (chongRut.Count == 0) XaoLaiTuChongBo();
        if (chongRut.Count == 0) return null;
        LaBai la = chongRut[chongRut.Count - 1];
        chongRut.RemoveAt(chongRut.Count - 1);
        return la;
    }

    public void Bo(LaBai la) => chongBo.Add(la);

    private void XaoLaiTuChongBo()
    {
        if (chongBo.Count <= 1) return;
        LaBai laTrenCung = chongBo[chongBo.Count - 1];
        chongBo.RemoveAt(chongBo.Count - 1);
        chongRut.AddRange(chongBo);
        chongBo.Clear();
        chongBo.Add(laTrenCung);
        Tron(chongRut);
    }

    public int SoLa => chongRut.Count;
}