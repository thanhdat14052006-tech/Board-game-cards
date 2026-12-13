using System.Collections.Generic;
using UnityEngine;

public sealed class CauHinhBan
{
    private static readonly string[] tenBot = { "Bot An", "Bot Bình", "Bot Chi" };

    private int soBot = 3;
    private string tenNguoiChoi = "Bạn";

    public static int SoBotToiDa => tenBot.Length;

    public string TenNguoiChoi
    {
        get => tenNguoiChoi;
        set => tenNguoiChoi = value ?? "";
    }

    public int SoBot
    {
        get => soBot;
        set => soBot = Mathf.Clamp(value, 1, tenBot.Length);
    }

    public int SoGhe => soBot + 1;

    public IReadOnlyList<NguoiChoi> TaoNguoiChoi(string tenDangNhap)
    {
        string ten = tenDangNhap.Trim();
        var nguoiChoi = new List<NguoiChoi> { new NguoiThat(ten.Length > 0 ? ten : "Bạn") };
        for (int i = 0; i < soBot; i++) nguoiChoi.Add(new MayChoi(tenBot[i]));
        return nguoiChoi;
    }
}
