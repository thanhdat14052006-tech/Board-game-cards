public sealed class NguCanhGiaoDien
{
    public IDieuPhoiManHinh DieuPhoi { get; }
    public BoVeGiaoDien Ve { get; }
    public CauHinhBan CauHinh { get; }
    public CaiDatTroChoi CaiDat { get; }
    public BoPhatAmThanh AmThanh { get; }
    public System.Random NgauNhien { get; }

    public NguCanhGiaoDien(IDieuPhoiManHinh dieuPhoi, BoVeGiaoDien ve, CauHinhBan cauHinh,
        CaiDatTroChoi caiDat, BoPhatAmThanh amThanh, System.Random ngauNhien)
    {
        DieuPhoi = dieuPhoi;
        Ve = ve;
        CauHinh = cauHinh;
        CaiDat = caiDat;
        AmThanh = amThanh;
        NgauNhien = ngauNhien;
    }
}
