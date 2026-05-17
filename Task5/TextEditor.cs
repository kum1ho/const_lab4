namespace Lab4.Task5;

public sealed class TextEditor
{
    private readonly TextDocument _document;
    private readonly Stack<TextDocumentMemento> _history = new();

    public TextEditor(string initialText)
    {
        _document = new TextDocument(initialText);
        _history.Push(_document.CreateMemento());
    }

    public string CurrentText => _document.Text;

    public void SetText(string text)
    {
        _document.SetText(text);
    }

    public void AppendText(string text)
    {
        _document.AppendText(text);
    }

    public void Save()
    {
        _history.Push(_document.CreateMemento());
    }

    public bool Undo()
    {
        if (_history.Count <= 1)
        {
            return false;
        }

        _history.Pop();
        _document.Restore(_history.Peek());
        return true;
    }
}