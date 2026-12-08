using System;
using System.Collections.Generic;

internal readonly struct BaiTay
{
    // Chất theo thứ tự Tiến Lên: bích, chuồn, rô, cơ.
    public int So { get; }
    public int Chat { get; }
    public int Id => (So - 2) * 4 + Chat;
    public int ThuTuTienLen => So == 2 ? 52 + Chat : Id;
    public bool MauDo => Chat >= 2;
    public string KyHieuChat => "♠♣♦♥"[Chat].ToString();
    public string KyHieuSo => So <= 10 ? So.ToString() : "JQKA"[So - 11].ToString();

    public BaiTay(int so, int chat)
    {
        So = so;
        Chat = chat;
    }

    public static List<BaiTay> XaoBoBai(Random ngauNhien)
    {
        var bai = new List<BaiTay>(52);
        for (int so = 2; so <= 14; so++)
            for (int chat = 0; chat < 4; chat++)
                bai.Add(new BaiTay(so, chat));

        for (int i = bai.Count - 1; i > 0; i--)
        {
            int j = ngauNhien.Next(i + 1);
            BaiTay tam = bai[i];
            bai[i] = bai[j];
            bai[j] = tam;
        }

        return bai;
    }
}
