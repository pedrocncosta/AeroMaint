
using AeroMaint.Application.Abstractions.Repositories;

namespace AeroMaint.Application.Commands.Aircraft.Handlers
{
    public class CreateAircraftCommandHandler
    {
        private readonly IAircraftRepository _aircraftRepository;

        public CreateAircraftCommandHandler(IAircraftRepository aircraftRepository)
        {
            _aircraftRepository = aircraftRepository;
        }

        public async Task<Guid> HandleAsync(
            CreateAircraftCommand command,
            CancellationToken cancellationToken)
        {
            var aircraft = new Domain.Entities.Aircraft(
                command.Registration,
                command.Manufacturer,
                command.Model);

            await _aircraftRepository.AddAsync(aircraft, cancellationToken);
            return aircraft.Id;
        }
    }
}
