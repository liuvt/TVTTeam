using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using TVTTeam.Components;
using TVTTeam.Data;
using TVTTeam.Services;
using TVTTeam.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

//dotnet publish -c Release --output ./Publish TVTTeam.csproj
/*
160.191.175.132
root
TDCloud#M2#u7U6
22

sudo systemctl restart tvtteam
sudo systemctl status tvtteam --no-pager
*/

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// API: Add controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// API: call HTTP client Hub để lấy dữ liệu API từ bên ngoài
builder.Services.AddHttpClient();
builder.Services.AddScoped<CookieContainer>();

//Add identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
        .AddEntityFrameworkStores<tvtteamDBContext>()
        .AddDefaultTokenProviders();

//Add connection string
builder.Services.AddDbContext<tvtteamDBContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration["ConnectionStrings:Vps"] ?? throw new InvalidOperationException("Can't found [Secret Key] in appsettings.json !"));
    //opt.UseSqlServer(builder.Configuration["ConnectionStrings:Default"] ?? throw new InvalidOperationException("Can't found [Secret Key] in appsettings.json !"));
});

// UI: Get httpClient API default
builder.Services.AddScoped(
    defaultClient => new HttpClient
    {
        //BaseAddress = new Uri(builder.Configuration["API:Default"] ?? throw new InvalidOperationException("Can't found [Secret Key] in appsettings.json !"))
        BaseAddress = new Uri(builder.Configuration["API:FontEnd"] ?? throw new InvalidOperationException("Can't found [Secret Key] in appsettings.json !"))
    });

builder.Services.AddHttpClient("n8n", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["API:BackEnd"]
        ?? throw new InvalidOperationException("Missing API:BackEnd"));
});

// Create HttpClient for CSGT
builder.Services.AddHttpClient("csgt", client =>
{
    client.BaseAddress = new Uri("https://www.csgt.vn/");
    client.Timeout = TimeSpan.FromSeconds(30);

    client.DefaultRequestHeaders.TryAddWithoutValidation(
        "Accept",
        "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,image/*,*/*;q=0.8"
    );

    client.DefaultRequestHeaders.TryAddWithoutValidation(
        "Accept-Language",
        "vi-VN,vi;q=0.9,en-US;q=0.6,en;q=0.5"
    );

    client.DefaultRequestHeaders.TryAddWithoutValidation(
        "User-Agent",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/143.0.0.0 Safari/537.36"
    );

    client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue
    {
        NoCache = true,
        NoStore = true
    };
})
.ConfigurePrimaryHttpMessageHandler(sp =>
{
    var jar = sp.GetRequiredService<CookieContainer>();

    return new HttpClientHandler
    {
        UseCookies = true,
        CookieContainer = jar,
        AllowAutoRedirect = true,
        AutomaticDecompression = DecompressionMethods.GZip
                               | DecompressionMethods.Deflate
                               | DecompressionMethods.Brotli
    };
});

// API: Add Jwt, Gooogle Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwtBearerOptions =>
{
    jwtBearerOptions.RequireHttpsMetadata = false;
    jwtBearerOptions.SaveToken = true;
    jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            builder.Configuration["JWT:Secret"] ?? throw new InvalidOperationException("Missing JWT:Secret"))
        ),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
        ValidAudience = builder.Configuration["JWT:ValidAudience"]
    };
});

// API: Add SwaggerGen (dotnet add package Swashbuckle.AspNetCore)
builder.Services.AddSwaggerGen(
    opt =>
    {
        opt.SwaggerDoc("v1", new OpenApiInfo { Title = "Blazor Server Core API", Version = "v1" });
        opt.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            In = ParameterLocation.Header,
            Description = "Standard Authorization header using the Bearer scheme (\"bearer {token}\")"
        });

        //Add filter to block case authorize: Swashbuckle.AspNetCore.Filters
        opt.OperationFilter<SecurityRequirementsOperationFilter>();
    }
);


#region Back-end Register serivces
//ASP.NET Core server – Web API, MVC controller : [Authorize]
builder.Services.AddAuthorization();
//For SQL Server
builder.Services.AddScoped<IAdBannerService, AdBannerService>();
builder.Services.AddScoped<IBlogService, BlogService>();

//For Other service
builder.Services.AddScoped<IViolationHTTPService, ViolationHTTPService>();

//For Google Sheets
builder.Services.AddScoped<IAuthService, AuthService>();
#endregion

#region Font-end Register services
// Blazor (client-side or server-side UI): [Authorize], [AuthorizeView]
builder.Services.AddAuthorizationCore();
// Authentication
//builder.Services.AddScoped<AuthenticationStateProvider, AuthenService>();
//builder.Services.AddScoped<IAuthenService, AuthenService>();
builder.Services.AddCascadingAuthenticationState();
// UI: Register Client Services

//For SQL Server
#endregion

// UI: Register Client Services
builder.Services.AddScoped<IViolationService, ViolationService>();

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "TaxiNT.AntiForgery.v2.1";
    options.Cookie.SameSite = SameSiteMode.Lax; // tránh bị chặn bởi Facebook WebView
    options.Cookie.HttpOnly = true;

    // Host free CHỈ HTTP → dùng SameAsRequest (HTTP thì không Secure, HTTPS thì có Secure)
    // AUTO:
    // - Nếu request là HTTP  → cookie không gắn Secure
    // - Nếu request là HTTPS → cookie gắn Secure
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    /*
        Thuần HTTPS chuẩn, chỉ cần đổi thành:
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    */
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Unspecified;

    options.OnAppendCookie = ctx =>
    {
        if (ctx.CookieOptions.SameSite == SameSiteMode.None)
            ctx.CookieOptions.SameSite = SameSiteMode.Unspecified;
    };

    options.OnDeleteCookie = ctx =>
    {
        if (ctx.CookieOptions.SameSite == SameSiteMode.None)
            ctx.CookieOptions.SameSite = SameSiteMode.Unspecified;
    };
});

var app = builder.Build();


// Đọc X-Forwarded-Proto, X-Forwarded-Host từ Nginx
/* var baseUrl = $"{Request.Scheme}://{Request.Host}";
 * Nếu bạn chạy Kestrel sau Nginx / reverse proxy mà chưa cấu hình ForwardedHeaders, thì:
    Bên ngoài user truy cập: https://tienichtaixe.io.vn
    Nhưng bên trong ASP.NET Core: Request.Scheme vẫn là "http"
    → Sitemap sẽ sinh link dạng: http://tienichtaixe.io.vn/...
    → Tool SEO / Google Search Console sẽ báo “sitemap dùng http nhưng site dùng https”.
    => VPS cần bổ sung thêm:
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_set_header X-Forwarded-Host  $host;
*/
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost
});


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else // API: Add run Swagger UI: https://localhost:7154/swagger/index.html
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI(
        opt =>
        {
            opt.SwaggerEndpoint($"/swagger/v1/swagger.json", "Manager Business API V1");
        }
    );
}
app.UseHttpsRedirection();   // nếu host free không có HTTPS thì có thể tắt dòng này
app.UseStaticFiles();

app.UseCookiePolicy();           // ⭐ thêm dòng này

app.UseRouting();

// API: Add Authoz and Authen
app.UseAuthentication();
app.UseAuthorization();

// Anti-forgery middleware – để SAU routing, TRƯỚC MapEndpoints
app.UseAntiforgery();

app.MapControllers();

// Xử lý header iframe, CSP
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.Remove("X-Frame-Options");
        context.Response.Headers.Remove("Content-Security-Policy");
        context.Response.Headers["Content-Security-Policy"] = "frame-ancestors *";
        return Task.CompletedTask;
    });

    await next();
});
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
