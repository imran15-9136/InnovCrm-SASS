using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace InnovCrm.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class InnovCrmDbContextFactory : IDesignTimeDbContextFactory<InnovCrmDbContext>
{
    public InnovCrmDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        InnovCrmEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<InnovCrmDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new InnovCrmDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../InnovCrm.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
