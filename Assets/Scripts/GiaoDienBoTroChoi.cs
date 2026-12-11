using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GiaoDienBoTroChoi : MonoBehaviour
{
    private static readonly Color Nen = new Color32(12, 5, 25, 255);
    private static readonly Color Bang = new Color32(34, 18, 53, 255);
    private static readonly Color NenBan = new Color32(18, 63, 53, 255);
    private static readonly Color VienBan = new Color32(119, 71, 44, 255);
    private static readonly Color OTrongBan = new Color32(32, 82, 68, 255);
    private static readonly Color Chu = new Color32(240, 244, 239, 255);
    private static readonly Color ChuPhu = new Color32(212, 193, 229, 255);
    private static readonly Color Vang = new Color32(245, 196, 112, 255);
    private static readonly Color Do = new Color32(224, 104, 109, 255);
    private static readonly Color Xanh = new Color32(133, 211, 177, 255);
    private static readonly Color Giay = new Color32(249, 246, 234, 255);
    private static readonly Color LungBai = new Color32(52, 86, 104, 255);
    private static readonly Color Muc = new Color32(27, 40, 45, 255);
    private static readonly Color MucDo = new Color32(167, 46, 64, 255);

    private readonly System.Random ngauNhien = new System.Random();
    private readonly HashSet<int> baiChon = new HashSet<int>();
    private Transform canvas;
    private Transform manHinh;
    private Font font;
    private Sprite gocTron;
    private Sprite gocBan;
    private static readonly string[] tenBot = { "Bot An", "Bot Bình", "Bot Chi" };
    private string tenChoiVoiMay = "Bạn";
    private string[] tenGhe;
    private int soBot = 3;
    private VanPoker poker;
    private VanTienLen tienLen;
    private Coroutine luotBot;

    public void KhoiTao(float doTreBot, float doTreHoUno, float amLuong, AudioClip nhacNen = null, float amLuongNhacNen = 0.4f)
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        KhoiTaoAmThanhUno(doTreBot, doTreHoUno, amLuong);
        KhoiTaoNhacNen(nhacNen, amLuongNhacNen);
        gocTron = TaoGocTron(13);
        gocBan = TaoGocTron(44);
        TaiGiaoDienSanh();

        var go = new GameObject("Canvas bộ trò chơi", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        canvas = go.transform;
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1440, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        DatNenSanh();
        VeSanh();
    }

    private void VeSanh()
    {
        DungBot();
        uno = null;
        amThanhUno.Stop();
        poker = null;
        tienLen = null;
        baiChon.Clear();
        ManHinhMoi("Sảnh", false);
        VeLuaChonTro();
    }

    private void VeThietLapBan(string tro, Color mau, Action batDau)
    {
        ManHinhMoi("Thiết lập bàn " + tro);
        DauBan(tro, "Chơi với bot", mau);
        VeBang(manHinh, "Viền thiết lập", 0, -10, 746, 444, Dong, gocPoster);
        Transform bang = VeBang(manHinh, "Thiết lập", 0, -10, 740, 438, Bang, gocPoster).transform;
        Ghi(bang, "Tên của bạn", -224, 136, 158, 54, 23, Chu, true, TextAnchor.MiddleLeft);
        Image anh = VeBang(bang, "Ô tên", 77, 136, 460, 55, Nen);
        anh.raycastTarget = true;
        InputField input = anh.gameObject.AddComponent<InputField>();
        input.targetGraphic = anh;
        input.textComponent = Ghi(anh.transform, "", 0, 0, 418, 53, 24, Chu, false, TextAnchor.MiddleLeft);
        input.textComponent.resizeTextForBestFit = false;
        input.characterLimit = 20;
        input.SetTextWithoutNotify(tenChoiVoiMay);
        input.onValueChanged.AddListener(giaTri => tenChoiVoiMay = giaTri);

        Ghi(bang, "Số bot", 0, 52, 600, 42, 23, Chu, true);
        for (int i = 1; i <= tenBot.Length; i++)
        {
            int soChon = i;
            bool dangChon = soChon == soBot;
            Nut(bang, soChon + " bot", (soChon - 2) * 200, -6, 180, 54, dangChon ? mau : Nen,
                () => { soBot = soChon; VeThietLapBan(tro, mau, batDau); }, mauChu: dangChon ? Muc : Chu);
        }
        Ghi(bang, "Bàn " + (soBot + 1) + " người", 0, -72, 600, 46, 25, ChuPhu);

        Nut(bang, "Vào bàn", 0, -151, 310, 62, mau, () =>
        {
            string ten = input.text.Trim();
            tenGhe = new string[soBot + 1];
            tenGhe[0] = ten.Length > 0 ? ten : "Bạn";
            Array.Copy(tenBot, 0, tenGhe, 1, soBot);
            batDau();
        });
    }

    private void BatDauPoker()
    {
        DungBot();
        int nguoiChia = poker == null ? ngauNhien.Next(tenGhe.Length) : poker.GheSau(poker.NguoiChia);
        poker = new VanPoker(ngauNhien, nguoiChia, tenGhe);
        VePoker();
    }

    private void VePoker()
    {
        ManHinhMoi("Poker");
        Transform ban = TaoBan("Poker Texas Hold’em", "Limit · 300 chip ảo mỗi ván", Vang);
        bool ketThuc = poker.KetThuc;
        for (int i = 0; i < poker.SoGhe; i++)
        {
            bool hien = poker.LatBai && !poker.DaBo(i);
            VeGhe(i, poker.Luot == i, poker.NguoiThang.Contains(i), TrangThaiPoker(i), Vang,
                poker.DaBo(i) ? 0 : 2, hien ? poker.BaiRieng(i) : null);
        }

        string[] tenVong = { "Pre-flop", "Flop", "Turn", "River" };
        Ghi(ban, tenVong[poker.Vong] + "  ·  Pot " + poker.Pot + " chip", 0, 112, 690, 52, 30, Vang, true);
        for (int i = 0; i < 5; i++)
        {
            int x = (i - 2) * 98;
            if (i < poker.BaiChung.Count) La(ban, poker.BaiChung[i], x, 16, 85, 112);
            else VeNen(ban, "Ô bài chung", x, 16, 85, 112, OTrongBan);
        }
        string trangThai;
        if (ketThuc)
        {
            string ten = string.Join(", ", poker.NguoiThang.Select(poker.TenGhe));
            trangThai = poker.NguoiThang.Count == 1 ? ten + " thắng " + poker.Pot + " chip"
                : ten + " chia " + poker.Pot + " chip";
            if (poker.LatBai) trangThai += " · " + poker.TenHang(poker.NguoiThang[0]);
        }
        else
        {
            trangThai = "Lượt " + tenGhe[poker.Luot];
        }
        Ghi(ban, trangThai, 0, -93, 700, 68, 27, Chu, true);
        Ghi(ban, poker.HanhDongCuoi, 0, -149, 680, 40, 19, ChuPhu);

        if (ketThuc)
        {
            Nut(manHinh, "Chia ván mới", 0, -337, 268, 63, Vang, BatDauPoker);
            return;
        }

        bool dangDi = poker.Luot == 0;
        if (poker.DaBo(0))
            Ghi(manHinh, tenGhe[0] + " đã bỏ bài", 0, -280, 860, 58, 25, ChuPhu);
        else
            DayBai(manHinh, poker.BaiRieng(0), 0, -279, 72, 97, 84);

        Nut(manHinh, "Bỏ bài", -234, -380, 206, 58, ChuPhu, () => DiPoker(NuocPoker.Bo), dangDi);
        string theo = dangDi && poker.CanTheo > 0 ? "Theo " + poker.CanTheo : "Xem";
        Nut(manHinh, theo, 0, -380, 206, 58, Xanh, () => DiPoker(NuocPoker.Theo), dangDi);
        string to = poker.CanTheo == 0 && poker.CuocVong(0) == 0 ? "Cược " : "Tố thêm ";
        Nut(manHinh, to + poker.MucTo, 234, -380, 206, 58, Vang,
            () => DiPoker(NuocPoker.To), dangDi && poker.CoTheTo);

        HenBot(dangDi, () => { poker.LuotBot(); VePoker(); });
    }

    private void DiPoker(NuocPoker nuoc)
    {
        if (poker.Luot == 0 && poker.HanhDong(nuoc)) VePoker();
    }

    private string TrangThaiPoker(int ghe)
    {
        string vaiTro = ghe == poker.NguoiChia ? "Chia · " : "";
        if (ghe == poker.NguoiCuocNho) vaiTro += "Mù nhỏ · ";
        else if (ghe == poker.NguoiCuocLon) vaiTro += "Mù lớn · ";
        if (poker.DaBo(ghe)) return "Đã bỏ · " + poker.Chip(ghe) + " chip";
        if (poker.LatBai) return poker.TenHang(ghe) + " · " + poker.Chip(ghe) + " chip";
        if (!poker.KetThuc && poker.CuocVong(ghe) > 0)
            return vaiTro + poker.Chip(ghe) + " chip · Cược " + poker.CuocVong(ghe);
        return vaiTro + poker.Chip(ghe) + " chip";
    }

    private void BatDauTienLen()
    {
        DungBot();
        int nguoiThangTruoc = tienLen?.NguoiThang ?? -1;
        tienLen = new VanTienLen(ngauNhien, nguoiThangTruoc, tenGhe);
        baiChon.Clear();
        VeTienLen();
    }

    private void VeTienLen()
    {
        ManHinhMoi("Tiến Lên");
        Transform ban = TaoBan("Tiến Lên miền Nam", "Ai đánh hết bài trước sẽ thắng", Xanh);
        for (int i = 0; i < tienLen.SoGhe; i++)
        {
            int dem = tienLen.BaiTrenTay(i).Count;
            string trangThai = dem + " lá" + (tienLen.DaBoVong(i) ? " · Đã bỏ vòng" : "");
            VeGhe(i, !tienLen.KetThuc && tienLen.Luot == i, tienLen.NguoiThang == i, trangThai, Xanh, dem);
        }

        string luot = tienLen.KetThuc ? tenGhe[tienLen.NguoiThang] + " thắng ván!"
            : "Lượt " + tenGhe[tienLen.Luot];
        Ghi(ban, luot, 0, 113, 700, 55, 32, Xanh, true);
        if (tienLen.BaiTrenBan.Count > 0)
        {
            int w = tienLen.BaiTrenBan.Count > 8 ? 46 : 65;
            DayBai(ban, tienLen.BaiTrenBan, 0, 9, w, w * 4 / 3, w + 6);
        }
        else
        {
            Ghi(ban, tienLen.CanBaBich ? "Nước đầu phải có 3♠" : "Có thể mở bằng bất kỳ bộ hợp lệ nào",
                0, 15, 675, 65, 26, Chu);
        }
        Ghi(ban, tienLen.HanhDongCuoi, 0, -132, 700, 52, 24, ChuPhu);

        if (tienLen.KetThuc)
        {
            Nut(manHinh, "Chơi ván mới", 0, -337, 286, 60, Xanh, BatDauTienLen);
            return;
        }

        IReadOnlyList<BaiTay> tay = tienLen.BaiTrenTay(0);
        BaiTay[] chon = tay.Where(la => baiChon.Contains(la.Id)).ToArray();
        BoTienLen bo = BoTienLen.NhanDien(chon);
        bool dangDi = tienLen.Luot == 0;
        bool danhDuoc = dangDi && tienLen.CoTheDanh(bo);
        string goiY = tenGhe[0] + " · " + tay.Count + " lá";
        if (dangDi)
        {
            if (chon.Length == 0) goiY += "  |  Bấm vào các lá muốn đánh";
            else if (bo == null) goiY += "  |  Bộ bài chưa hợp lệ";
            else if (!danhDuoc) goiY += tienLen.CanBaBich ? "  |  Hãy chọn bộ có 3♠" : "  |  Bộ này chưa chặn được";
            else goiY += "  |  Đã chọn " + bo.Ten.ToLowerInvariant();
        }
        Ghi(manHinh, goiY, 0, -223, 1190, 40, 21, Chu);

        for (int i = 0; i < tay.Count; i++)
        {
            BaiTay la = tay[i];
            bool daChon = baiChon.Contains(la.Id);
            float x = (i - (tay.Count - 1) * 0.5f) * 81;
            Image anh = La(manHinh, la, x, daChon ? -279 : -298, 74, 99, 0, daChon ? Vang : Giay);
            if (dangDi) NutTrenAnh(anh, () =>
            {
                if (!baiChon.Add(la.Id)) baiChon.Remove(la.Id);
                VeTienLen();
            });
        }

        Nut(manHinh, "Bỏ chọn", -234, -380, 206, 58, ChuPhu, () => { baiChon.Clear(); VeTienLen(); }, dangDi && chon.Length > 0);
        Nut(manHinh, "Bỏ lượt", 0, -380, 206, 58, ChuPhu, () => DiTienLen(tienLen.BoLuot), dangDi && tienLen.CoTheBoLuot);
        Nut(manHinh, "Đánh bài", 234, -380, 206, 58, Xanh, () => DiTienLen(() => tienLen.Danh(chon)), danhDuoc);

        HenBot(dangDi, () => { tienLen.LuotBot(); VeTienLen(); });
    }

    private void DiTienLen(Func<bool> di)
    {
        if (tienLen.Luot != 0 || !di()) return;
        baiChon.Clear();
        VeTienLen();
    }

    private void HenBot(bool dung, Action di, float doTre = 0.65f)
    {
        if (!dung && luotBot == null) luotBot = StartCoroutine(ChoBot(di, doTre));
    }

    private IEnumerator ChoBot(Action di, float doTre)
    {
        yield return new WaitForSeconds(doTre);
        luotBot = null;
        di();
    }

    private void DungBot()
    {
        if (luotBot == null) return;
        StopCoroutine(luotBot);
        luotBot = null;
    }

    private void ManHinhMoi(string ten, bool toiNen = true)
    {
        if (manHinh != null)
        {
            manHinh.gameObject.SetActive(false);
            Destroy(manHinh.gameObject);
        }
        Image nen = VeNen(canvas, ten, 0, 0, 0, 0, toiNen ? LopToi : Color.clear);
        nen.rectTransform.anchorMin = Vector2.zero;
        nen.rectTransform.anchorMax = Vector2.one;
        nen.rectTransform.offsetMin = Vector2.zero;
        nen.rectTransform.offsetMax = Vector2.zero;
        manHinh = nen.transform;
    }

    private void DauBan(string ten, string moTa, Color nhan)
    {
        Nut(manHinh, "‹  Chọn trò", -575, 369, 194, 55, ChuPhu, VeSanh);
        GhiKimLoai(manHinh, ten, 0, 383, 800, 67, 46, nhan);
        Ghi(manHinh, moTa, 0, 332, 800, 34, 20, ChuPhu);
    }

    private Transform TaoBan(string ten, string moTa, Color nhan)
    {
        DauBan(ten, moTa, nhan);
        VeBang(manHinh, "Viền bóng bàn", 0, 42, 785, 388, Nen, gocBan);
        VeBang(manHinh, "Viền ngoài bàn", 0, 47, 780, 383, Dong, gocBan);
        VeBang(manHinh, "Viền bàn", 0, 47, 774, 377, VienBan, gocBan);
        Image mat = VeBang(manHinh, "Mặt bàn", 0, 47, 752, 355, NenBan, gocBan);
        VeBang(mat.transform, "Đường chỉ mặt bàn", 0, 0, 720, 323, OTrongBan, gocBan);
        VeBang(mat.transform, "Nỉ bàn", 0, 0, 718, 321, NenBan, gocBan);
        return mat.transform;
    }

    private void VeGhe(int ghe, bool dangDi, bool thang, string thongTin, Color mau, int soBai,
        IReadOnlyList<BaiTay> baiLat = null, bool dungLungUno = false)
    {
        bool gheTren = (tenGhe.Length == 2 && ghe == 1) || (tenGhe.Length == 4 && ghe == 2);
        bool gheBen = ghe != 0 && !gheTren;
        int x = gheBen ? (ghe == 1 ? -533 : 533) : 0;
        int y = gheTren ? 273 : ghe == 0 ? -172 : 47;
        int w = gheBen ? 256 : 366;
        int h = gheBen ? 124 : 70;
        string ten = tenGhe[ghe];
        Color trangThai = dangDi || thang ? mau : Dong;
        VeBang(manHinh, ten, x, y, w + 4, h + 4, trangThai);
        Transform bang = VeBang(manHinh, "Ghế " + (ghe + 1), x, y, w, h, Bang).transform;
        int xAvatar = -w / 2 + 34;
        int yAvatar = gheBen ? 26 : 0;
        VeBang(bang, "Ảnh đại diện", xAvatar, yAvatar, 45, 45, dangDi || thang ? mau : NenBan);
        string chuCai = System.Globalization.StringInfo.GetNextTextElement(ten).ToUpperInvariant();
        Ghi(bang, chuCai, xAvatar, yAvatar, 43, 43, 24, dangDi || thang ? Muc : Chu, true);

        int wTen = gheBen ? 167 : 207;
        int xTen = -w / 2 + 65 + wTen / 2;
        Ghi(bang, ten, xTen, yAvatar + 12, wTen, 28, 22, Chu, true, TextAnchor.MiddleLeft);
        Ghi(bang, thongTin, xTen, yAvatar - 15, wTen, 27, 16, ChuPhu, false, TextAnchor.MiddleLeft);

        int xBai = gheBen ? 0 : 128;
        int yBai = gheBen ? -32 : 0;
        if (baiLat != null)
        {
            DayBai(bang, baiLat, xBai, yBai, 27, 36, 31);
        }
        else
        {
            int soLung = Math.Min(soBai, 3);
            for (int i = 0; i < soLung; i++)
            {
                float xLa = xBai + (i - (soLung - 1) * 0.5f) * 13;
                if (dungLungUno) LaUno(bang, null, xLa, yBai, 23, 32);
                else La(bang, null, xLa, yBai, 23, 32);
            }
        }
    }

    private Image VeBang(Transform cha, string ten, float x, float y, int w, int h, Color mau, Sprite goc = null)
    {
        Image anh = VeNen(cha, ten, x, y, w, h, mau);
        anh.sprite = goc ?? gocTron;
        anh.type = Image.Type.Sliced;
        return anh;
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

    private void DayBai(Transform cha, IReadOnlyList<BaiTay> bai, float x, float y, int w, int h, int buoc)
    {
        for (int i = 0; i < bai.Count; i++)
            La(cha, bai[i], x + (i - (bai.Count - 1) * 0.5f) * buoc, y, w, h);
    }

    private Image La(Transform cha, BaiTay? bai, float x, float y, int w, int h, int goc = 0, Color? mauGiay = null)
    {
        Image anh = VeBang(cha, "Lá bài", x, y, w, h, bai.HasValue ? mauGiay ?? Giay : LungBai);
        anh.rectTransform.localRotation = Quaternion.Euler(0, 0, goc);
        if (bai.HasValue)
        {
            BaiTay la = bai.Value;
            Color mauChu = la.MauDo ? MucDo : Muc;
            Ghi(anh.transform, la.KyHieuSo, -w * 0.22f, h * 0.25f, w * 0.5f, h * 0.45f, w / 3, mauChu, true);
            Ghi(anh.transform, la.KyHieuChat, w * 0.08f, -h * 0.15f, w * 0.83f, h * 0.64f, w / 2, mauChu);
        }
        else
        {
            Ghi(anh.transform, "♦", 0, 0, w, h, w / 2, ChuPhu);
        }
        return anh;
    }

    private void Nut(Transform cha, string nhan, float x, float y, int w, int h, Color mau, Action bam, bool bat = true, Color? mauChu = null)
    {
        Image anh = VeBang(cha, nhan, x, y, w, h, bat ? mau : Bang);
        Button nut = NutTrenAnh(anh, bam);
        nut.interactable = bat;
        if (bat) ThemDoBong(anh.transform, w, h);
        Ghi(anh.transform, nhan, 0, 0, w - 12, h, 24, bat ? mauChu ?? Muc : ChuPhu, true);
    }

    private static Button NutTrenAnh(Image anh, Action bam)
    {
        anh.raycastTarget = true;
        Button nut = anh.gameObject.AddComponent<Button>();
        nut.targetGraphic = anh;
        nut.onClick.AddListener(() => bam());
        return nut;
    }

    private static Image VeNen(Transform cha, string ten, float x, float y, int w, int h, Color mau)
    {
        Image anh = TaoO(cha, ten, x, y, w, h).gameObject.AddComponent<Image>();
        anh.color = mau;
        anh.raycastTarget = false;
        return anh;
    }

    private Text Ghi(Transform cha, string noiDung, float x, float y, float w, float h, int co, Color mau,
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

    private static RectTransform TaoO(Transform cha, string ten, float x, float y, float w, float h)
    {
        var go = new GameObject(ten, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(cha, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }
}