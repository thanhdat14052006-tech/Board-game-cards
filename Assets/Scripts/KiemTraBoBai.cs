using UnityEngine;

public class KiemTraBoBai : MonoBehaviour
{
    void Start()
    {
        BoBai bo = new BoBai();
        Debug.Log("So la bai: " + bo.SoLa);
    }
}