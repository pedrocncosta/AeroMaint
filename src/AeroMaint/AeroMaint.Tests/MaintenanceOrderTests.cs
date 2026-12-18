using AeroMaint.Domain.Entities;
using AeroMaint.Domain.Enums;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Tests;

public class MaintenanceOrderTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowException_WhenTitleIsInvalid(
    string invalidTitle)
    {
        Assert.Throws<DomainException>(
            () => new MaintenanceOrder(
                invalidTitle,
                "Description",
                Guid.NewGuid(),
                Priority.High));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrowException_WhenDescriptionIsInvalid(
    string invalidDescription)
    {
        Assert.Throws<DomainException>(
            () => new MaintenanceOrder(
                "Engine Check",
                invalidDescription,
                Guid.NewGuid(),
                Priority.High));
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenAircraftIdIsEmpty()
    {
        Assert.Throws<DomainException>(
            () => new MaintenanceOrder(
                "Engine Check",
                "Description",
                Guid.Empty,
                Priority.High));
    }

    [Fact]
    public void Constructor_ShouldSetStatusToOpen()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        Assert.Equal(
            MaintenanceStatus.Open,
            order.Status);
    }

    [Fact]
    public void Start_ShouldSetStatusToInProgress()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        order.Start();

        Assert.Equal(
            MaintenanceStatus.InProgress,
            order.Status);
    }

    [Fact]
    public void Start_ShouldThrowException_WhenOrderIsNotOpen()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        order.Start();

        Assert.Throws<MaintenanceOrderInvalidStateException>(
            () => order.Start());
    }

    [Fact]
    public void Complete_ShouldSetStatusToCompleted()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        order.Start();

        order.Complete();

        Assert.Equal(
            MaintenanceStatus.Completed,
            order.Status);
    }

    [Fact]
    public void Complete_ShouldThrowException_WhenOrderIsOpen()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        Assert.Throws<MaintenanceOrderInvalidStateException>(
            () => order.Complete());
    }

    [Fact]
    public void Complete_ShouldThrowException_WhenOrderIsAlreadyCompleted()
    {
        var order = new MaintenanceOrder(
            "Engine Check",
            "Inspect left engine",
            Guid.NewGuid(),
            Priority.High);

        order.Start();

        order.Complete();

        Assert.Throws<MaintenanceOrderInvalidStateException>(
            () => order.Complete());
    }
}

