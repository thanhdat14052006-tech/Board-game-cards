using UnityEngine;
using UnityEngine.EventSystems;

public sealed class GiaoDien : MonoBehaviour
{
    [SerializeField] private float doTreBot = 1.0f;
    [SerializeField] private float doTreHoUno = 2.0f;
    [SerializeField] [Range(0f, 1f)] private float amLuong = 1.0f;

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

        var boTroChoi = gameObject.AddComponent<GiaoDienBoTroChoi>();
        boTroChoi.KhoiTao(doTreBot, doTreHoUno, amLuong);
    }
}
