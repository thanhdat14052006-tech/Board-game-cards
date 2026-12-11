using UnityEngine;

// Nhạc nền lặp liên tục cho toàn bộ trò chơi (sảnh + các bàn chơi).
// Dùng AudioSource riêng nên không bị amThanhUno.Stop() ở VeSanh() làm dừng.
public sealed partial class GiaoDienBoTroChoi
{
    private AudioSource amThanhNhacNen;

    private void KhoiTaoNhacNen(AudioClip nhacNen, float amLuongNhacNen)
    {
        if (nhacNen == null) nhacNen = Resources.Load<AudioClip>("Sounds/NhacNen");
        if (nhacNen == null)
        {
            Debug.LogWarning("Chưa có nhạc nền: kéo clip vào GiaoDien > Nhac Nen hoặc đặt Resources/Sounds/NhacNen.");
            return;
        }

        amThanhNhacNen = gameObject.AddComponent<AudioSource>();
        amThanhNhacNen.clip = nhacNen;
        amThanhNhacNen.loop = true;          // lặp vô hạn
        amThanhNhacNen.volume = amLuongNhacNen;
        amThanhNhacNen.playOnAwake = false;
        amThanhNhacNen.spatialBlend = 0f;    // 2D
        amThanhNhacNen.Play();
    }
}