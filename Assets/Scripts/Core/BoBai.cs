using System;
using System.Collections.Generic;

public abstract class BoBai<TBai> where TBai : Bai
{
    
    private static readonly Random ngauNhienChung = new Random();

    private readonly Random ngauNhien;
    private readonly List<TBai> chongRut;     

    protected BoBai(IEnumerable<TBai> cacLa, Random ngauNhien)
    {
        this.ngauNhien = ngauNhien ?? ngauNhienChung;
        chongRut = new List<TBai>(cacLa);
        Tron(chongRut);
    }

    public int SoLa => chongRut.Count;

    public virtual TBai Rut()
    {
        if (chongRut.Count == 0) return null;
        TBai la = chongRut[chongRut.Count - 1];
        chongRut.RemoveAt(chongRut.Count - 1);
        return la;
    }

    public List<TBai> RutNhieu(int soLa)
    {
        var ketQua = new List<TBai>(soLa);
        for (int i = 0; i < soLa; i++) ketQua.Add(Rut());
        return ketQua;
    }

    protected void NapThem(IEnumerable<TBai> cacLa)
    {
        chongRut.AddRange(cacLa);
        Tron(chongRut);
    }

    // Thuật toán Fisher-Yates
    private void Tron(List<TBai> danhSach)
    {
        for (int i = danhSach.Count - 1; i > 0; i--)
        {
            int j = ngauNhien.Next(i + 1);
            (danhSach[i], danhSach[j]) = (danhSach[j], danhSach[i]);
        }
    }
}
