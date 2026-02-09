using Serilog;
using NutritionalRecipeBook.IdentityServer.Extensions;
using NutritionalRecipeBook.IdentityServer.Utils;

Log.Logger = new LoggerConfiguration().WriteTo
    .Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddApplicationOptions(builder.Configuration);

    builder.Host.UseSerilog((hostBuilderContext, loggerConfiguration) => loggerConfiguration
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(hostBuilderContext.Configuration));

    builder.Services.AddRazorPages();
    builder.Services.AddIdentityServerServices(builder.Configuration);
    builder.Services.AddExternalProviders(builder.Configuration);

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();

        await SeedUsers.SeedAsync(app);
        await SeedConfiguration.SeedAsync(app);
    }

    app.UseStaticFiles();

    app.UseRouting();

    app.UseIdentityServer();

    app.UseAuthorization();

    app
        .MapRazorPages()
        .RequireAuthorization();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.CloseAndFlush();
}