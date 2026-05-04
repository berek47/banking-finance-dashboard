FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BankingSystem.sln ./
COPY src/BankingSystem.Api/BankingSystem.Api.csproj src/BankingSystem.Api/
RUN dotnet restore src/BankingSystem.Api/BankingSystem.Api.csproj

COPY src/BankingSystem.Api/. src/BankingSystem.Api/
RUN dotnet publish src/BankingSystem.Api/BankingSystem.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_EnableDiagnostics=0
EXPOSE 8080

COPY --from=build /app/publish ./
USER $APP_UID
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=${ASPNETCORE_URLS:-http://+:${PORT:-8080}} dotnet BankingSystem.Api.dll"]
