using System;
using System.Collections.Generic;
using System.Linq;

internal enum NuocPoker { Theo, To, Bo }

internal sealed class VanPoker
{
    public const int ChipBanDau = 300;
    private const int CuocLon = 10;
    private const int GioiHanMucCuoc = 4;

    private readonly Random ngauNhien;
    private readonly IReadOnlyList<string> tenGhe;
    private readonly List<BaiTay> boBai;
    private readonly List<BaiTay> baiChung = new List<BaiTay>();
    private readonly List<int> nguoiThang = new List<int>();
    private readonly BaiTay[][] baiRieng;
    private readonly int[] chip;
    private readonly int[] cuocVong;
    private readonly int[] diem;
    private readonly bool[] daBo;
    private readonly bool[] canDi;
    private int viTriBoBai;
    private int cuocCaoNhat;
    private int soMucCuoc;

    public int SoGhe => chip.Length;
    public int NguoiChia { get; }
    public int NguoiCuocNho => SoGhe == 2 ? NguoiChia : GheSau(NguoiChia);
    public int NguoiCuocLon => GheSau(NguoiCuocNho);
    public int Luot { get; private set; }
    public int Vong { get; private set; }
    public int Pot { get; private set; }
    public bool LatBai { get; private set; }
    public string HanhDongCuoi { get; private set; }
    public bool KetThuc => nguoiThang.Count > 0;
    public int CanTheo => KetThuc ? 0 : cuocCaoNhat - cuocVong[Luot];
    public int MucTo => Vong < 2 ? CuocLon : CuocLon * 2;
    public bool CoTheTo => !KetThuc && soMucCuoc < GioiHanMucCuoc;
    public IReadOnlyList<BaiTay> BaiChung => baiChung;
    public IReadOnlyList<int> NguoiThang => nguoiThang;

    public VanPoker(Random ngauNhien, int nguoiChia, IReadOnlyList<string> tenGhe = null)
    {
        this.ngauNhien = ngauNhien;
        this.tenGhe = tenGhe;
        int soGhe = tenGhe?.Count ?? 4;
        if (soGhe < 2 || soGhe > 4) throw new ArgumentOutOfRangeException(nameof(tenGhe));
        if (nguoiChia < 0 || nguoiChia >= soGhe) throw new ArgumentOutOfRangeException(nameof(nguoiChia));
        baiRieng = new BaiTay[soGhe][];
        chip = new int[soGhe];
        cuocVong = new int[soGhe];
        diem = new int[soGhe];
        daBo = new bool[soGhe];
        canDi = new bool[soGhe];
        NguoiChia = nguoiChia;
        boBai = BaiTay.XaoBoBai(ngauNhien);

        // Mỗi ván nạp lại đủ chip cho mức cược cố định tối đa của cả bốn vòng.
        for (int i = 0; i < SoGhe; i++)
        {
            chip[i] = ChipBanDau;
            baiRieng[i] = new BaiTay[2];
            canDi[i] = true;
        }
        for (int la = 0; la < 2; la++)
            for (int i = 1; i <= SoGhe; i++)
                baiRieng[(NguoiChia + i) % SoGhe][la] = Rut();

        DatCuoc(NguoiCuocNho, CuocLon / 2);
        DatCuoc(NguoiCuocLon, CuocLon);
        cuocCaoNhat = CuocLon;
        soMucCuoc = 1;
        Luot = GheSau(NguoiCuocLon);
        HanhDongCuoi = "Đã đặt mù nhỏ 5 và mù lớn 10.";
    }

    public string TenGhe(int ghe) => tenGhe?[ghe] ?? (ghe == 0 ? "Bạn" : "Bot " + ghe);
    public int GheSau(int ghe) => (ghe + 1) % SoGhe;
    public int Chip(int ghe) => chip[ghe];
    public int CuocVong(int ghe) => cuocVong[ghe];
    public bool DaBo(int ghe) => daBo[ghe];
    public IReadOnlyList<BaiTay> BaiRieng(int ghe) => baiRieng[ghe];
    public string TenHang(int ghe) => HangBaiPoker.Ten(diem[ghe]);

    public bool HanhDong(NuocPoker nuoc)
    {
        if (KetThuc) return false;

        int ghe = Luot;
        int theo = CanTheo;
        switch (nuoc)
        {
            case NuocPoker.Bo:
                daBo[ghe] = true;
                HanhDongCuoi = TenGhe(ghe) + " bỏ bài.";
                break;
            case NuocPoker.Theo:
                DatCuoc(ghe, theo);
                HanhDongCuoi = TenGhe(ghe) + (theo == 0 ? " xem." : " theo " + theo + " chip.");
                break;
            case NuocPoker.To:
                if (!CoTheTo) return false;
                DatCuoc(ghe, theo + MucTo);
                HanhDongCuoi = TenGhe(ghe) + (cuocCaoNhat == 0 ? " cược " : " tố lên ") + cuocVong[ghe] + " chip.";
                cuocCaoNhat = cuocVong[ghe];
                soMucCuoc++;
                for (int i = 0; i < SoGhe; i++) canDi[i] = !daBo[i];
                break;
            default:
                return false;
        }
        canDi[ghe] = false;

        if (daBo.Count(bo => !bo) == 1)
        {
            int conLai = Array.FindIndex(daBo, bo => !bo);
            int cuocDoiThu = 0;
            for (int i = 0; i < SoGhe; i++)
                if (i != conLai) cuocDoiThu = Math.Max(cuocDoiThu, cuocVong[i]);

            int chipHoan = Math.Max(0, cuocVong[conLai] - cuocDoiThu);
            chip[conLai] += chipHoan;
            Pot -= chipHoan;
            TraPot(false);
        }
        else if (!canDi.Any(can => can))
        {
            SangVongSau();
        }
        else
        {
            ChuyenLuot(ghe);
        }
        return true;
    }

    public void LuotBot()
    {
        if (KetThuc || Luot == 0) return;

        IReadOnlyList<BaiTay> tay = BaiRieng(Luot);
        const int hangMotDoi = 1 << 20;
        const int hangHaiDoi = 2 << 20;
        int sucManh;
        if (Vong == 0)
        {
            bool doi = tay[0].So == tay[1].So;
            sucManh = doi || (Math.Min(tay[0].So, tay[1].So) >= 10) ? 2
                : Math.Max(tay[0].So, tay[1].So) >= 10 || tay[0].Chat == tay[1].Chat ? 1 : 0;
        }
        else
        {
            int diemTay = HangBaiPoker.TotNhat(tay.Concat(baiChung).ToArray());
            sucManh = diemTay >= hangHaiDoi ? 2 : diemTay >= hangMotDoi ? 1 : 0;
        }

        double xacSuat = ngauNhien.NextDouble();
        if (CoTheTo && xacSuat < (sucManh == 2 ? 0.27 : 0.04))
            HanhDong(NuocPoker.To);
        else if (CanTheo > 0 && xacSuat > (sucManh == 0 ? 0.65 : 0.94))
            HanhDong(NuocPoker.Bo);
        else
            HanhDong(NuocPoker.Theo);
    }

    private BaiTay Rut() => boBai[viTriBoBai++];

    private void DatCuoc(int ghe, int soChip)
    {
        chip[ghe] -= soChip;
        cuocVong[ghe] += soChip;
        Pot += soChip;
    }

    private void ChuyenLuot(int sauGhe)
    {
        Luot = GheSau(sauGhe);
        while (!canDi[Luot]) Luot = GheSau(Luot);
    }

    private void SangVongSau()
    {
        if (Vong == 3)
        {
            TraPot(true);
            return;
        }

        Vong++;
        Rut(); // Bỏ một lá trước khi lật bài chung.
        int soLa = Vong == 1 ? 3 : 1;
        for (int i = 0; i < soLa; i++) baiChung.Add(Rut());

        cuocCaoNhat = 0;
        soMucCuoc = 0;
        Array.Clear(cuocVong, 0, SoGhe);
        for (int i = 0; i < SoGhe; i++) canDi[i] = !daBo[i];
        ChuyenLuot(NguoiChia);
    }

    private void TraPot(bool latBai)
    {
        LatBai = latBai;
        int totNhat = -1;
        // Nếu pot chia lẻ, ưu tiên ghế đầu tiên sau người chia.
        for (int i = 1; i <= SoGhe; i++)
        {
            int ghe = (NguoiChia + i) % SoGhe;
            if (daBo[ghe]) continue;

            if (latBai) diem[ghe] = HangBaiPoker.TotNhat(baiRieng[ghe].Concat(baiChung).ToArray());
            if (diem[ghe] > totNhat)
            {
                totNhat = diem[ghe];
                nguoiThang.Clear();
            }
            if (diem[ghe] == totNhat) nguoiThang.Add(ghe);
        }

        int chiaDeu = Pot / nguoiThang.Count;
        int du = Pot % nguoiThang.Count;
        for (int i = 0; i < nguoiThang.Count; i++)
            chip[nguoiThang[i]] += chiaDeu + (i < du ? 1 : 0);

        Luot = -1;
    }
}
