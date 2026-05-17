namespace Lab4.Task3;

public sealed class HtmlEventArgs
{
    public HtmlEventArgs(string eventName, HtmlElement target)
    {
        EventName = eventName;
        Target = target;
    }

    public string EventName { get; }

    public HtmlElement Target { get; }
}