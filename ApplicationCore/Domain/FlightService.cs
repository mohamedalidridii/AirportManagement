namespace ApplicationCore.Domain;

public class FlightService
{
    public List<Flight> Flights { get; set; } = new List<Flight>();
    public int programmedFlightNumber(DateTime startDate)
    {
        DateTime endDate = startDate.AddDays(7);
        return Flights.Count(f=> f.FlightDate >= startDate && f.FlightDate <= endDate);
    }
    public double DurationAverage(string destination)
    {
        var filteredFlights = Flights.Where(f=> f.Destination == destination);
        if (filteredFlights.Any())
        {
            return filteredFlights.Average(f => f.EstimatedDuration);
        }

        return 0;
    }
    public IEnumerable<Flight> OrderedFlights()
    {
        return Flights.OrderByDescending(f => f.EstimatedDuration);
    }

    public IEnumerable<Traveller> SeniorTravellers(Flight flight)
    {
        return flight.Passengers.OfType<Traveller>().OrderBy(p=> p.BirthDate).Take(3);
    }

    public void DestinationGroupedFlights()
    {
        var query = Flights.GroupBy(f => f.Destination);
        foreach (var group in query)
        {
            Console.WriteLine($"{group.Key} - {group.Count()}");
        }
    }
}