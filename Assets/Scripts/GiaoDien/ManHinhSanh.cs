using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MauSac;

public sealed class ManHinhSanh : ManHinh
{
    private readonly IReadOnlyList<TroChoi> cacTro;

    public ManHinhSanh(NguCanhGiaoDien nguCanh, IReadOnlyList<TroChoi> cacTro) : base(nguCanh)
    {
        this.cacTro = cacTro;
    }

    protected override string TenManHinh => "Sảnh";
    protected override bool ToiNen => false;        

    protected override void VeNoiDung()
    {
        Ve.VeBang(Goc, "Vạch ánh kim trái", -430, 328, 222, 2, Dong);
        Ve.VeBang(Goc, "Vạch ánh kim phải", 430, 328, 222, 2, Dong);
        Ve.GhiKimLoai(Goc, "BỘ TRÒ CHƠI BÀI", 0, 330, 710, 97, 68, VangSang);
        Ve.Ghi(Goc, "Chơi offline với 1–3 bot", 0, 254, 600, 50, 25, Do, true);

        for (int i = 0; i < cacTro.Count; i++)
            VePoster((int)((i - (cacTro.Count - 1) / 2f) * 400), cacTro[i]);
    }

    private void VePoster(int x, TroChoi tro)
    {
        const int rong = 364;
        const int cao = 519;
        const int y = -46;
        Ve.VeBang(Goc, "Bóng poster", x, y - 8, rong + 12, cao + 12, Nen, Ve.GocPoster);
        Image vien = Ve.VeBang(Goc, "Chơi " + tro.Ten, x, y, rong, cao, VangSang, Ve.GocPoster);
        Button chon = BoVeGiaoDien.NutTrenAnh(vien, () => DieuPhoi.ChuyenSang(new ManHinhThietLap(NguCanh, tro)));
        Ve.VeBang(vien.transform, "Viền màu", 0, 0, rong - 5, cao - 5, tro.MauChuDao, Ve.GocPoster);

        Image mat = Ve.VeBang(vien.transform, "Khung tranh", 0, 0, rong - 11, cao - 11, Bang, Ve.GocPoster);
        Texture2D hoaTiet = Resources.Load<Texture2D>(tro.DuongDanAnhSanh);
        if (hoaTiet != null)
        {
            mat.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            BoVeGiaoDien.PhuAnh(mat.transform, "Tranh " + tro.Ten, hoaTiet);
            RawImage bong = BoVeGiaoDien.AnhTho(mat.transform, "Nền dưới tiêu đề", 0, -129, rong, 258, Ve.MoPoster);
            bong.color = new Color32(13, 6, 22, 255);
        }
        else
        {
            tro.VeAnhDuPhong(Ve, mat.transform);       
        }

        Ve.GhiKimLoai(vien.transform, tro.Ten, 0, -112, 326, 82, 58, VangSang);
        Ve.Ghi(vien.transform, tro.MoTa, 0, -162, 320, 36, 21, Chu, true);
        Ve.VeBang(vien.transform, "Viền nút chơi", 0, -208, 236, 54, VangSang);
        Image nut = Ve.VeBang(vien.transform, "Mặt nút chơi", 0, -208, 230, 48, tro.MauChuDao);
        chon.targetGraphic = nut;
        Ve.ThemDoBong(nut.transform, 230, 48);
        Ve.Ghi(nut.transform, "Chơi ngay  ›", 0, 0, 207, 47, 23, Muc, true);
    }
}
