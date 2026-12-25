namespace ServiceHub.Domain.Devices;

public class Device
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public string SerialNumber { get; private set; }

    public Device(Guid customerId, string brand, string model, string serialNumber)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id is required.", nameof(customerId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(brand);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentException.ThrowIfNullOrWhiteSpace(serialNumber);

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Brand = brand.Trim();
        Model = model.Trim();
        SerialNumber = serialNumber.Trim();
    }
}