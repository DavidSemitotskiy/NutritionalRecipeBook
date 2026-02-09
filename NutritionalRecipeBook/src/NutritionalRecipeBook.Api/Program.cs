using Microsoft.AspNetCore.Identity;
using NutritionalRecipeBook.Api.Extensions;
using NutritionalRecipeBook.Application.Extensions;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddOptions(builder.Configuration);
builder.Configuration.AddAzureKeyVaultIfEnabled(builder.Configuration);

builder.AddApplicationLogging();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddCorsPolicies(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddValidators();
builder.Services.AddScoped<SignInManager<User>>();
builder.Services.AddSignalR();
builder.Services.AddBearerAuthentication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.EnvironmentName);
builder.Services.AddApplication(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandling();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapHubs();

app.MapControllers();

app.Run();