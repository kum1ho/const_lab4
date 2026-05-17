namespace Lab4.Task2;

public sealed class Runway
{
    private readonly CommandCentre _commandCentre;

    public Runway(string name, CommandCentre commandCentre)
    {
        Name = name;
        _commandCentre = commandCentre;
    }

    public string Name { get; }

    public bool IsBusy { get; private set; }

    public string? CurrentAircraft { get; private set; }

    public void MarkBusy(string aircraftCallsign)
    {
        IsBusy = true;
        CurrentAircraft = aircraftCallsign;
        _commandCentre.WriteLine($"{Name} is now occupied by {aircraftCallsign}.");
    }

    public void MarkFree()
    {
        _commandCentre.WriteLine($"{Name} is now free.");
        IsBusy = false;
        CurrentAircraft = null;
    }
}