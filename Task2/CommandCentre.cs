namespace Lab4.Task2;

public sealed class CommandCentre
{
    private readonly TextWriter _output;
    private Runway? _runway;

    public CommandCentre(TextWriter output)
    {
        _output = output;
    }

    public void RegisterRunway(Runway runway)
    {
        _runway = runway;
    }

    public void RequestLanding(Aircraft aircraft)
    {
        if (_runway is null)
        {
            throw new InvalidOperationException("No runway registered.");
        }

        if (_runway.IsBusy)
        {
            WriteLine($"{aircraft.Callsign} must wait because {_runway.Name} is busy.");
            return;
        }

        WriteLine($"{aircraft.Callsign} received landing clearance on {_runway.Name}.");
        _runway.MarkBusy(aircraft.Callsign);
        aircraft.ConfirmLanding();
        _runway.MarkFree();
    }

    public void RequestTakeOff(Aircraft aircraft)
    {
        if (_runway is null)
        {
            throw new InvalidOperationException("No runway registered.");
        }

        if (_runway.IsBusy)
        {
            WriteLine($"{aircraft.Callsign} must wait because {_runway.Name} is busy.");
            return;
        }

        WriteLine($"{aircraft.Callsign} received take-off clearance from {_runway.Name}.");
        _runway.MarkBusy(aircraft.Callsign);
        aircraft.ConfirmTakeOff();
        _runway.MarkFree();
    }

    public void WriteLine(string message)
    {
        _output.WriteLine(message);
    }
}