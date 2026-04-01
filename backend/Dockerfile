# Backend Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY ["src/SuperAnnAI.Api/SuperAnnAI.Api.csproj", "SuperAnnAI.Api/"]
COPY ["src/SuperAnnAI.Application/SuperAnnAI.Application.csproj", "SuperAnnAI.Application/"]
COPY ["src/SuperAnnAI.Domain/SuperAnnAI.Domain.csproj", "SuperAnnAI.Domain/"]
COPY ["src/SuperAnnAI.Infrastructure/SuperAnnAI.Infrastructure.csproj", "SuperAnnAI.Infrastructure/"]
RUN dotnet restore "SuperAnnAI.Api/SuperAnnAI.Api.csproj"

# Copy the remaining files and build
COPY src/ .
WORKDIR "/src/SuperAnnAI.Api"
RUN dotnet build "SuperAnnAI.Api.csproj" -c Release -o /app/build
RUN dotnet publish "SuperAnnAI.Api.csproj" -c Release -o /app/publish

# Generate runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SuperAnnAI.Api.dll"]

