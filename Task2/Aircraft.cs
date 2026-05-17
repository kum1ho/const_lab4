namespace Lab4.Task2;

public sealed class Aircraft
{
    private readonly CommandCentre _commandCentre;

    public Aircraft(string callsign, CommandCentre commandCentre)
    {
        Callsign = callsign;
        _commandCentre = commandCentre;
    }

    public string Callsign { get; }

    public void RequestLanding()
    {
        _commandCentre.RequestLanding(this);
    }

    public void RequestTakeOff()
    {
        _commandCentre.RequestTakeOff(this);
    }

    public void ConfirmLanding()
    {
        _commandCentre.WriteLine($"{Callsign} landed successfully.");
    }

    public void ConfirmTakeOff()
    {
        _commandCentre.WriteLine($"{Callsign} took off successfully.");
    }
}