# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/ICMarkets.WebAPI/ICMarkets.WebAPI.csproj", "ICMarkets.WebAPI/"]
COPY ["src/ICMarkets.Application/ICMarkets.Application.csproj", "ICMarkets.Application/"]
COPY ["src/ICMarkets.Infrastructure/ICMarkets.Infrastructure.csproj", "ICMarkets.Infrastructure/"]
COPY ["src/ICMarkets.Domain/ICMarkets.Domain.csproj", "ICMarkets.Domain/"]
RUN dotnet restore "ICMarkets.WebAPI/ICMarkets.WebAPI.csproj"
COPY src/ .
WORKDIR "/src/ICMarkets.WebAPI"
RUN dotnet build "ICMarkets.WebAPI.csproj" -c Release -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
RUN dotnet publish "ICMarkets.WebAPI.csproj" -c Release -o /app/publish

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ICMarkets.WebAPI.dll"]