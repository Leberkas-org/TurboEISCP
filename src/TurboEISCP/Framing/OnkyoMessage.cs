namespace TurboEISCP.Framing;

internal record OnkyoMessage(string Code, string Parameter)
{
    public const int CodeLength = 3;

    public static OnkyoMessage Parse(string body)
    {
        if (body.Length < CodeLength)
            return new OnkyoMessage(body, "");

        return new OnkyoMessage(
            body[..CodeLength],
            body[CodeLength..]);
    }
}
