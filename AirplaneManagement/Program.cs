// See https://aka.ms/new-console-template for more information

using ApplicationCore.Domain;
using ApplicationCore.Service;

Plane plane1 = new Plane();
plane1.PlaneType = PlaneType.Airbus;
plane1.Capacity = 200;
plane1.ManufactureDate = DateTime.Now;
string searchCity = "Paris";
var t1 = new Traveller { FirstName = "Old", LastName = "Person", BirthDate = new DateTime(1950, 1, 1) };
var t2 = new Traveller { FirstName = "Middle", LastName = "Age", BirthDate = new DateTime(1980, 5, 20) };
var t3 = new Traveller { FirstName = "Young", LastName = "Adult", BirthDate = new DateTime(2000, 10, 10) };
var t4 = new Traveller { FirstName = "Elder", LastName = "One", BirthDate = new DateTime(1940, 3, 15) };

Plane plane3 = new Plane
{
    Capacity = 300,
    PlaneType = PlaneType.Boing,
    ManufactureDate = new DateTime(2015, 10, 20)
};
Staff staff = new Staff();


Passenger passenger = new Passenger
{
    BirthDate = new DateTime(1995, 09, 25),
    FirstName = "Mohamed Ali",
    LastName = "Dridi", 
    Email = "md@gmail.com",
};

List<Flight> myData = new List<Flight>
{
    new Flight 
    { 
        FlightId = 1, 
        Destination = "Amesterdam", 
        Departure = "Tunis", 
        FlightDate = new DateTime(2026, 4, 19), 
        EstimatedDuration = 120 
    },
    new Flight 
    { 
        FlightId = 2, 
        Destination = "Paris", 
        Departure = "London", 
        FlightDate = new DateTime(2026, 4, 18), 
        EstimatedDuration = 90 
    },
};
FlightService service = new FlightService();

service.Flights = myData;

int result = service.programmedFlightNumber(new DateTime(2026, 1, 5));
double average = service.DurationAverage("Paris");
var sortedFlights = service.OrderedFlights();

Flight f1 = new Flight { Destination = "Paris" };
f1.Passengers.Add(new Traveller { FirstName = "Ali", BirthDate = new DateTime(1940, 1, 1) });
f1.Passengers.Add(new Traveller { FirstName = "Sonia", BirthDate = new DateTime(1955, 5, 12) });
f1.Passengers.Add(new Traveller { FirstName = "Omar", BirthDate = new DateTime(1930, 3, 20) });
f1.Passengers.Add(new Traveller { FirstName = "Jane", BirthDate = new DateTime(1980, 8, 25) });

var results = service.SeniorTravellers(f1);

Console.WriteLine(passenger.CheckProfile("Med Ali", "Dridi"));
Console.WriteLine(passenger.CheckProfile("Med Ali", "Dridi", "md@gmail.com"));
Console.WriteLine(passenger.CheckProfile3("Med Ali", "Dridi"));
Traveller traveller = new Traveller();
passenger.PassengerType();
Console.WriteLine("**********************");
staff.PassengerType();
Console.WriteLine("**********************");
traveller.PassengerType();
Console.WriteLine("**********************");
Console.WriteLine("**********************");

Console.WriteLine($"Flights found: {result}");
Console.WriteLine("**********************");
Console.WriteLine("**********************");
Console.WriteLine($"Average duration to Paris: {average} minutes.");
Console.WriteLine("**********************");
Console.WriteLine("**********************");
Console.WriteLine("Flights orderedDescending:");
foreach (var f in sortedFlights)
{
    // This will use your override ToString()
    Console.WriteLine(f.ToString());
}
Console.WriteLine("**********************");
Console.WriteLine("**********************");
foreach (var t in results)
{
    Console.WriteLine($"{t.FirstName} - Born: {t.BirthDate.ToShortDateString()}");
}
Console.WriteLine("**********************");
Console.WriteLine("**********************");
service.DestinationGroupedFlights();

Passenger p3 = new Passenger
{
    FirstName= "mohamed",
    LastName= "dridi"
};
p3.UpperFullName();

Console.WriteLine(p3.FirstName + " " + p3.LastName);
