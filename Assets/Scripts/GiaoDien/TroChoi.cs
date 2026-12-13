using System.Collections.Generic;
using UnityEngine;

public abstract class TroChoi
{
    public abstract string Ten { get; }
    public abstract string MoTa { get; }
    public abstract Color MauChuDao { get; }
    public abstract string DuongDanAnhSanh { get; }      // ảnh poster trong Resources

    public abstract ManHinhBan TaoManHinhBan(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi);

    public abstract void VeAnhDuPhong(BoVeGiaoDien ve, Transform mat);
}

public sealed class TroChoiUno : TroChoi
{
    public override string Ten => "UNO";
    public override string MoTa => "Ghép màu và số";
    public override Color MauChuDao => MauSac.Do;
    public override string DuongDanAnhSanh => "Sanh/UNO";

    public override ManHinhBan TaoManHinhBan(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi)
        => new ManHinhUno(nguCanh, nguoiChoi);

    public override void VeAnhDuPhong(BoVeGiaoDien ve, Transform mat)
    {
        ve.VeLaUno(mat, new LaSo(MauBai.Do, 7), -46, 82, 111, 155);
        ve.VeLaUno(mat, new LaDaoChieu(MauBai.XanhDuong), 46, 67, 111, 155);
    }
}

public abstract class TroChoiBaiTay : TroChoi
{
    protected abstract LaBaiTay LaTrai { get; }
    protected abstract LaBaiTay LaPhai { get; }

    public sealed override void VeAnhDuPhong(BoVeGiaoDien ve, Transform mat)
    {
        ve.VeLaTay(mat, LaTrai, -42, 80, 106, 148, 14);
        ve.VeLaTay(mat, LaPhai, 42, 76, 106, 148, -14);
    }
}

public sealed class TroChoiPoker : TroChoiBaiTay
{
    public override string Ten => "Poker";
    public override string MoTa => "Texas Hold’em Limit";
    public override Color MauChuDao => MauSac.Vang;
    public override string DuongDanAnhSanh => "Sanh/Poker";

    protected override LaBaiTay LaTrai => new LaBaiTay(14, ChatBai.Bich);
    protected override LaBaiTay LaPhai => new LaBaiTay(13, ChatBai.Co);

    public override ManHinhBan TaoManHinhBan(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi)
        => new ManHinhPoker(nguCanh, nguoiChoi);
}

public sealed class TroChoiTienLen : TroChoiBaiTay
{
    public override string Ten => "Tiến Lên";
    public override string MoTa => "Luật miền Nam";
    public override Color MauChuDao => MauSac.Xanh;
    public override string DuongDanAnhSanh => "Sanh/TienLen";

    protected override LaBaiTay LaTrai => new LaBaiTay(3, ChatBai.Bich);
    protected override LaBaiTay LaPhai => new LaBaiTay(4, ChatBai.Co);

    public override ManHinhBan TaoManHinhBan(NguCanhGiaoDien nguCanh, IReadOnlyList<NguoiChoi> nguoiChoi)
        => new ManHinhTienLen(nguCanh, nguoiChoi);
}
