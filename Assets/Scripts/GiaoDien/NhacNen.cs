using UnityEngine;

public sealed class TrinhPhatNhacNen
{
    private readonly AudioSource nguon;

    public TrinhPhatNhacNen(GameObject chu, AudioClip nhacNen, float amLuongNhacNen)
    {
        if (nhacNen == null) nhacNen = Resources.Load<AudioClip>("Sounds/NhacNen");
        if (nhacNen == null)
        {
            Debug.LogWarning("Chưa có nhạc nền: kéo clip vào GiaoDien > Nhac Nen hoặc đặt Resources/Sounds/NhacNen.");
            return;
        }

        nguon = chu.AddComponent<AudioSource>();
        nguon.clip = nhacNen;
        nguon.loop = true;          // lặp vô hạn
        nguon.volume = amLuongNhacNen;
        nguon.playOnAwake = false;
        nguon.spatialBlend = 0f;    // 2D
        nguon.Play();
    }
}
