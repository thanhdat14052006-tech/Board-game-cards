using System;
using System.Collections.Generic;
using System.Linq;

public sealed class VanTienLen : VanBai<GheTienLen>
{
    private const int SoLaMoiGhe = 13;
    private static readonly LaBaiTay baBich = new LaBaiTay(3, ChatBai.Bich);

    private IReadOnlyList<LaBaiTay> baiTrenBan = Array.Empty<LaBaiTay>();
    private BoTienLen boTrenBan;

    public VanTienLen(Random ngauNhien, int nguoiThangVanTruoc, IReadOnlyList<NguoiChoi> nguoiChoi = null)
        : base(nguoiChoi ?? NguoiChoi.TaoBanMacDinh(), nguoi => new GheTienLen(nguoi))
    {
        if (nguoiThangVanTruoc < -1 || nguoiThangVanTruoc >= SoGhe)
            throw new ArgumentOutOfRangeException(nameof(nguoiThangVanTruoc));
        ngauNhien = ngauNhien ?? new Random();

        CanBaBich = nguoiThangVanTruoc < 0;
        var boBai = new BoBai52(ngauNhien);
        var baiChia = new List<LaBaiTay>[SoGhe];
        for (int i = 0; i < SoGhe; i++) baiChia[i] = boBai.RutNhieu(SoLaMoiGhe);

        if (CanBaBich && !baiChia.Any(tay => tay.Contains(baBich)))
        {
            int dich = ngauNhien.Next(SoGhe * SoLaMoiGhe);
            baiChia[dich / SoLaMoiGhe][dich % SoLaMoiGhe] = baBich;
        }

        for (int i = 0; i < SoGhe; i++)
            DanhSachGhe[i].NhanBaiLucChia(baiChia[i]);

        Luot = CanBaBich
            ? DanhSachGhe.ToList().FindIndex(g => g.CoBai(baBich))
            : nguoiThangVanTruoc;
        GhiNhan(TenGhe(Luot) + (CanBaBich ? " mở ván bằng bộ có 3♠." : " mở ván vì thắng ván trước."));
    }

    public int NguoiThang { get; private set; } = -1;
    public int NguoiDanhCuoi { get; private set; } = -1;
    public bool CanBaBich { get; private set; }
    public override bool KetThuc => NguoiThang >= 0;
    public bool CoTheBoLuot => !KetThuc && boTrenBan != null;
    public IReadOnlyList<LaBaiTay> BaiTrenBan => baiTrenBan;

    public bool CoTheDanh(BoTienLen bo) => !KetThuc && bo != null &&
        (!CanBaBich || (bo.MatNa & baBich.Bit) != 0) && bo.ChanDuoc(boTrenBan);

    public bool Danh(IReadOnlyList<LaBaiTay> bai)
    {
        BoTienLen bo = BoTienLen.NhanDien(bai);
        if (!CoTheDanh(bo) || bai.Any(la => !GheHienTai.CoBai(la))) return false;

        int ghe = Luot;
        GheTienLen nguoi = GheHienTai;
        nguoi.DanhBo(bo);
        boTrenBan = bo;
        baiTrenBan = bai.OrderBy(la => la.ThuTuTienLen).ToArray();
        NguoiDanhCuoi = ghe;
        CanBaBich = false;
        GhiNhan(nguoi.Ten + " đánh " + bo.Ten.ToLowerInvariant() + ".");
        PhatAmThanh(HanhDongAmThanh.DanhBai);
        if (nguoi.DaHetBai)
        {
            NguoiThang = ghe;
            PhatAmThanhKetQua(nguoi);
        }
        else
            SangLuotSau();
        BaoThayDoi();
        return true;
    }

    public bool BoLuot()
    {
        if (!CoTheBoLuot) return false;

        GheHienTai.BoVong();
        GhiNhan(GheHienTai.Ten + " bỏ lượt.");
        SangLuotSau();
        BaoThayDoi();
        return true;
    }

    protected override void XuLyLuotBot()
    {
        GheTienLen bot = GheHienTai;
        BoTienLen chon = bot.CacBoCoThe.Where(CoTheDanh)
            .OrderByDescending(bo => bo.SoLa == bot.SoLa)
            .ThenByDescending(bo => boTrenBan == null ? bo.SoLa : 0)
            .ThenBy(bo => boTrenBan != null && bo.Kieu != boTrenBan.Kieu)
            .ThenBy(bo => bo.LaCaoNhat.ThuTuTienLen)
            .FirstOrDefault();

        if (chon == null)
            BoLuot();
        else
            Danh(bot.BaiTrenTay.Where(la => (chon.MatNa & la.Bit) != 0).ToArray());
    }

    private void SangLuotSau()
    {
        do { Luot = GheSau(Luot); } while (GheHienTai.DaBoVong);

        if (Luot == NguoiDanhCuoi)
        {
            foreach (GheTienLen nguoi in DanhSachGhe) nguoi.MoVongMoi();
            boTrenBan = null;
            baiTrenBan = Array.Empty<LaBaiTay>();
            GhiNhan("Vòng mới. " + TenGhe(Luot) + " được mở bài.");
        }
    }
}