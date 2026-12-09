using AeroMaint.Domain.Enums;

namespace AeroMaint.Api.Contracts.Aircraft;

public record AircraftResponse(
    Guid Id,
    string Registration,
    string Manufacturer,
    string Model,
    AircraftStatus Status);