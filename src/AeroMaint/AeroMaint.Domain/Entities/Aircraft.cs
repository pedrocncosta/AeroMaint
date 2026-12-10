using AeroMaint.Domain.Enums;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Domain.Entities;

public class Aircraft
{
    public Guid Id { get; private set; }

    public string Registration { get; private set; } = string.Empty;

    public string Manufacturer { get; private set; } = string.Empty;

    public string Model { get; private set; } = string.Empty;
    public AircraftStatus Status { get; private set; }


    public Aircraft(string registration, string manufacturer, string model)
    {
        if (string.IsNullOrWhiteSpace(registration))
        {
            throw new DomainException(
                "Registration is required.");
        }
        if (string.IsNullOrWhiteSpace(manufacturer))
        {
            throw new DomainException(
                "Manufacturer is required.");
        }
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new DomainException(
                "Model is required.");
        }

        Id = Guid.NewGuid();
        Registration = registration;
        Manufacturer = manufacturer;
        Model = model;
        Status =  AircraftStatus.Operational;
    }

    public void ChangeModel(string model)
    {
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new DomainException(
                "Model is required.");
        }

        Model = model;
    }

    public void StartMaintenance()
    {
        if (Status == AircraftStatus.InMaintenance)
        {
            throw new AircraftAlreadyInMaintenanceException();
        }
        Status = AircraftStatus.InMaintenance;
        
    }

    public void CompleteMaintenance()
    {
        Status = AircraftStatus.Operational;
    }
}

