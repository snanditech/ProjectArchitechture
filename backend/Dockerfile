FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ProjectArchitectureSetup.sln ./
COPY src/Api/ProjectArchitectureSetup.Api/ProjectArchitectureSetup.Api.csproj src/Api/ProjectArchitectureSetup.Api/
COPY src/Core/ProjectArchitectureSetup.Application/ProjectArchitectureSetup.Application.csproj src/Core/ProjectArchitectureSetup.Application/
COPY src/Core/ProjectArchitectureSetup.Domain/ProjectArchitectureSetup.Domain.csproj src/Core/ProjectArchitectureSetup.Domain/
COPY src/Infrastructure/ProjectArchitectureSetup.Infrastructure.Persistence/ProjectArchitectureSetup.Infrastructure.Persistence.csproj src/Infrastructure/ProjectArchitectureSetup.Infrastructure.Persistence/
COPY src/Infrastructure/ProjectArchitectureSetup.Infrastructure.AgentConnectivity/ProjectArchitectureSetup.Infrastructure.AgentConnectivity.csproj src/Infrastructure/ProjectArchitectureSetup.Infrastructure.AgentConnectivity/

RUN dotnet restore src/Api/ProjectArchitectureSetup.Api/ProjectArchitectureSetup.Api.csproj

COPY . .
RUN dotnet publish src/Api/ProjectArchitectureSetup.Api/ProjectArchitectureSetup.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "ProjectArchitectureSetup.Api.dll"]
