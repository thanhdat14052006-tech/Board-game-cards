using System;
using System.Collections.Generic;

public enum HangPoker { MauThau, MotDoi, HaiDoi, Sam, Sanh, Thung, CuLu, TuQuy, ThungPhaSanh }

public readonly struct DiemPoker : IComparable<DiemPoker>, IEquatable<DiemPoker>
{
    private static readonly string[] tenHang =
    {
        "Mậu thầu", "Một đôi", "Hai đôi", "Sám", "Sảnh", "Thùng",
        "Cù lũ", "Tứ quý", "Thùng phá sảnh"
    };

    private readonly int giaTri;

    private DiemPoker(int giaTri)
    {
        this.giaTri = giaTri;
    }

    public HangPoker Hang => (HangPoker)(giaTri >> 20);
    public string TenHang => tenHang[giaTri >> 20];

    public int CompareTo(DiemPoker khac) => giaTri.CompareTo(khac.giaTri);
    public bool Equals(DiemPoker khac) => giaTri == khac.giaTri;
    public override bool Equals(object obj) => obj is DiemPoker d && Equals(d);
    public override int GetHashCode() => giaTri;
    public static bool operator ==(DiemPoker a, DiemPoker b) => a.giaTri == b.giaTri;
    public static bool operator !=(DiemPoker a, DiemPoker b) => a.giaTri != b.giaTri;
    public static bool operator >(DiemPoker a, DiemPoker b) => a.giaTri > b.giaTri;
    public static bool operator <(DiemPoker a, DiemPoker b) => a.giaTri < b.giaTri;
    public static bool operator >=(DiemPoker a, DiemPoker b) => a.giaTri >= b.giaTri;
    public static bool operator <=(DiemPoker a, DiemPoker b) => a.giaTri <= b.giaTri;

    public static DiemPoker TotNhat(IReadOnlyList<LaBaiTay> bai)
    {
        DiemPoker totNhat = default;
        for (int a = 0; a < bai.Count - 4; a++)
            for (int b = a + 1; b < bai.Count - 3; b++)
                for (int c = b + 1; c < bai.Count - 2; c++)
                    for (int d = c + 1; d < bai.Count - 1; d++)
                        for (int e = d + 1; e < bai.Count; e++)
                        {
                            DiemPoker diem = ChamNamLa(bai[a], bai[b], bai[c], bai[d], bai[e]);
                            if (diem > totNhat) totNhat = diem;
                        }

        return totNhat;
    }

    private static DiemPoker ChamNamLa(LaBaiTay a, LaBaiTay b, LaBaiTay c, LaBaiTay d, LaBaiTay e)
    {
        var dem = new int[15];
        dem[a.So]++;
        dem[b.So]++;
        dem[c.So]++;
        dem[d.So]++;
        dem[e.So]++;

        bool thung = a.Chat == b.Chat && a.Chat == c.Chat && a.Chat == d.Chat && a.Chat == e.Chat;
        int sanh = 0;
        for (int so = 14; so >= 6; so--)
            if (dem[so] * dem[so - 1] * dem[so - 2] * dem[so - 3] * dem[so - 4] != 0)
            {
                sanh = so;
                break;
            }
        if (sanh == 0 && dem[14] * dem[5] * dem[4] * dem[3] * dem[2] != 0)
            sanh = 5;

        int bon = 0, ba = 0, doiCao = 0, doiThap = 0;
        var le = new List<int>(5);
        for (int so = 14; so >= 2; so--)
        {
            switch (dem[so])
            {
                case 4: bon = so; break;
                case 3: ba = so; break;
                case 2:
                    if (doiCao == 0) doiCao = so;
                    else doiThap = so;
                    break;
                case 1: le.Add(so); break;
            }
        }

        if (thung && sanh > 0) return Tao(HangPoker.ThungPhaSanh, sanh);
        if (bon > 0) return Tao(HangPoker.TuQuy, bon, le[0]);
        if (ba > 0 && doiCao > 0) return Tao(HangPoker.CuLu, ba, doiCao);
        if (thung) return Tao(HangPoker.Thung, le[0], le[1], le[2], le[3], le[4]);
        if (sanh > 0) return Tao(HangPoker.Sanh, sanh);
        if (ba > 0) return Tao(HangPoker.Sam, ba, le[0], le[1]);
        if (doiThap > 0) return Tao(HangPoker.HaiDoi, doiCao, doiThap, le[0]);
        if (doiCao > 0) return Tao(HangPoker.MotDoi, doiCao, le[0], le[1], le[2]);
        return Tao(HangPoker.MauThau, le[0], le[1], le[2], le[3], le[4]);
    }

    private static DiemPoker Tao(HangPoker hang, int a, int b = 0, int c = 0, int d = 0, int e = 0)
    {
        return new DiemPoker(((int)hang << 20) | (a << 16) | (b << 12) | (c << 8) | (d << 4) | e);
    }
}
