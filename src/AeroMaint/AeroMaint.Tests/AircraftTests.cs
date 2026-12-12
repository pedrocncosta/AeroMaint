using AeroMaint.Domain.Entities;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Tests;

public class AircraftTests
{
    [Fact]
    public void StartMaintenance_ShouldThrowException_WhenAircraftIsAlreadyInMaintenance()
    {
        // Arrange
        var aircraft = new Aircraft(
            "CS-TST",
            "Airbus",
            "A320");

        aircraft.StartMaintenance();

        // Act & Assert
        Assert.Throws<AircraftAlreadyInMaintenanceException>(
            () => aircraft.StartMaintenance());
    }
}