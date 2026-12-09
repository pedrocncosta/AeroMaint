namespace AeroMaint.Domain.Exceptions;

public class MaintenanceOrderInvalidStateException
    : DomainException
{
    public MaintenanceOrderInvalidStateException(
        string message)
        : base(message)
    {
    }
}