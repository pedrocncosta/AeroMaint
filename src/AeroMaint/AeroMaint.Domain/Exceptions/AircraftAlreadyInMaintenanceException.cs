namespace AeroMaint.Domain.Exceptions;

public class AircraftAlreadyInMaintenanceException
    : DomainException
{
    public AircraftAlreadyInMaintenanceException()
        : base("Aircraft is already in maintenance.")
    {
    }
}