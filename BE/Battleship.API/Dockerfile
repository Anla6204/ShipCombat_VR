# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["Battleship.API.csproj", "./"]
RUN dotnet restore "Battleship.API.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "Battleship.API.csproj" -c Release -o /app/build
RUN dotnet publish "Battleship.API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published app
COPY --from=build /app/publish .

# Expose port (Render sẽ set qua PORT environment variable)
EXPOSE 10000

# Set environment to Production
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:10000

# Run the app
ENTRYPOINT ["dotnet", "Battleship.API.dll"]
