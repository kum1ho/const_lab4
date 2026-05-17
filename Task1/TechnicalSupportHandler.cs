namespace Lab4.Task1;

public sealed class TechnicalSupportHandler : SupportHandler
{
    public override string LevelName => "Level 3 support";

    protected override bool CanHandle(TextReader input, TextWriter output)
    {
        if (!AskYesNo(input, output, "Is your issue about device setup, software errors, or network problems?"))
        {
            return false;
        }

        output.WriteLine("Technical issue accepted by Level 3 support.");
        return true;
    }
}