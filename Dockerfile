FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ScooterRental.Api/ ScooterRental.Api/
RUN dotnet publish ScooterRental.Api/ScooterRental.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "ScooterRental.Api.dll"]
