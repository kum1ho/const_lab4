namespace Lab4.Task1;

public static class SupportMenu
{
    public static void RunDemo(TextWriter output, TextReader? input = null)
    {
        input ??= new StringReader("n\nn\nn\nn\nn\ny\n");

        var supportChain = BuildChain();

        while (true)
        {
            output.WriteLine("Support center menu");
            output.WriteLine("Answer the questions with y/n.");

            var handler = supportChain.Handle(input, output);
            if (handler is not null)
            {
                output.WriteLine($"Issue resolved by {handler.LevelName}.");
                break;
            }

            output.WriteLine("No level matched. Restarting the menu...\n");
        }
    }

    private static SupportHandler BuildChain()
    {
        var level1 = new BillingSupportHandler();
        var level2 = new AccountSupportHandler();
        var level3 = new TechnicalSupportHandler();
        var level4 = new EscalationSupportHandler();

        level1
            .SetNext(level2)
            .SetNext(level3)
            .SetNext(level4);

        return level1;
    }
}