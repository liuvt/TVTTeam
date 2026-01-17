using TVTTeam.Libraries.Models;

namespace TVTTeam.Libraries.Services.Interfaces;

public interface IBananaService
{
    Task<BananaResponse?> PredictAsync(string prompt);
}