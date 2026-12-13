using System;
using System.Collections.Generic;

public sealed class BoBai52 : BoBai<LaBaiTay>
{
    public BoBai52(Random ngauNhien = null) : base(TaoBo(), ngauNhien) { }

    private static IEnumerable<LaBaiTay> TaoBo()
    {
        for (int so = 2; so <= 14; so++)
            foreach (ChatBai chat in Enum.GetValues(typeof(ChatBai)))
                yield return new LaBaiTay(so, chat);
    }
}
