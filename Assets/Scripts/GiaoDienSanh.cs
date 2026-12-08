using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GiaoDienBoTroChoi
{
    private static readonly Color VangSang = new Color32(255, 232, 177, 255);
    private static readonly Color Dong = new Color32(155, 104, 60, 255);
    private static readonly Color LopToi = new Color32(12, 5, 25, 212);
    private Sprite gocPoster;
    private Texture2D bongNut;
    private Texture2D moPoster;
    private Texture2D nenSanh;
    private Texture2D anhUno;
    private Texture2D anhPoker;
    private Texture2D anhTienLen;

    private void TaiGiaoDienSanh()
    {
        gocPoster = TaoGocTron(24);
        nenSanh = Resources.Load<Texture2D>("Sanh/Nen");
        anhUno = Resources.Load<Texture2D>("Sanh/UNO");
        anhPoker = Resources.Load<Texture2D>("Sanh/Poker");
        anhTienLen = Resources.Load<Texture2D>("Sanh/TienLen");
        bongNut = TaoDaiTrongSuat(0, 0, 12, 90, 70);
        moPoster = TaoDaiTrongSuat(245, 221, 90, 0, 0);
    }

    private void DatNenSanh()
    {
        Image nen = VeNen(canvas, "Nền sân khấu", 0, 0, 0, 0, Nen);
        GianDay(nen.rectTransform);
        if (nenSanh != null)
            PhuAnh(nen.transform, "Ánh đèn tím", nenSanh);
    }

    private void VeLuaChonTro()
    {
        VeBang(manHinh, "Vạch ánh kim trái", -430, 328, 222, 2, Dong);
        VeBang(manHinh, "Vạch ánh kim phải", 430, 328, 222, 2, Dong);
        GhiKimLoai(manHinh, "BỘ TRÒ CHƠI BÀI", 0, 330, 710, 97, 68, VangSang);
        Ghi(manHinh, "Chơi offline với 1–3 bot", 0, 254, 600, 50, 25, ChuPhu, true);

        VePoster(-400, "UNO", "Ghép màu và số", Do, anhUno, () => VeThietLapBan("UNO", Do, BatDauUno));
        VePoster(0, "Poker", "Texas Hold’em Limit", Vang, anhPoker, () => VeThietLapBan("Poker", Vang, BatDauPoker));
        VePoster(400, "Tiến Lên", "Luật miền Nam", Xanh, anhTienLen,
            () => VeThietLapBan("Tiến Lên", Xanh, BatDauTienLen));
    }

    private void VePoster(int x, string ten, string moTa, Color mau, Texture2D hoaTiet, Action vaoBan)
    {
        const int rong = 364;
        const int cao = 519;
        const int y = -46;
        VeBang(manHinh, "Bóng poster", x, y - 8, rong + 12, cao + 12, Nen, gocPoster);
        Image vien = VeBang(manHinh, "Chơi " + ten, x, y, rong, cao, VangSang, gocPoster);
        Button chon = NutTrenAnh(vien, vaoBan);
        VeBang(vien.transform, "Viền màu", 0, 0, rong - 5, cao - 5, mau, gocPoster);

        Image mat = VeBang(vien.transform, "Khung tranh", 0, 0, rong - 11, cao - 11, Bang, gocPoster);
        if (hoaTiet != null)
        {
            mat.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            PhuAnh(mat.transform, "Tranh " + ten, hoaTiet);
            RawImage bong = AnhTho(mat.transform, "Nền dưới tiêu đề", 0, -129, rong, 258, moPoster);
            bong.color = new Color32(13, 6, 22, 255);
        }
        else
        {
            if (ten == "UNO")
            {
                LaUno(mat.transform, new LaBai(MauBai.Do, LoaiBai.So, 7), -46, 82, 111, 155);
                LaUno(mat.transform, new LaBai(MauBai.XanhDuong, LoaiBai.DaoChieu), 46, 67, 111, 155);
            }
            else
            {
                La(mat.transform, new BaiTay(ten == "Poker" ? 14 : 3, 0), -42, 80, 106, 148, 14);
                La(mat.transform, new BaiTay(ten == "Poker" ? 13 : 4, 3), 42, 76, 106, 148, -14);
            }
        }

        GhiKimLoai(vien.transform, ten, 0, -112, 326, 82, 58, VangSang);
        Ghi(vien.transform, moTa, 0, -162, 320, 36, 21, Chu, true);
        VeBang(vien.transform, "Viền nút chơi", 0, -208, 236, 54, VangSang);
        Image nut = VeBang(vien.transform, "Mặt nút chơi", 0, -208, 230, 48, mau);
        chon.targetGraphic = nut;
        ThemDoBong(nut.transform, 230, 48);
        Ghi(nut.transform, "Chơi ngay  ›", 0, 0, 207, 47, 23, Muc, true);
    }

    private void GhiKimLoai(Transform cha, string nhan, float x, float y, int w, int h, int co, Color mau)
    {
        Text chu = Ghi(cha, nhan, x, y, w, h, co, mau, true);
        Shadow bong = chu.gameObject.AddComponent<Shadow>();
        bong.effectDistance = new Vector2(1, -3);
        bong.effectColor = new Color32(26, 7, 32, 255);
    }

    private void ThemDoBong(Transform cha, int w, int h)
    {
        if (w <= 14 || h <= 14) return;
        AnhTho(cha, "Ánh bóng", 0, 0, w - 14, h - 10, bongNut);
    }

    private static void PhuAnh(Transform cha, string ten, Texture2D texture)
    {
        RawImage anh = AnhTho(cha, ten, 0, 0, 0, 0, texture);
        AspectRatioFitter tiLe = anh.gameObject.AddComponent<AspectRatioFitter>();
        tiLe.aspectRatio = (float)texture.width / texture.height;
        tiLe.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }

    private static RawImage AnhTho(Transform cha, string ten, float x, float y, int w, int h, Texture2D texture)
    {
        RawImage anh = TaoO(cha, ten, x, y, w, h).gameObject.AddComponent<RawImage>();
        anh.texture = texture;
        anh.raycastTarget = false;
        return anh;
    }

    private static void GianDay(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Texture2D TaoDaiTrongSuat(params byte[] alpha)
    {
        var texture = new Texture2D(1, alpha.Length, TextureFormat.RGBA32, false);
        var diem = new Color32[alpha.Length];
        for (int i = 0; i < alpha.Length; i++)
            diem[i] = new Color32(255, 255, 255, alpha[i]);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(diem);
        texture.Apply(false, true);
        return texture;
    }
}
