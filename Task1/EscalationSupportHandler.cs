namespace Lab4.Task1;

public sealed class EscalationSupportHandler : SupportHandler
{
    public override string LevelName => "Level 4 support";

    protected override bool CanHandle(TextReader input, TextWriter output)
    {
        if (!AskYesNo(input, output, "Is your issue a complaint, urgent escalation, or case review?"))
        {
            return false;
        }

        output.WriteLine("Escalation accepted by Level 4 support.");
        return true;
    }
}