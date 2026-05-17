namespace Lab4.Task3;

public sealed class HtmlElement
{
    private readonly Dictionary<string, List<Action<HtmlEventArgs>>> _listeners = new(StringComparer.OrdinalIgnoreCase);

    public HtmlElement(string tagName, string? textContent = null)
    {
        TagName = tagName;
        TextContent = textContent;
    }

    public string TagName { get; }

    public string? TextContent { get; set; }

    public List<HtmlElement> Children { get; } = new();

    public Dictionary<string, string> Attributes { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void SetAttribute(string name, string value)
    {
        Attributes[name] = value;
    }

    public void AppendChild(HtmlElement child)
    {
        Children.Add(child);
    }

    public void AddEventListener(string eventName, Action<HtmlEventArgs> handler)
    {
        if (!_listeners.TryGetValue(eventName, out var handlers))
        {
            handlers = new List<Action<HtmlEventArgs>>();
            _listeners[eventName] = handlers;
        }

        handlers.Add(handler);
    }

    public void Trigger(string eventName)
    {
        if (!_listeners.TryGetValue(eventName, out var handlers))
        {
            return;
        }

        var args = new HtmlEventArgs(eventName, this);
        foreach (var handler in handlers)
        {
            handler(args);
        }
    }

    public string Render(int indentation = 0)
    {
        var indent = new string(' ', indentation);
        var attributes = Attributes.Count == 0
            ? string.Empty
            : " " + string.Join(" ", Attributes.Select(attribute => $"{attribute.Key}=\"{attribute.Value}\""));

        if (Children.Count == 0 && string.IsNullOrWhiteSpace(TextContent))
        {
            return $"{indent}<{TagName}{attributes} />";
        }

        var inner = new List<string>();
        if (!string.IsNullOrWhiteSpace(TextContent))
        {
            inner.Add($"{indent}  {TextContent}");
        }

        inner.AddRange(Children.Select(child => child.Render(indentation + 2)));

        return $"{indent}<{TagName}{attributes}>\n{string.Join("\n", inner)}\n{indent}</{TagName}>";
    }
}