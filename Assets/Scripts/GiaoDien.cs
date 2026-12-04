using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class GiaoDien : MonoBehaviour
{
    [SerializeField] private int soBot = 3;
    [SerializeField] private float doTreBot = 1.0f;   // giây chờ giữa các lượt của bot
    [SerializeField] private float doTreHoUno = 2.0f; // giây chờ khi bạn còn 1 lá mà chưa hô UNO (kịp bấm nút)
    [SerializeField] [Range(0f, 1f)] private float amLuong = 1.0f;   // âm lượng hiệu ứng

    private QuanLyTroChoi game;
    private Font font;

    private Text chuBot, chuLuot, chuMau, chuLog, chuKetThuc, chuLaTrenCung, chuNutRut, chuSoLaRut;
    private Image anhLaTrenCung;
    private Button nutRut, nutUno;
    private RectTransform vungBai;
    private GridLayoutGroup luoiBai;
    private GameObject bangChonMau, bangKetThuc;

    private LaBai laChoChonMau;      // lá Wild đang chờ người chơi chọn màu
    private Coroutine chayBot;
    private readonly Queue<string> logGanDay = new Queue<string>();

    // Hình lá bài: nạp từ Assets/Resources/Cards/<tên>.png
    private readonly Dictionary<string, Sprite> boNhoHinh = new Dictionary<string, Sprite>();
    private Sprite hinhLung;

    // Âm thanh: nạp từ Assets/Resources/Sounds/<tên>.wav|mp3|ogg
    private AudioSource nguonAmThanh;
    private readonly Dictionary<string, AudioClip> boNhoAm = new Dictionary<string, AudioClip>();
    private Outline vienLaTrenCung;

    void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hinhLung = TaiHinh("Lung");

        nguonAmThanh = gameObject.AddComponent<AudioSource>();
        nguonAmThanh.playOnAwake = false;

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.10f, 0.22f, 0.18f);
        }

        TaoEventSystem();
        TaoGiaoDien();
        BatDauVan();
    }

    // VÁN CHƠI

    void BatDauVan()
    {
        StopAllCoroutines();
        chayBot = null;
        laChoChonMau = null;
        logGanDay.Clear();
        chuLog.text = "";
        bangChonMau.SetActive(false);
        bangKetThuc.SetActive(false);

        var ten = new List<string> { "Ban" };
        int n = Mathf.Clamp(soBot, 1, 5);
        for (int i = 1; i <= n; i++) ten.Add("Bot " + i);

        game = new QuanLyTroChoi(ten);
        game.GhiLog = ThemLog;
        game.ThayDoi = KhiTroChoiThayDoi;
        game.AmThanh = PhatAmThanh;
        game.BatDau();
    }

    void KhiTroChoiThayDoi()
    {
        CapNhat();

        // Đến lượt bot thì chờ một chút rồi cho bot đi
        if (game.NguoiThang == null && !game.LaLuotNguoiThat && chayBot == null)
            chayBot = StartCoroutine(ChayLuotBot());
    }

    IEnumerator ChayLuotBot()
    {
        // Bạn còn 1 lá mà chưa hô UNO thì cho thêm thời gian để kịp bấm nút
        NguoiChoi nguoiThat = game.DanhSachNguoiChoi[0];
        bool canThemGio = nguoiThat.BaiTrenTay.Count == 1 && !nguoiThat.DaHoUno;
        yield return new WaitForSeconds(canThemGio ? doTreHoUno : doTreBot);
        chayBot = null;
        game.LuotBot();   // xong lượt sẽ gọi lại KhiTroChoiThayDoi
    }

    void ThemLog(string s)
    {
        Debug.Log(s);
        logGanDay.Enqueue(s);
        while (logGanDay.Count > 14) logGanDay.Dequeue();
        chuLog.text = string.Join("\n", logGanDay);
    }

    // XỬ LÝ BẤM 

    void KhiClickLa(LaBai la)
    {
        if (!game.CoTheDanh(la)) return;

        if (la.Mau == MauBai.DaNang)
        {
            laChoChonMau = la;            // Wild: hỏi màu trước khi đánh
            bangChonMau.SetActive(true);
            CapNhat();
            return;
        }
        game.NguoiDanh(la, null);
    }

    void KhiChonMau(MauBai mau)
    {
        bangChonMau.SetActive(false);
        LaBai la = laChoChonMau;
        laChoChonMau = null;
        if (la != null) game.NguoiDanh(la, mau);
    }

    // VẼ LẠI GIAO DIỆN

    void CapNhat()
    {
        if (game == null) return;

        NguoiChoi nguoiThat = game.DanhSachNguoiChoi[0];
        bool coThang = game.NguoiThang != null;
        bool luotBan = game.LaLuotNguoiThat && laChoChonMau == null;

        // Thông tin các bot
        string bot = "";
        for (int i = 1; i < game.DanhSachNguoiChoi.Count; i++)
        {
            NguoiChoi b = game.DanhSachNguoiChoi[i];
            string dau = (!coThang && game.ChiSoHienTai == i) ? ">> " : "";
            bot += dau + b.Ten + ": " + b.BaiTrenTay.Count + " la        ";
        }
        chuBot.text = bot;

        // Lá trên cùng và màu hiện tại
        Sprite hinhTren = LayHinh(game.LaTrenCung);
        if (hinhTren != null)
        {
            anhLaTrenCung.sprite = hinhTren;
            anhLaTrenCung.preserveAspect = true;
            anhLaTrenCung.color = Color.white;
            chuLaTrenCung.text = "";
        }
        else
        {
            anhLaTrenCung.sprite = null;
            anhLaTrenCung.color = MauRGB(game.MauHienTai);
            chuLaTrenCung.text = NhanLa(game.LaTrenCung);
            chuLaTrenCung.color = game.MauHienTai == MauBai.Vang ? Color.black : Color.white;
        }
        vienLaTrenCung.effectColor = MauRGB(game.MauHienTai);   // viền = màu đang được chơi (quan trọng với lá Wild)
        chuMau.text = "Mau hien tai: " + TenMau(game.MauHienTai);

        // Lượt của ai
        if (coThang) chuLuot.text = "";
        else if (game.LaLuotNguoiThat)
            chuLuot.text = game.DaRutTrongLuot ? "Ban da rut: danh la vua rut hoac bo luot" : "Luot cua ban";
        else chuLuot.text = "Luot cua " + game.NguoiHienTai.Ten + "...";

        // Nút rút bài
        nutRut.interactable = luotBan;
        Image anhNutRut = nutRut.GetComponent<Image>();
        if (hinhLung != null)
        {
            anhNutRut.sprite = hinhLung;
            anhNutRut.preserveAspect = true;
            anhNutRut.color = luotBan ? Color.white : new Color(0.45f, 0.45f, 0.45f, 1f);
        }
        else
        {
            anhNutRut.color = luotBan ? new Color(0.30f, 0.30f, 0.42f) : new Color(0.15f, 0.15f, 0.2f);
        }
        chuSoLaRut.text = "Rut bai (" + game.SoLaConLai + ")";   // số lá còn lại, nằm phía trên nút
        chuNutRut.text = game.DaRutTrongLuot ? "BO LUOT" : (hinhLung != null ? "" : "RUT BAI");

        // Nút UNO: cam khi hô được, đỏ khi chỉ còn 1 lá mà chưa hô, xám khi chưa cần
        bool coTheHo = game.CoTheHoUno;
        Image anhUno = nutUno.GetComponent<Image>();
        nutUno.interactable = coTheHo;
        if (!coTheHo) anhUno.color = new Color(0.25f, 0.25f, 0.25f);
        else if (nguoiThat.BaiTrenTay.Count == 1) anhUno.color = new Color(0.90f, 0.10f, 0.10f);
        else anhUno.color = new Color(0.95f, 0.50f, 0.10f);

        // Bài trên tay (xóa hết rồi vẽ lại)
        for (int i = vungBai.childCount - 1; i >= 0; i--)
        {
            Transform con = vungBai.GetChild(i);
            con.SetParent(null);
            Destroy(con.gameObject);
        }

        List<LaBai> tay = new List<LaBai>(nguoiThat.BaiTrenTay);
        tay.Sort(SoSanhLa);   // sắp theo màu, loại, giá trị

        bool nhieuBai = tay.Count > 28;
        luoiBai.cellSize = nhieuBai ? new Vector2(90, 130) : new Vector2(120, 170);

        foreach (LaBai la in tay)
        {
            bool danhDuoc = luotBan && game.CoTheDanh(la);
            Color mauNen = danhDuoc ? MauRGB(la.Mau) : Toi(MauRGB(la.Mau), 0.45f);
            Color mauChu = !danhDuoc ? new Color(1, 1, 1, 0.5f) : (la.Mau == MauBai.Vang ? Color.black : Color.white);

            Sprite hinh = LayHinh(la);
            Button nut = TaoNut("La", vungBai, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120, 170),
                                mauNen, hinh == null ? NhanLa(la) : "", nhieuBai ? 32 : 44, mauChu);
            nut.interactable = danhDuoc;

            if (hinh != null)   // có hình thì dùng hình, lá không đánh được thì làm tối
            {
                Image anh = nut.GetComponent<Image>();
                anh.sprite = hinh;
                anh.preserveAspect = true;
                anh.color = danhDuoc ? Color.white : new Color(0.45f, 0.45f, 0.45f, 1f);
            }

            Outline vien = nut.gameObject.AddComponent<Outline>();
            vien.effectColor = danhDuoc ? Color.white : new Color(1, 1, 1, 0.3f);
            vien.effectDistance = new Vector2(3, -3);

            LaBai laNay = la;   // giữ đúng lá cho từng nút
            nut.onClick.AddListener(() => KhiClickLa(laNay));
        }

        // Kết thúc ván
        if (coThang)
        {
            chuKetThuc.text = game.NguoiThang == nguoiThat ? "BAN THANG!" : game.NguoiThang.Ten + " THANG";
            bangKetThuc.SetActive(true);
        }
    }

    // Tên file hình: <Mau>_<GiaTri hoặc Loai>
    Sprite LayHinh(LaBai la)
    {
        string ten = la.Mau + "_" + (la.Loai == LoaiBai.So ? la.GiaTri.ToString() : la.Loai.ToString());
        return TaiHinh(ten);
    }

    Sprite TaiHinh(string ten)
    {
        if (!boNhoHinh.TryGetValue(ten, out Sprite hinh))
        {
            hinh = Resources.Load<Sprite>("Cards/" + ten);
            boNhoHinh[ten] = hinh;   // lưu cả trường hợp null để chỉ báo thiếu hình 1 lần
            if (hinh == null) Debug.LogWarning("Khong thay hinh: Assets/Resources/Cards/" + ten);
        }
        return hinh;
    }

    void PhatAmThanh(HanhDongAmThanh suKien)
    {
        AudioClip clip = TaiAmThanh(suKien.ToString());
        if (clip != null) nguonAmThanh.PlayOneShot(clip, amLuong);
    }

    AudioClip TaiAmThanh(string ten)
    {
        if (!boNhoAm.TryGetValue(ten, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("Sounds/" + ten);
            boNhoAm[ten] = clip;   // lưu cả null để chỉ báo thiếu 1 lần
            if (clip == null) Debug.LogWarning("Khong thay am thanh: Assets/Resources/Sounds/" + ten);
        }
        return clip;
    }

    int SoSanhLa(LaBai a, LaBai b)
    {
        if (a.Mau != b.Mau) return a.Mau.CompareTo(b.Mau);
        if (a.Loai != b.Loai) return a.Loai.CompareTo(b.Loai);
        return a.GiaTri.CompareTo(b.GiaTri);
    }

    string NhanLa(LaBai la)
    {
        switch (la.Loai)
        {
            case LoaiBai.So: return la.GiaTri.ToString();
            case LoaiBai.MatLuot: return "SKIP";
            case LoaiBai.DaoChieu: return "REV";
            case LoaiBai.Rut2: return "+2";
            case LoaiBai.DoiMau: return "WILD";
            default: return "+4";
        }
    }

    string TenMau(MauBai m)
    {
        switch (m)
        {
            case MauBai.Do: return "Do";
            case MauBai.Vang: return "Vang";
            case MauBai.XanhLa: return "Xanh la";
            case MauBai.XanhDuong: return "Xanh duong";
            default: return "Tu do";
        }
    }

    Color MauRGB(MauBai m)
    {
        switch (m)
        {
            case MauBai.Do: return new Color(0.85f, 0.15f, 0.15f);
            case MauBai.Vang: return new Color(0.95f, 0.80f, 0.10f);
            case MauBai.XanhLa: return new Color(0.20f, 0.65f, 0.25f);
            case MauBai.XanhDuong: return new Color(0.15f, 0.35f, 0.85f);
            default: return new Color(0.12f, 0.12f, 0.12f);
        }
    }

    Color Toi(Color c, float heSo)
    {
        return new Color(c.r * heSo, c.g * heSo, c.b * heSo, 1f);
    }

    // DỰNG GIAO DIỆN

    void TaoEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        GameObject go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        var modul = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        modul.AssignDefaultActions();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    void TaoGiaoDien()
    {
        GameObject goCanvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        goCanvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = goCanvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        Transform goc = goCanvas.transform;

        Vector2 giua = new Vector2(0.5f, 0.5f);
        Vector2 tren = new Vector2(0.5f, 1f);
        Vector2 duoi = new Vector2(0.5f, 0f);
        Vector2 phai = new Vector2(1f, 0.5f);

        chuBot = TaoChu("ChuBot", goc, tren, new Vector2(0, -50), new Vector2(1800, 80), 40, TextAnchor.MiddleCenter);
        chuLuot = TaoChu("ChuLuot", goc, giua, new Vector2(0, 330), new Vector2(1300, 70), 44, TextAnchor.MiddleCenter);
        chuMau = TaoChu("ChuMau", goc, giua, new Vector2(0, -60), new Vector2(800, 60), 36, TextAnchor.MiddleCenter);
        chuLog = TaoChu("ChuLog", goc, phai, new Vector2(-300, 80), new Vector2(520, 420), 26, TextAnchor.UpperLeft);

        // Lá trên cùng
        anhLaTrenCung = TaoAnh("LaTrenCung", goc, giua, new Vector2(-120, 100), new Vector2(170, 250), Color.gray);
        vienLaTrenCung = anhLaTrenCung.gameObject.AddComponent<Outline>();
        vienLaTrenCung.effectColor = Color.white;
        vienLaTrenCung.effectDistance = new Vector2(6, -6);
        chuLaTrenCung = TaoChuCon(anhLaTrenCung.rectTransform, 80, TextAnchor.MiddleCenter);

        // Nút rút bài (số lá còn lại hiện ở chữ phía trên để không đè lên hình)
        chuSoLaRut = TaoChu("ChuSoLaRut", goc, giua, new Vector2(120, 250), new Vector2(300, 40), 30, TextAnchor.MiddleCenter);
        nutRut = TaoNut("NutRut", goc, giua, new Vector2(120, 100), new Vector2(170, 250),
                        new Color(0.30f, 0.30f, 0.42f), "RUT BAI", 36, Color.white);
        chuNutRut = nutRut.GetComponentInChildren<Text>();
        Outline vienChu = chuNutRut.gameObject.AddComponent<Outline>();   // viền đen cho chữ dễ đọc trên hình
        vienChu.effectColor = Color.black;
        vienChu.effectDistance = new Vector2(2, -2);
        nutRut.onClick.AddListener(() => game.NguoiRut());

        // Nút hô UNO
        nutUno = TaoNut("NutUno", goc, giua, new Vector2(-420, 100), new Vector2(220, 110),
                        new Color(0.25f, 0.25f, 0.25f), "UNO!", 56, Color.white);
        Outline vienUno = nutUno.GetComponentInChildren<Text>().gameObject.AddComponent<Outline>();
        vienUno.effectColor = Color.black;
        vienUno.effectDistance = new Vector2(2, -2);
        nutUno.onClick.AddListener(() => game.NguoiHoUno());

        // Vùng bài trên tay
        Image anhVung = TaoAnh("BaiTrenTay", goc, duoi, new Vector2(0, 225), new Vector2(1840, 420), new Color(0, 0, 0, 0.25f));
        vungBai = anhVung.rectTransform;
        luoiBai = anhVung.gameObject.AddComponent<GridLayoutGroup>();
        luoiBai.cellSize = new Vector2(120, 170);
        luoiBai.spacing = new Vector2(10, 10);
        luoiBai.padding = new RectOffset(10, 10, 10, 10);
        luoiBai.childAlignment = TextAnchor.MiddleCenter;

        // Bảng chọn màu cho lá Wild
        Image nenMau = TaoAnh("BangChonMau", goc, giua, Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0.8f));
        GianToanManHinh(nenMau.rectTransform);
        bangChonMau = nenMau.gameObject;
        Text tieuDe = TaoChu("TieuDe", bangChonMau.transform, giua, new Vector2(0, 120), new Vector2(800, 100), 60, TextAnchor.MiddleCenter);
        tieuDe.text = "Chon mau";

        string[] nhan = { "DO", "VANG", "XANH LA", "XANH DUONG" };
        MauBai[] cacMau = { MauBai.Do, MauBai.Vang, MauBai.XanhLa, MauBai.XanhDuong };
        for (int i = 0; i < 4; i++)
        {
            MauBai m = cacMau[i];
            Button nut = TaoNut("Mau" + i, bangChonMau.transform, giua, new Vector2(-330 + i * 220, -40), new Vector2(200, 130),
                                MauRGB(m), nhan[i], 32, m == MauBai.Vang ? Color.black : Color.white);
            nut.onClick.AddListener(() => KhiChonMau(m));
        }
        bangChonMau.SetActive(false);

        // Bảng kết thúc ván
        Image nenKetThuc = TaoAnh("BangKetThuc", goc, giua, Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0.8f));
        GianToanManHinh(nenKetThuc.rectTransform);
        bangKetThuc = nenKetThuc.gameObject;
        chuKetThuc = TaoChu("ChuKetThuc", bangKetThuc.transform, giua, new Vector2(0, 80), new Vector2(1400, 200), 100, TextAnchor.MiddleCenter);
        Button nutLai = TaoNut("NutChoiLai", bangKetThuc.transform, giua, new Vector2(0, -120), new Vector2(340, 110),
                               new Color(0.20f, 0.60f, 0.30f), "CHOI LAI", 44, Color.white);
        nutLai.onClick.AddListener(BatDauVan);
        bangKetThuc.SetActive(false);
    }

    // Hàm tiện ích dựng UI

    RectTransform TaoRect(string ten, Transform cha, Vector2 anchor, Vector2 viTri, Vector2 kichThuoc)
    {
        GameObject go = new GameObject(ten, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(cha, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = viTri;
        rt.sizeDelta = kichThuoc;
        return rt;
    }

    void GianToanManHinh(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    Image TaoAnh(string ten, Transform cha, Vector2 anchor, Vector2 viTri, Vector2 kichThuoc, Color mau)
    {
        RectTransform rt = TaoRect(ten, cha, anchor, viTri, kichThuoc);
        Image anh = rt.gameObject.AddComponent<Image>();
        anh.color = mau;
        return anh;
    }

    Text GanChu(GameObject go, int coChu, TextAnchor can)
    {
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = coChu;
        t.alignment = can;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    Text TaoChu(string ten, Transform cha, Vector2 anchor, Vector2 viTri, Vector2 kichThuoc, int coChu, TextAnchor can)
    {
        RectTransform rt = TaoRect(ten, cha, anchor, viTri, kichThuoc);
        return GanChu(rt.gameObject, coChu, can);
    }

    // Chữ nằm trong một Image/Button
    Text TaoChuCon(RectTransform cha, int coChu, TextAnchor can)
    {
        GameObject go = new GameObject("Chu", typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(cha, false);
        GianToanManHinh(rt);
        return GanChu(go, coChu, can);
    }

    Button TaoNut(string ten, Transform cha, Vector2 anchor, Vector2 viTri, Vector2 kichThuoc,
                  Color mauNen, string noiDung, int coChu, Color mauChu)
    {
        Image anh = TaoAnh(ten, cha, anchor, viTri, kichThuoc, mauNen);
        Button nut = anh.gameObject.AddComponent<Button>();
        nut.targetGraphic = anh;
        nut.transition = Selectable.Transition.None;
        Text chu = TaoChuCon(anh.rectTransform, coChu, TextAnchor.MiddleCenter);
        chu.text = noiDung;
        chu.color = mauChu;
        return nut;
    }
}