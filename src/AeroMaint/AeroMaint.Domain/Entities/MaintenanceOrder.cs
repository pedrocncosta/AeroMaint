using AeroMaint.Domain.Enums;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Domain.Entities;

public class MaintenanceOrder
{
    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public Guid AircraftId { get; private set; }

    public MaintenanceStatus Status { get; private set; }

    public Priority Priority { get; private set; }

    public MaintenanceOrder(
        string title,
        string description,
        Guid aircraftId,
        Priority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException(
                "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException(
                "Description is required.");
        }

        if (aircraftId == Guid.Empty)
        {
            throw new DomainException(
                "AircraftId is required.");
        }

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        AircraftId = aircraftId;
        Priority = priority;

        Status = MaintenanceStatus.Open;
    }

    public void Start()
    {
        if (Status != MaintenanceStatus.Open)
        {
            throw new MaintenanceOrderInvalidStateException(
                "Only open maintenance orders can be started.");
        }

        Status = MaintenanceStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != MaintenanceStatus.InProgress)
        {
            throw new MaintenanceOrderInvalidStateException(
                "Only maintenance orders in progress can be completed.");
        }

        Status = MaintenanceStatus.Completed;
    }
}
