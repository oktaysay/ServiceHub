namespace ServiceHub.Domain.Customers;

public class Customer
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }

    public Customer(string fullName, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        PhoneNumber = phoneNumber.Trim();
    }
    

        public void ChangePhoneNumber(string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        PhoneNumber = phoneNumber.Trim();
    }

        public void ChangeFullName(string fullName)
    {
         ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
         FullName = fullName.Trim();
        
    }
}