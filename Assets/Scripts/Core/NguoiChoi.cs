using System.Collections.Generic;

public abstract class NguoiChoi
{
    public string Ten { get; }

    protected NguoiChoi(string ten)
    {
        Ten = ten;
    }

    public abstract bool LaNguoiThat { get; }

    public abstract HanhDongAmThanh AmThanhKhiThang { get; }

    public override string ToString() => Ten;

    public static IReadOnlyList<NguoiChoi> TaoBanMacDinh(int soGhe = 4)
    {
        var ds = new List<NguoiChoi> { new NguoiThat("Bạn") };
        for (int i = 1; i < soGhe; i++) ds.Add(new MayChoi("Bot " + i));
        return ds;
    }
}

public sealed class NguoiThat : NguoiChoi
{
    public NguoiThat(string ten) : base(ten) { }

    public override bool LaNguoiThat => true;
    public override HanhDongAmThanh AmThanhKhiThang => HanhDongAmThanh.Thang;
}

public sealed class MayChoi : NguoiChoi
{
    public MayChoi(string ten) : base(ten) { }

    public override bool LaNguoiThat => false;
    public override HanhDongAmThanh AmThanhKhiThang => HanhDongAmThanh.Thua;
}
