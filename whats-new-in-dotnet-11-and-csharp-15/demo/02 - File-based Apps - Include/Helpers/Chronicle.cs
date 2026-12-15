#:package Humanizer.Core@2.14.1

using Humanizer;

namespace MiddleEarth;

public static class Chronicle
{
    public static string Count(string thing, int quantity)
        => thing.ToQuantity(quantity, ShowQuantityAs.Words);
}
