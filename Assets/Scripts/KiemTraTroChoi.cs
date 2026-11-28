using System.Collections.Generic;
using UnityEngine;

public class KiemTraTroChoi : MonoBehaviour
{
    void Start()
    {
        var ten = new List<string> { "Toi", "Bot 1", "Bot 2", "Bot 3" };
        var game = new QuanLyTroChoi(ten);
        game.GhiLog = (s) => Debug.Log(s);

        game.BatDau();
        game.ChayTuDong();
    }
}