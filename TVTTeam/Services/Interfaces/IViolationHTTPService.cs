using TVTTeam.Libraries.Models;

namespace TVTTeam.Services.Interfaces;

public interface IViolationHTTPService
{
    Task<(byte[] Bytes, string ContentType)> GetImageAsync(string relativeUrl);

    Task<string> SubmitSearchAsync(string plate, string captchaText);

    Task<string> GetResultsHtmlAsync(string plate, string loaiXe = "1");

    Task<List<TrafficViolationLookupResult>?> LookupManyAsync(
    string plate, string captchaText, string loaiXe = "1");

    void DebugCookies();
}
 