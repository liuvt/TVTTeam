using System.Net;
using TVTTeam.Libraries.Extensions;
using TVTTeam.Libraries.Models;
using TVTTeam.Services.Interfaces;

namespace TVTTeam.Services;

public class ViolationHTTPService : IViolationHTTPService
{
    private readonly HttpClient _httpClient;
    private readonly CookieContainer _cookieContainer;

    public ViolationHTTPService(IHttpClientFactory httpClientFactory, CookieContainer cookieContainer)
    {
        _httpClient = httpClientFactory.CreateClient("csgt");
        _cookieContainer = cookieContainer;
    }

    public async Task<(byte[] Bytes, string ContentType)> GetImageAsync(string relativeUrl)
    {
        using var res = await _httpClient.GetAsync(relativeUrl, HttpCompletionOption.ResponseHeadersRead);
        res.EnsureSuccessStatusCode();

        var bytes = await res.Content.ReadAsByteArrayAsync();
        var contentType = res.Content.Headers.ContentType?.ToString() ?? "image/jpeg";

        return (bytes, contentType);
    }

    public async Task<string> SubmitSearchAsync(string plate, string captchaText)
    {
        var form = new Dictionary<string, string?>
        {
            ["BienKS"] = plate,
            ["Xe"] = "1",
            ["captcha"] = captchaText,
            ["ipClient"] = "9.9.9.91",
            ["cUrl"] = "1"
        };

        using var content = new FormUrlEncodedContent(form!);
        using var res = await _httpClient.PostAsync("/?mod=contact&task=tracuu_post&ajax", content);

        res.EnsureSuccessStatusCode();
        return await res.Content.ReadAsStringAsync();
    }

    public async Task<string> GetResultsHtmlAsync(string plate, string loaiXe = "1")
    {
        var url =
            $"/tra-cuu-phuong-tien-vi-pham.html?&LoaiXe={Uri.EscapeDataString(loaiXe)}&BienKiemSoat={Uri.EscapeDataString(plate)}";

        using var res = await _httpClient.GetAsync(url);
        res.EnsureSuccessStatusCode();

        return await res.Content.ReadAsStringAsync();
    }

    /// <summary>
    /// Hàm chuẩn hoá end-to-end:
    /// captcha OK -> GET HTML kết quả -> parse -> trả model
    /// </summary>
    public async Task<TrafficViolationLookupResult?> LookupAsync(string plate, string captchaText, string loaiXe = "1")
    {
        var raw = (await SubmitSearchAsync(plate, captchaText)).Trim();

        // Heuristic fail phổ biến
        if (raw == "404")
            return null;

        if (raw.Contains("form-horizontal", StringComparison.OrdinalIgnoreCase)
            && raw.Contains("captcha", StringComparison.OrdinalIgnoreCase))
            return null;

        var html = await GetResultsHtmlAsync(plate, loaiXe);

        return CsgtHtmlParser.ParseFormHorizontal(html);
    }

    public void DebugCookies()
    {
        var cookies = _cookieContainer.GetCookies(new Uri("https://www.csgt.vn/"));
        foreach (Cookie c in cookies)
            Console.WriteLine($"{c.Name}={c.Value}");
    }
}
