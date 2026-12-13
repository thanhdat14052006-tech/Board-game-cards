using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static MauSac;

public sealed class ManHinhTienLen : ManHinhBan
{
    private readonly HashSet<int> baiChon = new HashSet<int>();
    private VanTienLen tienLen;

    public ManHinhTienLen(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi) : base(nguCanh, nguoiChoi) { }

    protected override string TenManHinh => "Tiến Lên";
    protected override Color MauChuDao => Xanh;

    public override void BatDauVan()
    {
        DieuPhoi.DungBot();
        int nguoiThangTruoc = tienLen == null ? -1 : tienLen.NguoiThang;
        tienLen = new VanTienLen(NguCanh.NgauNhien, nguoiThangTruoc, DanhSachNguoiChoi);
        GanVan(tienLen);
        baiChon.Clear();
        Hien();
    }

    protected override void VeNoiDung()
    {
        Transform ban = TaoBan("Tiến Lên miền Nam", "Ai đánh hết bài trước sẽ thắng");
        for (int i = 0; i < tienLen.SoGhe; i++)
        {
            GheTienLen nguoi = tienLen.DanhSachGhe[i];
            string trangThai = nguoi.SoLa + " lá" + (nguoi.DaBoVong ? " · Đã bỏ vòng" : "");
            VeGhe(i, !tienLen.KetThuc && tienLen.Luot == i, tienLen.NguoiThang == i, trangThai, nguoi.SoLa);
        }

        string luot = tienLen.KetThuc ? TenGhe[tienLen.NguoiThang] + " thắng ván!"
            : "Lượt " + TenGhe[tienLen.Luot];
        Ve.Ghi(ban, luot, 0, 113, 700, 55, 32, Xanh, true);
        if (tienLen.BaiTrenBan.Count > 0)
        {
            int w = tienLen.BaiTrenBan.Count > 8 ? 46 : 65;
            Ve.DayBai(ban, tienLen.BaiTrenBan, 0, 9, w, w * 4 / 3, w + 6);
        }
        else
        {
            Ve.Ghi(ban, tienLen.CanBaBich ? "Nước đầu phải có 3♠" : "Có thể mở bằng bất kỳ bộ hợp lệ nào",
                0, 15, 675, 65, 26, Chu);
        }
        Ve.Ghi(ban, tienLen.HanhDongCuoi, 0, -132, 700, 52, 24, ChuPhu);

        if (tienLen.KetThuc)
        {
            Ve.Nut(Goc, "Chơi ván mới", 0, -337, 286, 60, Xanh, BatDauVan);
            return;
        }

        IReadOnlyList<LaBaiTay> tay = tienLen.DanhSachGhe[GheNguoiXem].BaiTrenTay;
        LaBaiTay[] chon = tay.Where(la => baiChon.Contains(la.Id)).ToArray();
        BoTienLen bo = BoTienLen.NhanDien(chon);
        bool dangDi = tienLen.LaLuotNguoiThat;
        bool danhDuoc = dangDi && tienLen.CoTheDanh(bo);
        string goiY = TenGhe[GheNguoiXem] + " · " + tay.Count + " lá";
        if (dangDi)
        {
            if (chon.Length == 0) goiY += "  |  Bấm vào các lá muốn đánh";
            else if (bo == null) goiY += "  |  Bộ bài chưa hợp lệ";
            else if (!danhDuoc) goiY += tienLen.CanBaBich ? "  |  Hãy chọn bộ có 3♠" : "  |  Bộ này chưa chặn được";
            else goiY += "  |  Đã chọn " + bo.Ten.ToLowerInvariant();
        }
        Ve.Ghi(Goc, goiY, 0, -223, 1190, 40, 21, Chu);

        for (int i = 0; i < tay.Count; i++)
        {
            LaBaiTay la = tay[i];
            bool daChon = baiChon.Contains(la.Id);
            float x = (i - (tay.Count - 1) * 0.5f) * 81;
            Image anh = Ve.VeLaTay(Goc, la, x, daChon ? -279 : -298, 74, 99, 0, daChon ? Vang : Giay);
            if (dangDi) BoVeGiaoDien.NutTrenAnh(anh, () =>
            {
                if (!baiChon.Add(la.Id)) baiChon.Remove(la.Id);
                Hien();
            });
        }

        Ve.Nut(Goc, "Bỏ chọn", -234, -380, 206, 58, ChuPhu, () => { baiChon.Clear(); Hien(); }, dangDi && chon.Length > 0);
        Ve.Nut(Goc, "Bỏ lượt", 0, -380, 206, 58, ChuPhu, () => DiTienLen(tienLen.BoLuot), dangDi && tienLen.CoTheBoLuot);
        Ve.Nut(Goc, "Đánh bài", 234, -380, 206, 58, Xanh, () => DiTienLen(() => tienLen.Danh(chon)), danhDuoc);

        HenBotNeuCan();
    }

    private void DiTienLen(Func<bool> di)
    {
        if (!tienLen.LaLuotNguoiThat) return;

        var luuLaiLuaChon = new HashSet<int>(baiChon);
        baiChon.Clear();
        if (!di()) baiChon.UnionWith(luuLaiLuaChon);  
    }
}
