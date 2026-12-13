using System.Collections.Generic;
using UnityEngine;
using static MauSac;

public abstract class ManHinhBan : ManHinh
{
    protected const int GheNguoiXem = 0;

    private readonly IReadOnlyList<NguoiChoi> nguoiChoi;
    private readonly string[] tenGhe;
    private IVanBai van;

    protected ManHinhBan(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi) : base(nguCanh)
    {
        this.nguoiChoi = nguoiChoi;
        tenGhe = new string[nguoiChoi.Count];
        for (int i = 0; i < tenGhe.Length; i++) tenGhe[i] = nguoiChoi[i].Ten;
    }

    protected IReadOnlyList<NguoiChoi> DanhSachNguoiChoi => nguoiChoi;
    protected string[] TenGhe => tenGhe;
    protected abstract Color MauChuDao { get; }
    protected virtual float DoTreBot => 0.65f;

    public abstract void BatDauVan();

    public override void VaoManHinh() => BatDauVan();

    public override void RoiManHinh()
    {
        DieuPhoi.DungBot();
        ThaoVan();
        van = null;
    }

    protected void GanVan(IVanBai vanMoi)
    {
        ThaoVan();
        van = vanMoi;
        van.ThayDoi += Hien;
        van.AmThanh += NguCanh.AmThanh.Phat;
    }

    private void ThaoVan()
    {
        if (van == null) return;
        van.ThayDoi -= Hien;
        van.AmThanh -= NguCanh.AmThanh.Phat;
    }

    protected void HenBotNeuCan()
    {
        if (van == null || van.KetThuc || van.LaLuotNguoiThat) return;
        DieuPhoi.HenBot(van.ChoBotDi, DoTreBot);
    }

    protected Transform TaoBan(string ten, string moTa)
    {
        Ve.VeDauBan(Goc, ten, moTa, MauChuDao, DieuPhoi.VeSanh);
        return Ve.VeMatBan(Goc);
    }

    protected virtual void VeLungBai(Transform cha, float x, float y, int w, int h)
        => Ve.VeLungBai(cha, x, y, w, h);

    protected void VeGhe(int ghe, bool dangDi, bool thang, string thongTin, int soBai,
        IReadOnlyList<LaBaiTay> baiLat = null)
    {
        Color mau = MauChuDao;
        bool gheTren = (tenGhe.Length == 2 && ghe == 1) || (tenGhe.Length == 4 && ghe == 2);
        bool gheBen = ghe != GheNguoiXem && !gheTren;
        int x = gheBen ? (ghe == 1 ? -533 : 533) : 0;
        int y = gheTren ? 273 : ghe == GheNguoiXem ? -172 : 47;
        int w = gheBen ? 256 : 366;
        int h = gheBen ? 124 : 70;
        string ten = tenGhe[ghe];
        Color trangThai = dangDi || thang ? mau : Dong;
        Ve.VeBang(Goc, ten, x, y, w + 4, h + 4, trangThai);
        Transform bang = Ve.VeBang(Goc, "Ghế " + (ghe + 1), x, y, w, h, Bang).transform;
        int xAvatar = -w / 2 + 34;
        int yAvatar = gheBen ? 26 : 0;
        Ve.VeBang(bang, "Ảnh đại diện", xAvatar, yAvatar, 45, 45, dangDi || thang ? mau : NenBan);
        string chuCai = System.Globalization.StringInfo.GetNextTextElement(ten).ToUpperInvariant();
        Ve.Ghi(bang, chuCai, xAvatar, yAvatar, 43, 43, 24, dangDi || thang ? Muc : Chu, true);

        int wTen = gheBen ? 167 : 207;
        int xTen = -w / 2 + 65 + wTen / 2;
        Ve.Ghi(bang, ten, xTen, yAvatar + 12, wTen, 28, 22, Chu, true, TextAnchor.MiddleLeft);
        Ve.Ghi(bang, thongTin, xTen, yAvatar - 15, wTen, 27, 16, ChuPhu, false, TextAnchor.MiddleLeft);

        int xBai = gheBen ? 0 : 128;
        int yBai = gheBen ? -32 : 0;
        if (baiLat != null)
        {
            Ve.DayBai(bang, baiLat, xBai, yBai, 27, 36, 31);
        }
        else
        {
            int soLung = System.Math.Min(soBai, 3);
            for (int i = 0; i < soLung; i++)
            {
                float xLa = xBai + (i - (soLung - 1) * 0.5f) * 13;
                VeLungBai(bang, xLa, yBai, 23, 32);
            }
        }
    }
}