## Waste Management System: CleanCity App


## Code First Approach

## Install packages required 
-- MSSQL
```
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EEntityFrameworkCore.Tools
dotnet add package Microsoft.EEntityFrameworkCore
SyrianBallas.AutoMapper.Extension.Microsoft.DependancyINjection.Signed
```


### To create new migrations file
-- Create new migration file "initialMigratios_TIMESPAN" with sql script
dotnet ef migrations add initialMigrations
dotnet ef migrations add initialMigrations -o ./Data/Migrations


### To apply migrations against DataBase
dotnet ef database update


### To view migrations 
dotnet ef migrations List


### To add DbContext
```
//ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
    }

```


### Make edits in Program.cs
```
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```


### Set connection string in appsetting.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=Seek-Out3;Initial Catalog=CleanCity_db;Integrated Security=True; Trust Certificate=True"
    }
}