using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MauSac;

public sealed class BoVeGiaoDien
{
    private readonly Font font;
    private readonly Sprite gocTron;
    private readonly Sprite gocBan;
    private readonly Texture2D bongNut;
    private readonly Dictionary<string, Sprite> hinhUno = new Dictionary<string, Sprite>();

    public Sprite GocPoster { get; }
    public Texture2D MoPoster { get; }

    public BoVeGiaoDien(Font font)
    {
        this.font = font;
        gocTron = TaoGocTron(13);
        gocBan = TaoGocTron(44);
        GocPoster = TaoGocTron(24);
        bongNut = TaoDaiTrongSuat(0, 0, 12, 90, 70);
        MoPoster = TaoDaiTrongSuat(245, 221, 90, 0, 0);
    }

    public Image VeBang(Transform cha, string ten, float x, float y, int w, int h, Color mau, Sprite goc = null)
    {
        Image anh = VeNen(cha, ten, x, y, w, h, mau);
        anh.sprite = goc ?? gocTron;
        anh.type = Image.Type.Sliced;
        return anh;
    }

    public Text Ghi(Transform cha, string noiDung, float x, float y, float w, float h, int co, Color mau,
        bool dam = false, TextAnchor can = TextAnchor.MiddleCenter)
    {
        Text chu = TaoO(cha, noiDung, x, y, w, h).gameObject.AddComponent<Text>();
        chu.text = noiDung;
        chu.font = font;
        chu.fontSize = co;
        chu.fontStyle = dam ? FontStyle.Bold : FontStyle.Normal;
        chu.alignment = can;
        chu.color = mau;
        chu.raycastTarget = false;
        chu.supportRichText = false;
        chu.resizeTextForBestFit = true;
        chu.resizeTextMinSize = co * 3 / 4;
        chu.resizeTextMaxSize = co;
        return chu;
    }

    public void GhiKimLoai(Transform cha, string nhan, float x, float y, int w, int h, int co, Color mau)
    {
        Text chu = Ghi(cha, nhan, x, y, w, h, co, mau, true);
        Shadow bong = chu.gameObject.AddComponent<Shadow>();
        bong.effectDistance = new Vector2(1, -3);
        bong.effectColor = new Color32(26, 7, 32, 255);
    }

    public void ThemDoBong(Transform cha, int w, int h)
    {
        if (w <= 14 || h <= 14) return;
        AnhTho(cha, "Ánh bóng", 0, 0, w - 14, h - 10, bongNut);
    }

    public void Nut(Transform cha, string nhan, float x, float y, int w, int h, Color mau, Action bam,
        bool bat = true, Color? mauChu = null)
    {
        Image anh = VeBang(cha, nhan, x, y, w, h, bat ? mau : Bang);
        Button nut = NutTrenAnh(anh, bam);
        nut.interactable = bat;
        if (bat) ThemDoBong(anh.transform, w, h);
        Ghi(anh.transform, nhan, 0, 0, w - 12, h, 24, bat ? mauChu ?? Muc : ChuPhu, true);
    }

    public Image VeLaTay(Transform cha, LaBaiTay bai, float x, float y, int w, int h, int goc = 0, Color? mauGiay = null)
    {
        Image anh = VeBang(cha, "Lá bài", x, y, w, h, mauGiay ?? Giay);
        anh.rectTransform.localRotation = Quaternion.Euler(0, 0, goc);
        Color mauChu = bai.MauDo ? MucDo : Muc;
        Ghi(anh.transform, bai.KyHieuSo, -w * 0.22f, h * 0.25f, w * 0.5f, h * 0.45f, w / 3, mauChu, true);
        Ghi(anh.transform, bai.KyHieuChat, w * 0.08f, -h * 0.15f, w * 0.83f, h * 0.64f, w / 2, mauChu);
        return anh;
    }

    public Image VeLungBai(Transform cha, float x, float y, int w, int h, int goc = 0)
    {
        Image anh = VeBang(cha, "Lá bài", x, y, w, h, LungBai);
        anh.rectTransform.localRotation = Quaternion.Euler(0, 0, goc);
        Ghi(anh.transform, "♦", 0, 0, w, h, w / 2, ChuPhu);
        return anh;
    }

    public void DayBai(Transform cha, IReadOnlyList<LaBaiTay> bai, float x, float y, int w, int h, int buoc)
    {
        for (int i = 0; i < bai.Count; i++)
            VeLaTay(cha, bai[i], x + (i - (bai.Count - 1) * 0.5f) * buoc, y, w, h);
    }

    public Image VeLaUno(Transform cha, LaBaiUno la, float x, float y, int w, int h)
    {
        string nhan = la.Loai == LoaiBai.So ? la.GiaTri.ToString() : la.Loai.ToString();
        Color mauDuPhong = la.Mau != MauBai.DaNang ? MauUno[(int)la.Mau] : Bang;
        return VeLaUnoChung(cha, la.Mau + "_" + nhan, x, y, w, h, mauDuPhong, nhan);
    }

    public Image VeLungUno(Transform cha, float x, float y, int w, int h)
        => VeLaUnoChung(cha, "Lung", x, y, w, h, Bang, "UNO");

    private Image VeLaUnoChung(Transform cha, string ten, float x, float y, int w, int h, Color mauDuPhong, string nhan)
    {
        if (!hinhUno.TryGetValue(ten, out Sprite hinh))
        {
            hinh = Resources.Load<Sprite>("Cards/" + ten);
            hinhUno.Add(ten, hinh);
        }

        Image anh = VeNen(cha, ten, x, y, w, h, Color.white);
        if (hinh != null)
        {
            anh.sprite = hinh;
            anh.preserveAspect = true;
        }
        else
        {
            anh.color = mauDuPhong;
            Ghi(anh.transform, nhan, 0, 0, w, h, 19, Chu, true);
        }
        return anh;
    }

    public void VeDauBan(Transform manHinh, string ten, string moTa, Color nhan, Action quayVeSanh)
    {
        Nut(manHinh, "‹  Chọn trò", -575, 369, 194, 55, ChuPhu, quayVeSanh);
        GhiKimLoai(manHinh, ten, 0, 383, 800, 67, 46, nhan);
        Ghi(manHinh, moTa, 0, 332, 800, 34, 20, ChuPhu);
    }

    public Transform VeMatBan(Transform manHinh)
    {
        VeBang(manHinh, "Viền bóng bàn", 0, 42, 785, 388, Nen, gocBan);
        VeBang(manHinh, "Viền ngoài bàn", 0, 47, 780, 383, Dong, gocBan);
        VeBang(manHinh, "Viền bàn", 0, 47, 774, 377, VienBan, gocBan);
        Image mat = VeBang(manHinh, "Mặt bàn", 0, 47, 752, 355, NenBan, gocBan);
        VeBang(mat.transform, "Đường chỉ mặt bàn", 0, 0, 720, 323, OTrongBan, gocBan);
        VeBang(mat.transform, "Nỉ bàn", 0, 0, 718, 321, NenBan, gocBan);
        return mat.transform;
    }

    public static Button NutTrenAnh(Image anh, Action bam)
    {
        anh.raycastTarget = true;
        Button nut = anh.gameObject.AddComponent<Button>();
        nut.targetGraphic = anh;
        nut.onClick.AddListener(() => bam());
        return nut;
    }

    public static Image VeNen(Transform cha, string ten, float x, float y, int w, int h, Color mau)
    {
        Image anh = TaoO(cha, ten, x, y, w, h).gameObject.AddComponent<Image>();
        anh.color = mau;
        anh.raycastTarget = false;
        return anh;
    }

    public static RawImage AnhTho(Transform cha, string ten, float x, float y, int w, int h, Texture2D texture)
    {
        RawImage anh = TaoO(cha, ten, x, y, w, h).gameObject.AddComponent<RawImage>();
        anh.texture = texture;
        anh.raycastTarget = false;
        return anh;
    }

    public static void PhuAnh(Transform cha, string ten, Texture2D texture)
    {
        RawImage anh = AnhTho(cha, ten, 0, 0, 0, 0, texture);
        AspectRatioFitter tiLe = anh.gameObject.AddComponent<AspectRatioFitter>();
        tiLe.aspectRatio = (float)texture.width / texture.height;
        tiLe.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }

    public static void GianDay(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public static RectTransform TaoO(Transform cha, string ten, float x, float y, float w, float h)
    {
        var go = new GameObject(ten, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(cha, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    private static Sprite TaoGocTron(int banKinh)
    {
        int canh = banKinh * 2 + 3;
        var texture = new Texture2D(canh, canh, TextureFormat.RGBA32, false);
        var diem = new Color32[canh * canh];
        for (int y = 0; y < canh; y++)
            for (int x = 0; x < canh; x++)
            {
                float dx = Math.Max(0, Math.Abs(x - (canh - 1) / 2f) - 1);
                float dy = Math.Max(0, Math.Abs(y - (canh - 1) / 2f) - 1);
                byte alpha = (byte)(255 * Mathf.Clamp01(banKinh + 0.5f - Mathf.Sqrt(dx * dx + dy * dy)));
                diem[y * canh + x] = new Color32(255, 255, 255, alpha);
            }
        texture.SetPixels32(diem);
        texture.Apply(false, true);
        var vien = new Vector4(banKinh, banKinh, banKinh, banKinh);
        return Sprite.Create(texture, new Rect(0, 0, canh, canh), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, vien);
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
