using System;
using System.Collections.Generic;
using System.Linq;

public interface IVanBai
{
    int SoGhe { get; }
    int Luot { get; }
    bool KetThuc { get; }
    bool LaLuotNguoiThat { get; }
    string HanhDongCuoi { get; }
    string TenGhe(int ghe);
    void ChoBotDi();

    event Action ThayDoi;
    event Action<string> GhiLog;
    event Action<HanhDongAmThanh> AmThanh;
}

public abstract class VanBai<TGhe> : IVanBai where TGhe : Ghe
{
    private readonly List<TGhe> danhSachGhe = new List<TGhe>();

    public event Action ThayDoi;
    public event Action<string> GhiLog;
    public event Action<HanhDongAmThanh> AmThanh;

    public const int SoGheToiThieu = 2;
    public const int SoGheToiDa = 4;

    protected VanBai(IReadOnlyList<NguoiChoi> nguoiChoi, Func<NguoiChoi, TGhe> taoGhe)
    {
        if (nguoiChoi == null || nguoiChoi.Count < SoGheToiThieu || nguoiChoi.Count > SoGheToiDa)
            throw new ArgumentOutOfRangeException(nameof(nguoiChoi));

        foreach (NguoiChoi nguoi in nguoiChoi)
            danhSachGhe.Add(taoGhe(nguoi));
    }

    public IReadOnlyList<TGhe> DanhSachGhe => danhSachGhe;
    public int SoGhe => danhSachGhe.Count;
    public int Luot { get; protected set; }
    public string HanhDongCuoi { get; private set; }
    public abstract bool KetThuc { get; }

    public TGhe GheHienTai => danhSachGhe[Luot];
    public bool LaLuotNguoiThat => !KetThuc && Luot >= 0 && danhSachGhe[Luot].LaNguoiThat;

    public string TenGhe(int ghe) => danhSachGhe[ghe].Ten;
    public int GheSau(int ghe) => (ghe + 1) % SoGhe;

    public void ChoBotDi()
    {
        if (KetThuc || LaLuotNguoiThat) return;
        XuLyLuotBot();
    }

    protected abstract void XuLyLuotBot();

    protected void BaoThayDoi() => ThayDoi?.Invoke();

    protected void GhiNhan(string noiDung)
    {
        HanhDongCuoi = noiDung;
        GhiLog?.Invoke(noiDung);
    }

    protected void PhatAmThanh(HanhDongAmThanh suKien) => AmThanh?.Invoke(suKien);

    protected void PhatAmThanhKetQua(params TGhe[] cacGheThang)
    {
        TGhe daiDien = cacGheThang.OrderByDescending(ghe => ghe.LaNguoiThat).First();
        PhatAmThanh(daiDien.Nguoi.AmThanhKhiThang);
    }
}