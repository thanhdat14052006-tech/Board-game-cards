using UnityEngine;

public sealed class CaiDatTroChoi
{
    public float DoTreBot { get; }
    public float DoTreHoUno { get; }
    public float AmLuong { get; }
    public AudioClip NhacNen { get; }
    public float AmLuongNhacNen { get; }

    public CaiDatTroChoi(float doTreBot, float doTreHoUno, float amLuong, AudioClip nhacNen, float amLuongNhacNen)
    {
        DoTreBot = doTreBot;
        DoTreHoUno = doTreHoUno;
        AmLuong = amLuong;
        NhacNen = nhacNen;
        AmLuongNhacNen = amLuongNhacNen;
    }
}
