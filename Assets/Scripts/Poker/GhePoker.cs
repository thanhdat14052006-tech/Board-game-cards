using System.Collections.Generic;
using System.Linq;

public sealed class GhePoker : GheCoTay<LaBaiTay>
{
    public int Chip { get; private set; }
    public int CuocVong { get; private set; }
    public bool DaBo { get; private set; }
    public bool CanDi { get; private set; }
    public DiemPoker Diem { get; private set; }

    public GhePoker(NguoiChoi nguoi) : base(nguoi) { }

    public void NapChip(int soChip)
    {
        Chip = soChip;
        CanDi = true;
    }

    public void DatCuoc(int soChip)
    {
        Chip -= soChip;
        CuocVong += soChip;
    }

    public void NhanChip(int soChip) => Chip += soChip;

    public void BoBai() => DaBo = true;

    public void DaHanhDong() => CanDi = false;

    public void PhaiHanhDongLai() => CanDi = !DaBo;

    public void BatDauVongCuocMoi()
    {
        CuocVong = 0;
        CanDi = !DaBo;
    }

    public void TinhDiem(IEnumerable<LaBaiTay> baiChung)
        => Diem = DiemPoker.TotNhat(BaiTrenTay.Concat(baiChung).ToArray());
}
