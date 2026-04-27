using System.ComponentModel.DataAnnotations;

namespace ApplicationCore.Domain;

public class Passenger
{
    public int Id { get; set; }
    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }
    [MinLength(3, ErrorMessage = "First name must be at least 3 characters long")]
    [MaxLength(25, ErrorMessage = "First name must be 25 characters long")]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }
    [Key]
    [StringLength(7, ErrorMessage = "Passenger Name must be 7 characters or less")]
    public string PassengerNumber { get; set; }
    [type]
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