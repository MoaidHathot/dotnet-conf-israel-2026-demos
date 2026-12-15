#:property OutputType=Library

namespace Palantir;

public static class Stone
{
    public static string Gaze(string who)
        => $"{who} looks into the Palantir... and sees the Eye of Sauron!";

    internal static string Secret
        => "Saruman has been corrupted";
}
