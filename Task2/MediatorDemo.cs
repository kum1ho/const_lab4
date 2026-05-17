namespace Lab4.Task2;

public static class MediatorDemo
{
    public static void Run(TextWriter output)
    {
        var commandCentre = new CommandCentre(output);
        var runway = new Runway("Runway A", commandCentre);
        commandCentre.RegisterRunway(runway);

        var aircraft = new Aircraft("UIA-428", commandCentre);

        aircraft.RequestLanding();
        aircraft.RequestTakeOff();
    }
}