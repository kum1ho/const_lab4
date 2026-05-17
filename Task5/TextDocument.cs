namespace Lab4.Task5;

public sealed class TextDocument
{
    private string _text;

    public TextDocument(string text)
    {
        _text = text;
    }

    public string Text => _text;

    public void SetText(string text)
    {
        _text = text;
    }

    public void AppendText(string text)
    {
        _text += text;
    }

    public TextDocumentMemento CreateMemento()
    {
        return new TextDocumentMemento(_text);
    }

    public void Restore(TextDocumentMemento memento)
    {
        _text = memento.Text;
    }
}

public sealed record TextDocumentMemento(string Text);