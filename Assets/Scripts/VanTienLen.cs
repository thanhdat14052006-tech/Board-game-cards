using System;
using System.Collections.Generic;
using System.Linq;

internal enum KieuBoTienLen { Le, Doi, Sam, TuQuy, Sanh, BaDoiThong, BonDoiThong }

internal sealed class BoTienLen
{
    private static readonly string[] tenBo = { "Lẻ", "Đôi", "Sám", "Tứ quý", "Sảnh", "Ba đôi thông", "Bốn đôi thông" };
    public KieuBoTienLen Kieu { get; }
    public BaiTay LaCaoNhat { get; }
    public int SoLa { get; }
    public ulong MatNa { get; }
    public string Ten => tenBo[(int)Kieu];

    private BoTienLen(KieuBoTienLen kieu, BaiTay laCaoNhat, int soLa, ulong matNa)
    {
        Kieu = kieu;
        LaCaoNhat = laCaoNhat;
        SoLa = soLa;
        MatNa = matNa;
    }

    public static BoTienLen NhanDien(IReadOnlyList<BaiTay> bai)
    {
        if (bai.Count == 0) return null;

        Span<int> dem = stackalloc int[15];
        dem.Clear();
        int nhoNhat = 15;
        BaiTay caoNhat = bai[0];
        ulong matNa = 0;
        foreach (BaiTay la in bai)
        {
            ulong bit = 1UL << la.Id;
            if ((matNa & bit) != 0) return null;
            matNa |= bit;
            dem[la.So]++;
            nhoNhat = Math.Min(nhoNhat, la.So);
            if (la.ThuTuTienLen > caoNhat.ThuTuTienLen) caoNhat = la;
        }

        int soLa = bai.Count;
        KieuBoTienLen kieu;
        if (soLa == 1) kieu = KieuBoTienLen.Le;
        else if (soLa == 2 && dem[caoNhat.So] == 2) kieu = KieuBoTienLen.Doi;
        else if (soLa == 3 && dem[caoNhat.So] == 3) kieu = KieuBoTienLen.Sam;
        else if (soLa == 4 && dem[caoNhat.So] == 4) kieu = KieuBoTienLen.TuQuy;
        else
        {
            if (dem[2] > 0 || soLa < 3) return null;

            int doDai = caoNhat.So - nhoNhat + 1;
            if (doDai == soLa) kieu = KieuBoTienLen.Sanh;
            else if (doDai == 3 && soLa == 6) kieu = KieuBoTienLen.BaDoiThong;
            else if (doDai == 4 && soLa == 8) kieu = KieuBoTienLen.BonDoiThong;
            else return null;

            int soLaMoiSo = soLa / doDai;
            for (int so = nhoNhat; so <= caoNhat.So; so++)
                if (dem[so] != soLaMoiSo) return null;
        }

        return new BoTienLen(kieu, caoNhat, soLa, matNa);
    }

    public bool ChanDuoc(BoTienLen truoc)
    {
        if (truoc == null) return true;
        if (Kieu == truoc.Kieu && SoLa == truoc.SoLa)
            return LaCaoNhat.ThuTuTienLen > truoc.LaCaoNhat.ThuTuTienLen;

        bool chanMotHeo = truoc.Kieu == KieuBoTienLen.Le && truoc.LaCaoNhat.So == 2;
        bool chanDoiHeo = truoc.Kieu == KieuBoTienLen.Doi && truoc.LaCaoNhat.So == 2;
        switch (Kieu)
        {
            case KieuBoTienLen.BaDoiThong:
                return chanMotHeo;
            case KieuBoTienLen.TuQuy:
                return chanMotHeo || chanDoiHeo || truoc.Kieu == KieuBoTienLen.BaDoiThong;
            case KieuBoTienLen.BonDoiThong:
                return chanMotHeo || chanDoiHeo || truoc.Kieu == KieuBoTienLen.BaDoiThong ||
                       truoc.Kieu == KieuBoTienLen.TuQuy;
            default:
                return false;
        }
    }
}

internal sealed class VanTienLen
{
    private readonly IReadOnlyList<string> tenGhe;
    private const int SoLaMoiGhe = 13;
    private static readonly int idBaBich = new BaiTay(3, 0).Id;
    private static readonly ulong baBich = 1UL << idBaBich;
    private readonly List<BaiTay>[] tay;
    private readonly List<BoTienLen>[] boCuaBot;
    private readonly bool[] boVong;
    private IReadOnlyList<BaiTay> baiTrenBan = Array.Empty<BaiTay>();
    private BoTienLen boTrenBan;

    public int SoGhe => tay.Length;
    public int Luot { get; private set; }
    public int NguoiThang { get; private set; } = -1;
    public int NguoiDanhCuoi { get; private set; } = -1;
    public string HanhDongCuoi { get; private set; }
    public bool CanBaBich { get; private set; }
    public bool KetThuc => NguoiThang >= 0;
    public bool CoTheBoLuot => !KetThuc && boTrenBan != null;
    public IReadOnlyList<BaiTay> BaiTrenBan => baiTrenBan;

    public VanTienLen(Random ngauNhien, int nguoiThangVanTruoc, IReadOnlyList<string> tenGhe = null)
    {
        this.tenGhe = tenGhe;
        int soGhe = tenGhe?.Count ?? 4;
        if (soGhe < 2 || soGhe > 4) throw new ArgumentOutOfRangeException(nameof(tenGhe));
        if (nguoiThangVanTruoc < -1 || nguoiThangVanTruoc >= soGhe)
            throw new ArgumentOutOfRangeException(nameof(nguoiThangVanTruoc));
        tay = new List<BaiTay>[soGhe];
        boCuaBot = new List<BoTienLen>[soGhe];
        boVong = new bool[soGhe];

        CanBaBich = nguoiThangVanTruoc < 0;
        List<BaiTay> boBai = BaiTay.XaoBoBai(ngauNhien);
        int soLaChia = soGhe * SoLaMoiGhe;
        if (CanBaBich)
        {
            // Khi còn bài dư, bảo đảm 3 bích có mặt trong ván mở bàn.
            int viTri = boBai.FindIndex(la => la.Id == idBaBich);
            if (viTri >= soLaChia)
            {
                int dich = ngauNhien.Next(soLaChia);
                (boBai[dich], boBai[viTri]) = (boBai[viTri], boBai[dich]);
            }
        }
        for (int i = 0; i < SoGhe; i++)
        {
            tay[i] = boBai.GetRange(i * SoLaMoiGhe, SoLaMoiGhe);
            tay[i].Sort((a, b) => a.ThuTuTienLen.CompareTo(b.ThuTuTienLen));
            if (i != 0) boCuaBot[i] = TimCacBo(tay[i]);
        }

        Luot = CanBaBich ? Array.FindIndex(tay, bai => (baBich & (1UL << bai[0].Id)) != 0)
                         : nguoiThangVanTruoc;
        HanhDongCuoi = TenGhe(Luot) + (CanBaBich ? " mở ván bằng bộ có 3♠." : " mở ván vì thắng ván trước.");
    }

    public string TenGhe(int ghe) => tenGhe?[ghe] ?? (ghe == 0 ? "Bạn" : "Bot " + ghe);
    public IReadOnlyList<BaiTay> BaiTrenTay(int ghe) => tay[ghe];
    public bool DaBoVong(int ghe) => boVong[ghe];
    public bool CoTheDanh(BoTienLen bo) => !KetThuc && bo != null &&
        (!CanBaBich || (bo.MatNa & baBich) != 0) && bo.ChanDuoc(boTrenBan);

    public bool Danh(IReadOnlyList<BaiTay> bai)
    {
        BoTienLen bo = BoTienLen.NhanDien(bai);
        if (!CoTheDanh(bo) || bai.Any(la => !tay[Luot].Contains(la))) return false;

        int ghe = Luot;
        tay[ghe].RemoveAll(la => (bo.MatNa & (1UL << la.Id)) != 0);
        if (ghe != 0) boCuaBot[ghe].RemoveAll(cach => (cach.MatNa & bo.MatNa) != 0);
        boTrenBan = bo;
        baiTrenBan = bai.OrderBy(la => la.ThuTuTienLen).ToArray();
        NguoiDanhCuoi = ghe;
        CanBaBich = false;
        HanhDongCuoi = TenGhe(ghe) + " đánh " + bo.Ten.ToLowerInvariant() + ".";
        if (tay[ghe].Count == 0)
            NguoiThang = ghe;
        else
            SangLuotSau();
        return true;
    }

    public bool BoLuot()
    {
        if (!CoTheBoLuot) return false;

        boVong[Luot] = true;
        HanhDongCuoi = TenGhe(Luot) + " bỏ lượt.";
        SangLuotSau();
        return true;
    }

    public void LuotBot()
    {
        if (KetThuc || Luot == 0) return;

        BoTienLen chon = boCuaBot[Luot].Where(CoTheDanh)
            .OrderByDescending(bo => bo.SoLa == tay[Luot].Count)
            .ThenByDescending(bo => boTrenBan == null ? bo.SoLa : 0)
            .ThenBy(bo => boTrenBan != null && bo.Kieu != boTrenBan.Kieu)
            .ThenBy(bo => bo.LaCaoNhat.ThuTuTienLen)
            .FirstOrDefault();

        if (chon == null)
            BoLuot();
        else
            Danh(tay[Luot].Where(la => (chon.MatNa & (1UL << la.Id)) != 0).ToArray());
    }

    private void SangLuotSau()
    {
        do { Luot = (Luot + 1) % SoGhe; } while (boVong[Luot]);

        if (Luot == NguoiDanhCuoi)
        {
            Array.Clear(boVong, 0, SoGhe);
            boTrenBan = null;
            baiTrenBan = Array.Empty<BaiTay>();
            HanhDongCuoi = "Vòng mới. " + TenGhe(Luot) + " được mở bài.";
        }
    }

    private static List<BoTienLen> TimCacBo(List<BaiTay> bai)
    {
        var cacBo = new List<BoTienLen>();
        var chon = new List<BaiTay>(bai.Count);
        for (int matNa = 1; matNa < (1 << bai.Count); matNa++)
        {
            chon.Clear();
            for (int i = 0; i < bai.Count; i++)
                if ((matNa & (1 << i)) != 0) chon.Add(bai[i]);

            BoTienLen bo = BoTienLen.NhanDien(chon);
            if (bo != null) cacBo.Add(bo);
        }
        return cacBo;
    }
}
