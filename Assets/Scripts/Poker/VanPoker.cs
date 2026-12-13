using System;
using System.Collections.Generic;
using System.Linq;

public enum NuocPoker { Theo, To, Bo }

public sealed class VanPoker : VanBai<GhePoker>
{
    public const int ChipBanDau = 300;
    private const int CuocLon = 10;
    private const int GioiHanMucCuoc = 4;

    private readonly Random ngauNhien;
    private readonly BoBai52 boBai;
    private readonly List<LaBaiTay> baiChung = new List<LaBaiTay>();
    private readonly List<int> nguoiThang = new List<int>();
    private int cuocCaoNhat;
    private int soMucCuoc;

    public VanPoker(Random ngauNhien, int nguoiChia, IReadOnlyList<NguoiChoi> nguoiChoi = null)
        : base(nguoiChoi ?? NguoiChoi.TaoBanMacDinh(), nguoi => new GhePoker(nguoi))
    {
        if (nguoiChia < 0 || nguoiChia >= SoGhe) throw new ArgumentOutOfRangeException(nameof(nguoiChia));

        this.ngauNhien = ngauNhien;
        NguoiChia = nguoiChia;
        boBai = new BoBai52(ngauNhien);

        foreach (GhePoker nguoi in DanhSachGhe)
            nguoi.NapChip(ChipBanDau);

        for (int la = 0; la < 2; la++)
            for (int i = 1; i <= SoGhe; i++)
                DanhSachGhe[(NguoiChia + i) % SoGhe].NhanBai(boBai.Rut());

        DatCuoc(DanhSachGhe[NguoiCuocNho], CuocLon / 2);
        DatCuoc(DanhSachGhe[NguoiCuocLon], CuocLon);
        cuocCaoNhat = CuocLon;
        soMucCuoc = 1;
        Luot = GheSau(NguoiCuocLon);
        GhiNhan("Đã đặt mù nhỏ 5 và mù lớn 10.");
    }

    public int NguoiChia { get; }
    public int NguoiCuocNho => SoGhe == 2 ? NguoiChia : GheSau(NguoiChia);
    public int NguoiCuocLon => GheSau(NguoiCuocNho);
    public int Vong { get; private set; }
    public int Pot { get; private set; }
    public bool LatBai { get; private set; }
    public override bool KetThuc => nguoiThang.Count > 0;
    public int CanTheo => KetThuc ? 0 : cuocCaoNhat - GheHienTai.CuocVong;
    public int MucTo => Vong < 2 ? CuocLon : CuocLon * 2;
    public bool CoTheTo => !KetThuc && soMucCuoc < GioiHanMucCuoc;
    public IReadOnlyList<LaBaiTay> BaiChung => baiChung;
    public IReadOnlyList<int> NguoiThang => nguoiThang;

    public bool HanhDong(NuocPoker nuoc)
    {
        if (KetThuc) return false;

        GhePoker nguoi = GheHienTai;
        int theo = CanTheo;
        switch (nuoc)
        {
            case NuocPoker.Bo:
                nguoi.BoBai();
                GhiNhan(nguoi.Ten + " bỏ bài.");
                break;
            case NuocPoker.Theo:
                DatCuoc(nguoi, theo);
                GhiNhan(nguoi.Ten + (theo == 0 ? " xem." : " theo " + theo + " chip."));
                break;
            case NuocPoker.To:
                if (!CoTheTo) return false;
                DatCuoc(nguoi, theo + MucTo);
                GhiNhan(nguoi.Ten + (cuocCaoNhat == 0 ? " cược " : " tố lên ") + nguoi.CuocVong + " chip.");
                cuocCaoNhat = nguoi.CuocVong;
                soMucCuoc++;
                foreach (GhePoker n in DanhSachGhe) n.PhaiHanhDongLai();
                break;
            default:
                return false;
        }
        nguoi.DaHanhDong();

        List<GhePoker> conLai = DanhSachGhe.Where(n => !n.DaBo).ToList();
        if (conLai.Count == 1)
        {
            GhePoker nguoiConLai = conLai[0];
            int cuocDoiThu = 0;
            foreach (GhePoker n in DanhSachGhe)
                if (n != nguoiConLai) cuocDoiThu = Math.Max(cuocDoiThu, n.CuocVong);

            int chipHoan = Math.Max(0, nguoiConLai.CuocVong - cuocDoiThu);
            nguoiConLai.NhanChip(chipHoan);
            Pot -= chipHoan;
            TraPot(false);
        }
        else if (!DanhSachGhe.Any(n => n.CanDi))
        {
            SangVongSau();
        }
        else
        {
            ChuyenLuot(Luot);
        }

        BaoThayDoi();
        return true;
    }

    protected override void XuLyLuotBot()
    {
        IReadOnlyList<LaBaiTay> tay = GheHienTai.BaiTrenTay;
        int sucManh;
        if (Vong == 0)
        {
            bool doi = tay[0].So == tay[1].So;
            if (doi || Math.Min(tay[0].So, tay[1].So) >= 10) sucManh = 2;
            else if (Math.Max(tay[0].So, tay[1].So) >= 10 || tay[0].Chat == tay[1].Chat) sucManh = 1;
            else sucManh = 0;
        }
        else
        {
            DiemPoker diemTay = DiemPoker.TotNhat(tay.Concat(baiChung).ToArray());
            sucManh = diemTay.Hang >= HangPoker.HaiDoi ? 2 : diemTay.Hang >= HangPoker.MotDoi ? 1 : 0;
        }

        double xacSuat = ngauNhien.NextDouble();
        if (CoTheTo && xacSuat < (sucManh == 2 ? 0.27 : 0.04))
            HanhDong(NuocPoker.To);
        else if (CanTheo > 0 && xacSuat > (sucManh == 0 ? 0.65 : 0.94))
            HanhDong(NuocPoker.Bo);
        else
            HanhDong(NuocPoker.Theo);
    }

    private void DatCuoc(GhePoker nguoi, int soChip)
    {
        nguoi.DatCuoc(soChip);
        Pot += soChip;
        if (soChip > 0) PhatAmThanh(HanhDongAmThanh.DanhBai);
    }

    private void ChuyenLuot(int sauGhe)
    {
        Luot = GheSau(sauGhe);
        while (!DanhSachGhe[Luot].CanDi) Luot = GheSau(Luot);
    }

    private void SangVongSau()
    {
        if (Vong == 3)
        {
            TraPot(true);
            return;
        }

        Vong++;
        boBai.Rut();
        int soLa = Vong == 1 ? 3 : 1;
        for (int i = 0; i < soLa; i++) baiChung.Add(boBai.Rut());
        PhatAmThanh(HanhDongAmThanh.RutBai);

        cuocCaoNhat = 0;
        soMucCuoc = 0;
        foreach (GhePoker nguoi in DanhSachGhe) nguoi.BatDauVongCuocMoi();
        ChuyenLuot(NguoiChia);
    }

    private void TraPot(bool latBai)
    {
        LatBai = latBai;
        DiemPoker totNhat = default;
        bool daCoNguoi = false;
        for (int i = 1; i <= SoGhe; i++)
        {
            int ghe = (NguoiChia + i) % SoGhe;
            GhePoker nguoi = DanhSachGhe[ghe];
            if (nguoi.DaBo) continue;

            if (latBai) nguoi.TinhDiem(baiChung);
            if (!daCoNguoi || nguoi.Diem > totNhat)
            {
                daCoNguoi = true;
                totNhat = nguoi.Diem;
                nguoiThang.Clear();
            }
            if (nguoi.Diem == totNhat) nguoiThang.Add(ghe);
        }

        int chiaDeu = Pot / nguoiThang.Count;
        int du = Pot % nguoiThang.Count;
        for (int i = 0; i < nguoiThang.Count; i++)
            DanhSachGhe[nguoiThang[i]].NhanChip(chiaDeu + (i < du ? 1 : 0));

        PhatAmThanhKetQua(nguoiThang.Select(ghe => DanhSachGhe[ghe]).ToArray());
        Luot = -1;
    }
}