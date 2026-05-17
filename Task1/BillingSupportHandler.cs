namespace Lab4.Task1;

public sealed class BillingSupportHandler : SupportHandler
{
    public override string LevelName => "Level 1 support";

    protected override bool CanHandle(TextReader input, TextWriter output)
    {
        if (!AskYesNo(input, output, "Is your issue about billing, charges, or payments?"))
        {
            return false;
        }

        output.WriteLine("Billing problem accepted by Level 1 support.");
        return true;
    }
}