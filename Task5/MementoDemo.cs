namespace Lab4.Task5;

public static class MementoDemo
{
    public static void Run(TextWriter output)
    {
        var editor = new TextEditor("Hello");

        output.WriteLine($"Initial: {editor.CurrentText}");

        editor.Save();
        editor.AppendText(", world");
        editor.Save();
        output.WriteLine($"After change: {editor.CurrentText}");

        editor.AppendText("!!!");
        output.WriteLine($"After second change: {editor.CurrentText}");

        editor.Undo();
        output.WriteLine($"After undo: {editor.CurrentText}");
    }
}