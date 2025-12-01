using TVTTeam.Libraries.Models;

namespace TVTTeam.Services.Interfaces;

public interface IViolationService
{
    Task<List<Violation>> Gets(string licensePlate);
}
