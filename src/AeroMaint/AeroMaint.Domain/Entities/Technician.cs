namespace AeroMaint.Domain.Entities;

public class Technician
{
    public Guid Id { get; private set; }

    public string EmployeeNumber { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public Technician(
        string employeeNumber,
        string firstName,
        string lastName)
    {
        Id = Guid.NewGuid();
        EmployeeNumber = employeeNumber;
        FirstName = firstName;
        LastName = lastName;
    }
}