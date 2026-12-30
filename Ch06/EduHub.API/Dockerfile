FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY EduHub.API/EduHub.API.csproj EduHub.API/
COPY EduHub.Application/EduHub.Application.csproj EduHub.Application/
COPY EduHub.Domain/EduHub.Domain.csproj EduHub.Domain/
COPY EduHub.Infrastructure/EduHub.Infrastructure.csproj EduHub.Infrastructure/
RUN dotnet restore EduHub.API/EduHub.API.csproj
COPY . .
RUN dotnet publish EduHub.API/EduHub.API.csproj -c Release -o /app --no-restore -p:UseAppHost=false -p:DebugType=None -p:SatelliteResourceLanguages=en

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "EduHub.API.dll"]