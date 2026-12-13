using UnityEngine;
using UnityEngine.EventSystems;

public sealed class GiaoDien : MonoBehaviour
{
    [SerializeField] private float doTreBot = 1.0f;
    [SerializeField] private float doTreHoUno = 2.0f;
    [SerializeField] [Range(0f, 1f)] private float amLuong = 1.0f;
    [Header("Nhạc nền")]
    [SerializeField] private AudioClip nhacNen;   
    [SerializeField] [Range(0f, 1f)] private float amLuongNhacNen = 0.4f;

    private void Start()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var heThong = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            var dauVao = heThong.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            dauVao.AssignDefaultActions();
#else
            heThong.AddComponent<StandaloneInputModule>();
#endif
        }

        var caiDat = new CaiDatTroChoi(doTreBot, doTreHoUno, amLuong, nhacNen, amLuongNhacNen);
        var boTroChoi = gameObject.AddComponent<GiaoDienBoTroChoi>();
        boTroChoi.KhoiTao(caiDat);
    }
}