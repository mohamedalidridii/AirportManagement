namespace ApplicationCore.Domain;

public class FlightService
{
    public List<Flight> Flights { get; set; } = new List<Flight>();
    public int programmedFlightNumber(DateTime startDate)
    {
        //var query = from  f in Flights
          //  where DateTime.Compare(startDate, f.FlightDate) >= 0 &&
            //    (f.FlightDate - startDate).TotalDays <7
              //  select f;
        //return query.Count();
        DateTime endDate = startDate.AddDays(7);
        return Flights.Count(f=> f.FlightDate >= startDate && f.FlightDate <= endDate);
    }
    public double DurationAverage(string destination)
    {
        //if (filteredFlights.Any())
        //{
        //  return filteredFlights.Average(f => f.EstimatedDuration);
        //}

        //return 0;
        //var query = (from f in Flights 
        //  where f.Destination == destination 
        //select f.EstimatedDuration).Average();
        return Flights.Where(f => f.Destination == destination).Select(a => a.EstimatedDuration).Average();;

    }
    public IEnumerable<Flight> OrderedFlights()
    {
        //var query = from f in Flights
          //  orderby f.EstimatedDuration descending
            //    select f;
        
            //return query;
            
        return Flights.OrderByDescending(f => f.EstimatedDuration);
    }

    public IEnumerable<Traveller> SeniorTravellers(Flight flight)
    {
        //var query = from f in flight
          //      .Passengers.OfType<Traveller>()
            //orderby f.BirthDate
              //  select f;
        //return query.Take(3);
        return flight.Passengers.OfType<Traveller>()
            .OrderBy(p=> p.BirthDate).Take(3);
    }

    public void DestinationGroupedFlights()
    {
        var query = Flights
            .GroupBy(f => f.Destination);
        //var query = from f in Flights
          //  group f by f.Destination;
        
                
        foreach (var item in query)
        {
            Console.WriteLine("Destination: " + item.Key);
            foreach (var f in item)
            {
                Console.WriteLine("Décollage: " + f.FlightDate);
            }
                
        }
    }
}