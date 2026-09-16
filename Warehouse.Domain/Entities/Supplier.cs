namespace Warehouse.Domain.Entities;

public class Supplier
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Country { get; private set; }

    public string ContactEmail { get; private set; }

    public string PhoneNumber { get; private set; }

    public bool IsActive { get; private set; }

    private Supplier()
    {
        Name = string.Empty;
        Country = string.Empty;
        ContactEmail = string.Empty;
        PhoneNumber = string.Empty;
    }

    public Supplier(
        string name,
        string country,
        string contactEmail,
        string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Supplier name is required.");

        Id = Guid.NewGuid();
        Name = name;
        Country = country;
        ContactEmail = contactEmail;
        PhoneNumber = phoneNumber;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}