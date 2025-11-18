namespace CloneCustomer
{
    public interface IDisplayable
    {
        public string GetDisplayText()
        {
            string displayText = "";
            return displayText;
        }
    }

    public class Customer : IDisplayable, ICloneable
    {
        public Customer() { }

        public Object Clone()
        {
            var clone = new Customer(FirstName, LastName, Email);
            return clone;
        }

        public Customer(string firstName, string lastName, string email) =>
            (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";

        public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
    }
}
