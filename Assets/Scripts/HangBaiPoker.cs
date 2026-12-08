using System.Collections.Generic;

internal static class HangBaiPoker
{
    private static readonly string[] tenHang =
    {
        "Mậu thầu", "Một đôi", "Hai đôi", "Sám", "Sảnh", "Thùng",
        "Cù lũ", "Tứ quý", "Thùng phá sảnh"
    };

    public static string Ten(int diem) => tenHang[diem >> 20];

    public static int TotNhat(IReadOnlyList<BaiTay> bai)
    {
        int totNhat = 0;
        for (int a = 0; a < bai.Count - 4; a++)
            for (int b = a + 1; b < bai.Count - 3; b++)
                for (int c = b + 1; c < bai.Count - 2; c++)
                    for (int d = c + 1; d < bai.Count - 1; d++)
                        for (int e = d + 1; e < bai.Count; e++)
                        {
                            int diem = ChamNamLa(bai[a], bai[b], bai[c], bai[d], bai[e]);
                            if (diem > totNhat) totNhat = diem;
                        }

        return totNhat;
    }

    private static int ChamNamLa(BaiTay a, BaiTay b, BaiTay c, BaiTay d, BaiTay e)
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

        if (thung && sanh > 0) return Diem(8, sanh);
        if (bon > 0) return Diem(7, bon, le[0]);
        if (ba > 0 && doiCao > 0) return Diem(6, ba, doiCao);
        if (thung) return Diem(5, le[0], le[1], le[2], le[3], le[4]);
        if (sanh > 0) return Diem(4, sanh);
        if (ba > 0) return Diem(3, ba, le[0], le[1]);
        if (doiThap > 0) return Diem(2, doiCao, doiThap, le[0]);
        if (doiCao > 0) return Diem(1, doiCao, le[0], le[1], le[2]);
        return Diem(0, le[0], le[1], le[2], le[3], le[4]);
    }

    // Mỗi nhóm bốn bit giữ một hạng lá, từ lá quyết định đến kicker thấp nhất.
    private static int Diem(int hang, int a, int b = 0, int c = 0, int d = 0, int e = 0)
    {
        return (hang << 20) | (a << 16) | (b << 12) | (c << 8) | (d << 4) | e;
    }
}
