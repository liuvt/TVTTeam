using TVTTeam.Libraries.Models.GGSheets;

namespace TVTTeam.Libraries.Services.Interfaces;

public interface INotificationServices
{
    Task<List<GGNotification>> GetsGGNotification();
    Task<string> PostGGNotification(GGNotification dt);
}
