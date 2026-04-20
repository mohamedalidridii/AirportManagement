namespace ApplicationCore.Domain;

public class Passenger
{
    public DateTime BirthDate { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PassengerNumber { get; set; }
    public string TelNumber { get; set; }
    public ICollection<Flight> Flights { get; set; }

    
    public override string ToString()
    {
        return "LastName: " + LastName + "FirstName: " + FirstName + "Email: " + Email + "PassengerNumber: " +  PassengerNumber;
    }
    
    public bool CheckProfile(string FirstName, string LastName)
    {
        return (FirstName == FirstName) && LastName.Equals(LastName);
    }
    
    public bool CheckProfile(string FirstName, string LastName, string email)
    {
        return (FirstName == FirstName) && LastName.Equals(LastName) && email.Equals(Email);
    }
    public bool CheckProfile3(string FirstName, string LastName, string email=null)
    {
        if (email == null)
            return (FirstName == FirstName) && LastName.Equals(LastName);
        return (FirstName == FirstName) && LastName.Equals(LastName) && email.Equals(Email);

    }

    public Passenger()
    {
        
    }
    
    public virtual void PassengerType()
    {
        Console.WriteLine("I'm a passenger");
    }
}