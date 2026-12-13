using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static MauSac;

public sealed class ManHinhUno : ManHinhBan
{
    private VanUno uno;
    private LaBaiUno laChoMau;

    public ManHinhUno(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi) : base(nguCanh, nguoiChoi) { }

    protected override string TenManHinh => "UNO";
    protected override Color MauChuDao => Do;

    protected override float DoTreBot => uno.CoTheHoUno ? NguCanh.CaiDat.DoTreHoUno : NguCanh.CaiDat.DoTreBot;

    protected override void VeLungBai(Transform cha, float x, float y, int w, int h)
        => Ve.VeLungUno(cha, x, y, w, h);

    public override void BatDauVan()
    {
        DieuPhoi.DungBot();
        laChoMau = null;
        uno = new VanUno(DanhSachNguoiChoi, NguCanh.NgauNhien);
        GanVan(uno);
        uno.BatDau();
    }

    protected override void VeNoiDung()
    {
        Transform ban = TaoBan("UNO", "Ghép màu hoặc số để đánh hết bài");
        bool ketThuc = uno.KetThuc;
        int gheLuot = uno.Luot;
        for (int i = 0; i < uno.SoGhe; i++)
        {
            GheUno nguoi = uno.DanhSachGhe[i];
            string thongTin = nguoi.SoLa + " lá" + (nguoi.DaHoUno ? " · UNO!" : "");
            VeGhe(i, !ketThuc && gheLuot == i, uno.GheThang == nguoi, thongTin, nguoi.SoLa);
        }

        string trangThai = ketThuc ? uno.GheThang.Ten + " thắng ván!" : "Lượt " + TenGhe[gheLuot];
        int chiSoMau = (int)uno.MauHienTai;
        Ve.Ghi(ban, trangThai, 0, 122, 690, 52, 31, Do, true);
        Ve.VeBang(ban, "Viền màu bài", -100, 10, 113, 144, MauUno[chiSoMau]);
        Ve.VeLaUno(ban, uno.LaTrenCung, -100, 10, 102, 133);
        Ve.VeLungUno(ban, 100, 10, 102, 133);
        Ve.Ghi(ban, "Màu " + TenMauUno[chiSoMau].ToLowerInvariant(), -100, -78, 178, 35, 19, MauUno[chiSoMau], true);
        Ve.Ghi(ban, "Chồng rút · " + uno.SoLaConLai + " lá", 100, -78, 207, 35, 19, ChuPhu);
        Ve.Ghi(ban, uno.HanhDongCuoi, 0, -129, 680, 45, 22, ChuPhu);

        if (ketThuc)
        {
            Ve.Nut(Goc, "Chơi ván mới", 0, -337, 286, 60, Do, BatDauVan);
            return;
        }

        bool dangDi = uno.LaLuotNguoiThat;
        if (laChoMau != null)
        {
            Ve.Ghi(Goc, "Chọn màu cho lá vừa đánh", 0, -273, 980, 63, 31, Chu, true);
            for (int i = 0; i < MauUno.Length; i++)
            {
                MauBai mau = (MauBai)i;
                Ve.Nut(Goc, TenMauUno[i], (i - 1.5f) * 218, -345, 200, 55, MauUno[i], () => DanhUno(laChoMau, mau));
            }
            Ve.Nut(Goc, "Bỏ chọn", 0, -405, 178, 45, ChuPhu, () => { laChoMau = null; Hien(); });
            return;
        }

        GheUno nguoiXem = uno.DanhSachGhe[GheNguoiXem];
        string nhan = TenGhe[GheNguoiXem] + " · " + nguoiXem.SoLa + " lá";
        if (dangDi && uno.DaRutTrongLuot) nhan += "  |  Đánh lá vừa rút hoặc bỏ lượt";
        Ve.Ghi(Goc, nhan, 0, -220, 1170, 34, 20, Chu);
        VeTayUno(nguoiXem, dangDi);
        Ve.Nut(Goc, uno.DaRutTrongLuot && dangDi ? "Bỏ lượt" : "Rút bài", 0, -390, 207, 57, Xanh,
            uno.NguoiRut, dangDi);
        Ve.Nut(Goc, "UNO!", 231, -390, 207, 57, Do, uno.NguoiHoUno, uno.CoTheHoUno);

        HenBotNeuCan();
    }

    private void VeTayUno(GheUno nguoi, bool dangDi)
    {
        List<LaBaiUno> bai = nguoi.BaiTrenTay.OrderBy(la => la.Mau).ThenBy(la => la.Loai).ThenBy(la => la.GiaTri).ToList();
        bool haiHang = bai.Count > 17;
        int chia = haiHang ? (bai.Count + 1) / 2 : bai.Count;
        VeHangUno(bai, 0, chia, haiHang ? -270 : -292, haiHang ? 56 : 72, haiHang ? 78 : 101, dangDi);
        if (haiHang) VeHangUno(bai, chia, bai.Count - chia, -333, 56, 78, dangDi);
    }

    private void VeHangUno(List<LaBaiUno> bai, int batDau, int dem, int y, int w, int h, bool dangDi)
    {
        float buoc = dem > 1 ? Mathf.Min(w + 7, (1190f - w) / (dem - 1)) : 0;
        for (int i = 0; i < dem; i++)
        {
            LaBaiUno la = bai[batDau + i];
            Image anh = Ve.VeLaUno(Goc, la, (i - (dem - 1) * 0.5f) * buoc, y, w, h);
            if (dangDi && uno.CoTheDanh(la))
            {
                BoVeGiaoDien.NutTrenAnh(anh, () =>
                {
                    if (la.Mau == MauBai.DaNang)
                    {
                        laChoMau = la;
                        Hien();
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

    private void DanhUno(LaBaiUno la, MauBai? mau)
    {
        if (!uno.CoTheDanh(la)) return;
        laChoMau = null;
        uno.NguoiDanh(la, mau);
    }
}