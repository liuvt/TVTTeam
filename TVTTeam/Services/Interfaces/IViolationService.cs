using TVTTeam.Libraries.Models;

namespace TVTTeam.Services.Interfaces;

public interface IViolationService
{
    Task<Violation> Get(string licensePlate);
    Task<List<Violation>> Gets(string licensePlate);
}
