using System;

public enum ChatBai { Bich, Chuon, Ro, Co }

public sealed class LaBaiTay : Bai, IEquatable<LaBaiTay>
{
    public int So { get; }
    public ChatBai Chat { get; }

    public LaBaiTay(int so, ChatBai chat)
    {
        if (so < 2 || so > 14) throw new ArgumentOutOfRangeException(nameof(so));
        So = so;
        Chat = chat;
    }

    public int Id => (So - 2) * 4 + (int)Chat;
    public ulong Bit => 1UL << Id;
    public int ThuTuTienLen => So == 2 ? 52 + (int)Chat : Id;
    public bool MauDo => Chat == ChatBai.Ro || Chat == ChatBai.Co;
    public string KyHieuChat => "♠♣♦♥"[(int)Chat].ToString();
    public string KyHieuSo => So <= 10 ? So.ToString() : "JQKA"[So - 11].ToString();

    public override string TenHienThi => KyHieuSo + KyHieuChat;

    public bool Equals(LaBaiTay khac) => khac != null && Id == khac.Id;
    public override bool Equals(object obj) => Equals(obj as LaBaiTay);
    public override int GetHashCode() => Id;
}
