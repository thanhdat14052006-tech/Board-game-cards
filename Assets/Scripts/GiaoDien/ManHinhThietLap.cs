using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MauSac;

public sealed class ManHinhThietLap : ManHinh
{
    private readonly TroChoi tro;

    public ManHinhThietLap(NguCanhGiaoDien nguCanh, TroChoi tro) : base(nguCanh)
    {
        this.tro = tro;
    }

    protected override string TenManHinh => "Thiết lập bàn " + tro.Ten;

    protected override void VeNoiDung()
    {
        CauHinhBan cauHinh = NguCanh.CauHinh;
        Color mau = tro.MauChuDao;

        Ve.VeDauBan(Goc, tro.Ten, "Chơi với bot", mau, DieuPhoi.VeSanh);
        Ve.VeBang(Goc, "Viền thiết lập", 0, -10, 746, 444, Dong, Ve.GocPoster);
        Transform bang = Ve.VeBang(Goc, "Thiết lập", 0, -10, 740, 438, Bang, Ve.GocPoster).transform;
        Ve.Ghi(bang, "Tên của bạn", -224, 136, 158, 54, 23, Chu, true, TextAnchor.MiddleLeft);
        Image anh = Ve.VeBang(bang, "Ô tên", 77, 136, 460, 55, Nen);
        anh.raycastTarget = true;
        InputField input = anh.gameObject.AddComponent<InputField>();
        input.targetGraphic = anh;
        input.textComponent = Ve.Ghi(anh.transform, "", 0, 0, 418, 53, 24, Chu, false, TextAnchor.MiddleLeft);
        input.textComponent.resizeTextForBestFit = false;
        input.characterLimit = 20;
        input.SetTextWithoutNotify(cauHinh.TenNguoiChoi);
        input.onValueChanged.AddListener(giaTri => cauHinh.TenNguoiChoi = giaTri);

        Ve.Ghi(bang, "Số bot", 0, 52, 600, 42, 23, Chu, true);
        for (int i = 1; i <= CauHinhBan.SoBotToiDa; i++)
        {
            int soChon = i;
            bool dangChon = soChon == cauHinh.SoBot;
            Ve.Nut(bang, soChon + " bot", (soChon - 2) * 200, -6, 180, 54, dangChon ? mau : Nen,
                () => { cauHinh.SoBot = soChon; Hien(); }, mauChu: dangChon ? Muc : Chu);
        }
        Ve.Ghi(bang, "Bàn " + cauHinh.SoGhe + " người", 0, -72, 600, 46, 25, ChuPhu);

        Ve.Nut(bang, "Vào bàn", 0, -151, 310, 62, mau, () =>
        {
            IReadOnlyList<NguoiChoi> nguoiChoi = cauHinh.TaoNguoiChoi(input.text);
            DieuPhoi.ChuyenSang(tro.TaoManHinhBan(NguCanh, nguoiChoi));
        });
    }
}
