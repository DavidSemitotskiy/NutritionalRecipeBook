FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NutritionalRecipeBook.Api/NutritionalRecipeBook.Api.csproj", "NutritionalRecipeBook.Api/"]
COPY ["NutritionalRecipeBook.Application/NutritionalRecipeBook.Application.csproj", "NutritionalRecipeBook.Application/"]
COPY ["NutritionalRecipeBook.Domain/NutritionalRecipeBook.Domain.csproj", "NutritionalRecipeBook.Domain/"]
COPY ["NutritionalRecipeBook.Infrastructure/NutritionalRecipeBook.Infrastructure.csproj", "NutritionalRecipeBook.Infrastructure/"]
RUN dotnet restore "./NutritionalRecipeBook.Api/NutritionalRecipeBook.Api.csproj"
COPY . .
WORKDIR "/src/NutritionalRecipeBook.Api"
RUN dotnet build "./NutritionalRecipeBook.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NutritionalRecipeBook.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NutritionalRecipeBook.Api.dll"]