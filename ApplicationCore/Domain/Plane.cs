namespace ApplicationCore.Domain;

public class Plane
{
    public int PlaneId { get; set; }
    public int Capacity { get; set; }
    public DateTime ManufactureDate{get; set;}
    public PlaneType PlaneType { get; set; }
    public ICollection<Flight> Filights { get; set; }
    public ICollection<Passenger> Passengers { get; set; }

    public override string ToString()
    {
        return "Capacity: " + Capacity + "ManufactureDate: " + ManufactureDate + "PlaneType: " + PlaneType + "Filights: " +  Filights;
    }
    public Plane(PlaneType pt, int capacity, DateTime date)
    {
        this.PlaneType = pt;
        this.Capacity = capacity;
        this.ManufactureDate = date;
    }
    public Plane()
    {
    }
}