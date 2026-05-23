FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ProjectTaskManagement.sln", "./"]
COPY ["src/Core/ProjectTaskManagement.Domain/ProjectTaskManagement.Domain.csproj", "src/Core/ProjectTaskManagement.Domain/"]
COPY ["src/Core/ProjectTaskManagement.Application/ProjectTaskManagement.Application.csproj", "src/Core/ProjectTaskManagement.Application/"]
COPY ["src/Infrastructure/ProjectTaskManagement.Infrastructure/ProjectTaskManagement.Infrastructure.csproj", "src/Infrastructure/ProjectTaskManagement.Infrastructure/"]
COPY ["src/Presentation/ProjectTaskManagement.API/ProjectTaskManagement.API.csproj", "src/Presentation/ProjectTaskManagement.API/"]
COPY ["tests/ProjectTaskManagement.UnitTests/ProjectTaskManagement.UnitTests.csproj", "tests/ProjectTaskManagement.UnitTests/"]

RUN dotnet restore "src/Presentation/ProjectTaskManagement.API/ProjectTaskManagement.API.csproj"

COPY . .
WORKDIR /src/src/Presentation/ProjectTaskManagement.API
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "ProjectTaskManagement.API.dll"]
