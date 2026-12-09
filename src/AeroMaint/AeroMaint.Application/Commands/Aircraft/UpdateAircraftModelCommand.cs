namespace AeroMaint.Application.Commands.Aircraft;

public record UpdateAircraftModelCommand(
    Guid AircraftId,
    string Model);
