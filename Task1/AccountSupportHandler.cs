namespace Lab4.Task1;

public sealed class AccountSupportHandler : SupportHandler
{
    public override string LevelName => "Level 2 support";

    protected override bool CanHandle(TextReader input, TextWriter output)
    {
        if (!AskYesNo(input, output, "Is your issue about account access or password recovery?"))
        {
            return false;
        }

        output.WriteLine("Account issue accepted by Level 2 support.");
        return true;
    }
}