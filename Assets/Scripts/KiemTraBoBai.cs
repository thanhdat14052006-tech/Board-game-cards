using UnityEngine;

public class KiemTraBoBai : MonoBehaviour
{
    void Start()
    {
        BoBai bo = new BoBai();
        NguoiChoi toi = new NguoiChoi("Toi");

        for (int i = 0; i < 7; i++) toi.NhanBai(bo.Rut());

        Debug.Log("Con lai trong bo: " + bo.SoLa);   // phai la 101
        foreach (var la in toi.BaiTrenTay) Debug.Log("Tren tay: " + la);

        LaBai laDau = bo.Rut();
        Debug.Log("La dau tien: " + laDau);
        var danhDuoc = toi.LayBaiCoTheDanh(laDau, laDau.Mau);
        Debug.Log("Co the danh: " + danhDuoc.Count + " la");
    }
}