string wizard = "Mithrandir";

wizard[0].Dump();
wizard["dir"].Dump();

public static class StringExtensions
{
    extension(string text)
    {
        public int this[string value] => text.IndexOf(value);
    }
}
