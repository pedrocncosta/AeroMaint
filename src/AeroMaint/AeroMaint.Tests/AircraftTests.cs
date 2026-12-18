using AeroMaint.Domain.Entities;
using AeroMaint.Domain.Enums;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Tests;

public class AircraftTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowException_WhenRegistrationInvalid(
    string invalidRegistration)
    {
        Assert.Throws<DomainException>(
            () => new Aircraft(
                invalidRegistration,
                "Manufacturer",
                "Model"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowException_WhenManufacturerInvalid(
    string invalidManufacturer)
    {
        Assert.Throws<DomainException>(
            () => new Aircraft(
                "Registration",
                invalidManufacturer,
                "Model"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowException_WhenModelInvalid(
    string invalidModel)
    {
        Assert.Throws<DomainException>(
            () => new Aircraft(
                "Registration",
                "Manufacturer",
                invalidModel));
    }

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

    [Fact]
    public void StartMaintenance_ShouldSetStatusToInMaintenance()
    {
        var aircraft = new Aircraft(
            "CS-TST",
            "Airbus",
            "A320");

        aircraft.StartMaintenance();

        Assert.Equal(
            AircraftStatus.InMaintenance,
            aircraft.Status);
    }

    [Fact]
    public void CompleteMaintenance_ShouldSetStatusToOperational()
    {
        var aircraft = new Aircraft(
            "CS-TST",
            "Airbus",
            "A320");

        aircraft.StartMaintenance();

        aircraft.CompleteMaintenance();

        Assert.Equal(
            AircraftStatus.Operational,
            aircraft.Status);
    }

    [Fact]
    public void ChangeModel_ShouldUpdateModel()
    {
        var aircraft = new Aircraft(
            "CS-TST",
            "Airbus",
            "A320");

        aircraft.ChangeModel("newModel");


        Assert.Equal(
            "newModel",
            aircraft.Model);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void ChangeModel_ShouldThrowException_WhenModelIsEmpty(string invalidModel)
    {
        var aircraft = new Aircraft(
            "CS-TST",
            "Airbus",
            "A320");

        Assert.Throws<DomainException>(
            () => aircraft.ChangeModel(invalidModel));
    }
}