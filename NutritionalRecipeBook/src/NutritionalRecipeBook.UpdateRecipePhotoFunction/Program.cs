using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Extensions;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Middlewares;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Services;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Wrappers;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .ConfigureOptions(builder.Configuration)
    .AddClients(builder.Configuration)
    .AddValidators()
    .AddTransient<IGuidService, GuidServiceWrapper>()
    .AddScoped<IBlobStorageService, BlobStorageServiceWrapper>()
    .AddScoped<IUpdateRecipePhotoService, UpdateRecipePhotoService>();

builder.UseMiddleware<ExceptionHandlerMiddleware>();

builder.Build().Run();