namespace Lab4.Task1;

public abstract class SupportHandler
{
    private SupportHandler? _next;

    public abstract string LevelName { get; }

    public SupportHandler SetNext(SupportHandler next)
    {
        _next = next;
        return next;
    }

    public SupportHandler? Handle(TextReader input, TextWriter output)
    {
        if (CanHandle(input, output))
        {
            return this;
        }

        return _next?.Handle(input, output);
    }

    protected abstract bool CanHandle(TextReader input, TextWriter output);

    protected static bool AskYesNo(TextReader input, TextWriter output, string question)
    {
        while (true)
        {
            output.Write($"{question} [y/n]: ");
            var answer = input.ReadLine();

            if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(answer, "n", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(answer, "no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            output.WriteLine("Please answer with y or n.");
        }
    }
}