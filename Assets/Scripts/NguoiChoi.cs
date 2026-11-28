using System.Collections.Generic;

public class NguoiChoi
{
    public string Ten { get; }
    public List<LaBai> BaiTrenTay { get; } = new List<LaBai>();

    public NguoiChoi(string ten)
    {
        Ten = ten;
    }

    public void NhanBai(LaBai la)
    {
        if (la != null) BaiTrenTay.Add(la);
    }

    public List<LaBai> LayBaiCoTheDanh(LaBai laTrenCung, MauBai mauHienTai)
    {
        List<LaBai> ketQua = new List<LaBai>();
        foreach (var la in BaiTrenTay)
        {
            if (la.CoTheDanhLenTren(laTrenCung, mauHienTai))
                ketQua.Add(la);
        }
        return ketQua;
    }

    public void DanhBai(LaBai la)
    {
        BaiTrenTay.Remove(la);
    }

    public bool DaHetBai => BaiTrenTay.Count == 0;
}