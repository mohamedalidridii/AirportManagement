using System.ComponentModel.DataAnnotations.Schema;

namespace ApplicationCore.Domain;

public class Flight
{
    public int FlightId { get; set; }
    public string Destination { get; set; }
    public string Departure { get; set; }
    public DateTime EffectiveArrival { get; set; }
    public int EstimatedDuration { get; set; }
    public DateTime FlightDate  { get; set; }
    
    [ForeignKey("Plane")]
    public int PlaneFk { get; set; }
    public virtual Plane Plane { get; set; }
    
    public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
    public override string ToString()
    {
        return "Destination: " + Destination + "Departure: " + Departure + "EffectiveArrival: " + EffectiveArrival + "EstimatedDuration: " +  EstimatedDuration;
    }

}