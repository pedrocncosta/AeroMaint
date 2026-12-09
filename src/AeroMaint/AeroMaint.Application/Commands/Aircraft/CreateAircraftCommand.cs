namespace AeroMaint.Application.Commands.Aircraft
{
    public record CreateAircraftCommand
    (
        string Registration,
        string Manufacturer,
        string Model
    );
}
