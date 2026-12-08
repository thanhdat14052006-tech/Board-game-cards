using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GiaoDienBoTroChoi
{
    private static readonly string[] tenMauUno = { "Đỏ", "Vàng", "Xanh lá", "Xanh dương" };
    private static readonly Color[] mauUno =
    {
        new Color32(226, 95, 98, 255), new Color32(247, 211, 99, 255),
        new Color32(112, 213, 158, 255), new Color32(117, 175, 251, 255)
    };

    private readonly Dictionary<string, Sprite> hinhUno = new Dictionary<string, Sprite>();
    private readonly Dictionary<HanhDongAmThanh, AudioClip> clipUno = new Dictionary<HanhDongAmThanh, AudioClip>();
    private QuanLyTroChoi uno;
    private AudioSource amThanhUno;
    private float doTreBotUno;
    private float doTreHoUno;
    private float amLuongUno;
    private string thongBaoUno;
    private LaBai laChoMau;

    private void KhoiTaoAmThanhUno(float doTreBot, float doTreUno, float amLuong)
    {
        doTreBotUno = doTreBot;
        doTreHoUno = doTreUno;
        amLuongUno = amLuong;
        amThanhUno = gameObject.AddComponent<AudioSource>();
        amThanhUno.playOnAwake = false;
    }

    private void BatDauUno()
    {
        DungBot();
        laChoMau = null;
        uno = new QuanLyTroChoi(tenGhe.ToList());
        uno.GhiLog = thongBao => thongBaoUno = thongBao;
        uno.AmThanh = PhatAmThanhUno;
        uno.ThayDoi = VeUno;
        uno.BatDau();
    }

    private void VeUno()
    {
        ManHinhMoi("UNO");
        Transform ban = TaoBan("UNO", "Ghép màu hoặc số để đánh hết bài", Do);
        bool ketThuc = uno.NguoiThang != null;
        int gheLuot = uno.ChiSoHienTai;
        for (int i = 0; i < uno.DanhSachNguoiChoi.Count; i++)
        {
            NguoiChoi nguoi = uno.DanhSachNguoiChoi[i];
            string thongTin = nguoi.BaiTrenTay.Count + " lá" + (nguoi.DaHoUno ? " · UNO!" : "");
            VeGhe(i, !ketThuc && gheLuot == i, uno.NguoiThang == nguoi, thongTin, Do, nguoi.BaiTrenTay.Count,
                dungLungUno: true);
        }

        string trangThai = ketThuc ? uno.NguoiThang.Ten + " thắng ván!" : "Lượt " + tenGhe[gheLuot];
        MauBai mauHienTai = uno.MauHienTai;
        int chiSoMau = (int)mauHienTai;
        Ghi(ban, trangThai, 0, 122, 690, 52, 31, Do, true);
        VeBang(ban, "Viền màu bài", -100, 10, 113, 144, mauUno[chiSoMau]);
        LaUno(ban, uno.LaTrenCung, -100, 10, 102, 133);
        LaUno(ban, null, 100, 10, 102, 133);
        Ghi(ban, "Màu " + tenMauUno[chiSoMau].ToLowerInvariant(), -100, -78, 178, 35, 19, mauUno[chiSoMau], true);
        Ghi(ban, "Chồng rút · " + uno.SoLaConLai + " lá", 100, -78, 207, 35, 19, ChuPhu);
        Ghi(ban, thongBaoUno, 0, -129, 680, 45, 22, ChuPhu);

        if (ketThuc)
        {
            Nut(manHinh, "Chơi ván mới", 0, -337, 286, 60, Do, BatDauUno);
            return;
        }

        bool dangDi = uno.LaLuotNguoiThat;
        if (laChoMau != null)
        {
            Ghi(manHinh, "Chọn màu cho lá vừa đánh", 0, -273, 980, 63, 31, Chu, true);
            for (int i = 0; i < mauUno.Length; i++)
            {
                MauBai mau = (MauBai)i;
                Nut(manHinh, tenMauUno[i], (i - 1.5f) * 218, -345, 200, 55, mauUno[i], () => DanhUno(laChoMau, mau));
            }
            Nut(manHinh, "Bỏ chọn", 0, -405, 178, 45, ChuPhu, () => { laChoMau = null; VeUno(); });
            return;
        }

        NguoiChoi nguoiXem = uno.DanhSachNguoiChoi[0];
        string nhan = tenGhe[0] + " · " + nguoiXem.BaiTrenTay.Count + " lá";
        if (dangDi && uno.DaRutTrongLuot) nhan += "  |  Đánh lá vừa rút hoặc bỏ lượt";
        Ghi(manHinh, nhan, 0, -220, 1170, 34, 20, Chu);
        VeTayUno(nguoiXem, dangDi);
        Nut(manHinh, uno.DaRutTrongLuot && dangDi ? "Bỏ lượt" : "Rút bài", 0, -390, 207, 57, Xanh,
            uno.NguoiRut, dangDi);
        Nut(manHinh, "UNO!", 231, -390, 207, 57, Do, uno.NguoiHoUno, uno.CoTheHoUno);

        float doTre = uno.CoTheHoUno ? doTreHoUno : doTreBotUno;
        HenBot(dangDi, uno.LuotBot, doTre);
    }

    private void VeTayUno(NguoiChoi nguoi, bool dangDi)
    {
        List<LaBai> bai = nguoi.BaiTrenTay.OrderBy(la => la.Mau).ThenBy(la => la.Loai).ThenBy(la => la.GiaTri).ToList();
        bool haiHang = bai.Count > 17;
        int chia = haiHang ? (bai.Count + 1) / 2 : bai.Count;
        VeHangUno(bai, 0, chia, haiHang ? -270 : -292, haiHang ? 56 : 72, haiHang ? 78 : 101, dangDi);
        if (haiHang) VeHangUno(bai, chia, bai.Count - chia, -333, 56, 78, dangDi);
    }

    private void VeHangUno(List<LaBai> bai, int batDau, int dem, int y, int w, int h, bool dangDi)
    {
        float buoc = dem > 1 ? Mathf.Min(w + 7, (1190f - w) / (dem - 1)) : 0;
        for (int i = 0; i < dem; i++)
        {
            LaBai la = bai[batDau + i];
            Image anh = LaUno(manHinh, la, (i - (dem - 1) * 0.5f) * buoc, y, w, h);
            if (dangDi && uno.CoTheDanh(la))
            {
                NutTrenAnh(anh, () =>
                {
                    if (la.Mau == MauBai.DaNang)
                    {
                        laChoMau = la;
                        VeUno();
                    }
                    else DanhUno(la, null);
                });
            }
            else if (dangDi)
            {
                anh.color = new Color32(133, 142, 143, 255);
            }
        }
    }

    private void DanhUno(LaBai la, MauBai? mau)
    {
        if (!uno.CoTheDanh(la)) return;
        laChoMau = null;
        uno.NguoiDanh(la, mau);
    }

    private Image LaUno(Transform cha, LaBai la, float x, float y, int w, int h)
    {
        string ten = la == null ? "Lung" : la.Mau + "_" + (la.Loai == LoaiBai.So ? la.GiaTri.ToString() : la.Loai.ToString());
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
            anh.color = la != null && la.Mau != MauBai.DaNang ? mauUno[(int)la.Mau] : Bang;
            Ghi(anh.transform, la == null ? "UNO" : la.Loai == LoaiBai.So ? la.GiaTri.ToString() : la.Loai.ToString(),
                0, 0, w, h, 19, Chu, true);
        }
        return anh;
    }

    private void PhatAmThanhUno(HanhDongAmThanh suKien)
    {
        if (!clipUno.TryGetValue(suKien, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("Sounds/" + suKien);
            clipUno.Add(suKien, clip);
        }
        if (clip != null) amThanhUno.PlayOneShot(clip, amLuongUno);
    }
}
