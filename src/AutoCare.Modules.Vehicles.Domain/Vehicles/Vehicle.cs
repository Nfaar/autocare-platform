using System.Reflection;

namespace AutoCare.Modules.Vehicles.Domain.Vehicles;

public sealed class Vehicle
{
    private Vehicle()
    {
        
    }

    private Vehicle(
        Guid id,
        Guid ownerId,
        string vin,
        string registrationNumber,
        string make,
        string model,
        int year)
    {
        Id = id;
        OwnerId = ownerId;
        Vin = vin;
        RegistrationNumber = registrationNumber;
        Make = make;
        Model = model;
        Year = year;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid OwnerId { get; private set; }

    public string Vin { get; private set; }

    public string RegistrationNumber { get; private set; }

    public string Make { get; private set; } = string.Empty;

    public string Model { get; private set; } = string.Empty;

    public int Year { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Vehicle Create(
        Guid ownerId,
        string vin,
        string registrationNumber,
        string make,
        string model,
        int year)
    {
        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("Owner Id is required.", nameof(ownerId));
        }

        if (string.IsNullOrWhiteSpace(vin))
        {
            throw new ArgumentException("VIN is required.", nameof(vin));
        }

        if (string.IsNullOrWhiteSpace(registrationNumber))
        {
            throw new ArgumentException("Registration number is required.", nameof(registrationNumber));
        }

        if (string.IsNullOrWhiteSpace(make))
        {
            throw new ArgumentException("Make is required.", nameof(make));
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException("Model is required.", nameof(model));
        }

        if (year < 1900 || year > DateTime.UtcNow.Year + 1)
        {
            throw new ArgumentException("Invalid vehicle year.", nameof(year));
        }

        return new Vehicle(
            Guid.NewGuid(),
            ownerId,
            vin.Trim().ToUpperInvariant(),
            registrationNumber.Trim().ToUpperInvariant(),
            make.Trim(),
            model.Trim(),
            year);
    }
}
