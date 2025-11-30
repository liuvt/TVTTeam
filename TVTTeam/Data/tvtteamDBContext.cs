using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TVTTeam.Libraries.Models;

namespace TVTTeam.Data;

public partial class tvtteamDBContext : IdentityDbContext<AppUser>
{
    //Get config in appsetting
    private readonly IConfiguration configuration;

    public tvtteamDBContext(DbContextOptions<tvtteamDBContext> options, IConfiguration _configuration) : base(options)
    {
        //Models - Etityties
        configuration = _configuration;
    }

    //Call Model to create table in database
    public virtual DbSet<AdBanner> AdBanners { get; set; } = null!;

    //Config to connection sql server
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                configuration["ConnectionStrings:Vps"] ??
                    //configuration["ConnectionStrings:Default"] ??
                    throw new InvalidOperationException("Can't find ConnectionStrings in appsettings.json!")
            );
        }

    }
}

//Update tool: dotnet tool update --global dotnet-ef

//Create mirations: dotnet ef migrations add Init -o Data/Migrations
//Create database: dotnet ef database update


/* 
 * ///Publish project: 
dotnet publish -c Release --output ./Publish TaxiNT.csproj
dotnet publish -c Release --output ./Monsterasp TaxiNT.csproj
dotnet publish -c Release --output ./Hosting TaxiNT.csproj

 * ///Tailwind project: 
npx @tailwindcss/cli -i ./TaxiNT/TailwindImport/input.css -o ./TaxiNT/wwwroot/css/tailwindcss.css --watch 
*/


