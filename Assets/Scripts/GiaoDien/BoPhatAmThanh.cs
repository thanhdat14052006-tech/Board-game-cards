using System.Collections.Generic;
using UnityEngine;

public sealed class BoPhatAmThanh
{
    private readonly AudioSource nguon;
    private readonly float amLuong;
    private readonly Dictionary<HanhDongAmThanh, AudioClip> kho = new Dictionary<HanhDongAmThanh, AudioClip>();

    public BoPhatAmThanh(GameObject chu, float amLuong)
    {
        this.amLuong = amLuong;
        nguon = chu.AddComponent<AudioSource>();
        nguon.playOnAwake = false;
    }

    public void Phat(HanhDongAmThanh suKien)
    {
        if (!kho.TryGetValue(suKien, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("Sounds/" + suKien);
            kho.Add(suKien, clip);
        }
        if (clip != null) nguon.PlayOneShot(clip, amLuong);
    }

    public void Dung() => nguon.Stop();
}
