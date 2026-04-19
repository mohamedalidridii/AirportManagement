namespace ApplicationCore.Domain;

public class Staff:Passenger
{
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        public double Salary { get; set; }
        
        public override string ToString()
        {
                return "EmploymentDate: " + EmploymentDate + "Function: " + Function + "Salary: " + Salary;
        }

        public override void PassengerType()
        {
                base.PassengerType();
                Console.WriteLine("I'm Staff");
        }
}