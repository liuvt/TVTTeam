using TVTTeam.Libraries.Entities;
using TVTTeam.Libraries.Models.GGSheets;

namespace TVTTeam.Services.Interfaces;

public interface IAuthService
{
    Task<GGSUser> GetGGSUser(string msnv);
    Task<GGSUser> GGSLogin(GGSUserLoginDto model);
    Task<bool> UpdateTokenUser(string _token);
}
