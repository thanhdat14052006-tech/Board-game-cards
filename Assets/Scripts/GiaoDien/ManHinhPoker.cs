using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MauSac;

public sealed class ManHinhPoker : ManHinhBan
{
    private static readonly string[] tenVong = { "Pre-flop", "Flop", "Turn", "River" };

    private VanPoker poker;

    public ManHinhPoker(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi) : base(nguCanh, nguoiChoi) { }

    protected override string TenManHinh => "Poker";
    protected override Color MauChuDao => Vang;

    public override void BatDauVan()
    {
        DieuPhoi.DungBot();
        int nguoiChia = poker == null ? NguCanh.NgauNhien.Next(DanhSachNguoiChoi.Count) : poker.GheSau(poker.NguoiChia);
        poker = new VanPoker(NguCanh.NgauNhien, nguoiChia, DanhSachNguoiChoi);
        GanVan(poker);
        Hien();
    }

    protected override void VeNoiDung()
    {
        Transform ban = TaoBan("Poker Texas Hold’em", "Limit · 300 chip ảo mỗi ván");
        bool ketThuc = poker.KetThuc;
        for (int i = 0; i < poker.SoGhe; i++)
        {
            GhePoker nguoi = poker.DanhSachGhe[i];
            bool hien = poker.LatBai && !nguoi.DaBo;
            VeGhe(i, poker.Luot == i, poker.NguoiThang.Contains(i), TrangThaiPoker(i),
                nguoi.DaBo ? 0 : 2, hien ? nguoi.BaiTrenTay : null);
        }

        Ve.Ghi(ban, tenVong[poker.Vong] + "  ·  Pot " + poker.Pot + " chip", 0, 112, 690, 52, 30, Vang, true);
        for (int i = 0; i < 5; i++)
        {
            int x = (i - 2) * 98;
            if (i < poker.BaiChung.Count) Ve.VeLaTay(ban, poker.BaiChung[i], x, 16, 85, 112);
            else BoVeGiaoDien.VeNen(ban, "Ô bài chung", x, 16, 85, 112, OTrongBan);
        }

        string trangThai;
        if (ketThuc)
        {
            string ten = string.Join(", ", poker.NguoiThang.Select(poker.TenGhe));
            trangThai = poker.NguoiThang.Count == 1 ? ten + " thắng " + poker.Pot + " chip"
                : ten + " chia " + poker.Pot + " chip";
            if (poker.LatBai) trangThai += " · " + poker.DanhSachGhe[poker.NguoiThang[0]].Diem.TenHang;
        }
        else
        {
            trangThai = "Lượt " + TenGhe[poker.Luot];
        }
        Ve.Ghi(ban, trangThai, 0, -93, 700, 68, 27, Chu, true);
        Ve.Ghi(ban, poker.HanhDongCuoi, 0, -149, 680, 40, 19, ChuPhu);

        if (ketThuc)
        {
            Ve.Nut(Goc, "Chia ván mới", 0, -337, 268, 63, Vang, BatDauVan);
            return;
        }

        GhePoker toi = poker.DanhSachGhe[GheNguoiXem];
        bool dangDi = poker.LaLuotNguoiThat;
        if (toi.DaBo)
            Ve.Ghi(Goc, TenGhe[GheNguoiXem] + " đã bỏ bài", 0, -280, 860, 58, 25, ChuPhu);
        else
            Ve.DayBai(Goc, toi.BaiTrenTay, 0, -279, 72, 97, 84);

        Ve.Nut(Goc, "Bỏ bài", -234, -380, 206, 58, ChuPhu, () => DiPoker(NuocPoker.Bo), dangDi);
        string theo = dangDi && poker.CanTheo > 0 ? "Theo " + poker.CanTheo : "Xem";
        Ve.Nut(Goc, theo, 0, -380, 206, 58, Xanh, () => DiPoker(NuocPoker.Theo), dangDi);
        string to = poker.CanTheo == 0 && toi.CuocVong == 0 ? "Cược " : "Tố thêm ";
        Ve.Nut(Goc, to + poker.MucTo, 234, -380, 206, 58, Vang,
            () => DiPoker(NuocPoker.To), dangDi && poker.CoTheTo);

        HenBotNeuCan();
    }

    private void DiPoker(NuocPoker nuoc)
    {
        if (poker.LaLuotNguoiThat) poker.HanhDong(nuoc);  
    }

    private string TrangThaiPoker(int ghe)
    {
        GhePoker nguoi = poker.DanhSachGhe[ghe];
        string vaiTro = ghe == poker.NguoiChia ? "Chia · " : "";
        if (ghe == poker.NguoiCuocNho) vaiTro += "Mù nhỏ · ";
        else if (ghe == poker.NguoiCuocLon) vaiTro += "Mù lớn · ";
        if (nguoi.DaBo) return "Đã bỏ · " + nguoi.Chip + " chip";
        if (poker.LatBai) return nguoi.Diem.TenHang + " · " + nguoi.Chip + " chip";
        if (!poker.KetThuc && nguoi.CuocVong > 0)
            return vaiTro + nguoi.Chip + " chip · Cược " + nguoi.CuocVong;
        return vaiTro + nguoi.Chip + " chip";
    }
}
