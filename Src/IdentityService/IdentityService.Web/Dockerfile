#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IdentityService.Web/IdentityService.Web.csproj", "IdentityService.Web/"]
COPY ["IdentityService.DataAccess.Fake/IdentityService.DataAccess.Fake.csproj", "IdentityService.DataAccess.Fake/"]
COPY ["IdentityService.Core/IdentityService.Entities/IdentityService.Entities.csproj", "IdentityService.Core/IdentityService.Entities/"]
COPY ["IdentityService.Interfaces/IdentityService.Interfaces.csproj", "IdentityService.Interfaces/"]
COPY ["IdentityService.Infrastructure/DataAccess/IdentityService.DataAccess.Postgress/IdentityService.DataAccess.Postgress.csproj", "IdentityService.Infrastructure/DataAccess/IdentityService.DataAccess.Postgress/"]
RUN dotnet restore "./IdentityService.Web/IdentityService.Web.csproj"
COPY . .
WORKDIR "/src/IdentityService.Web"
RUN dotnet build "./IdentityService.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./IdentityService.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IdentityService.Web.dll"]