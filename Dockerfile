# Build stage
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Install EF Core tools for migrations
RUN dotnet tool install --global dotnet-ef --version 6.0.*
ENV PATH="${PATH}:/root/.dotnet/tools"

# Copy solution file if exists
COPY ["StudentManagement.sln", "./"]

# Copy csproj files and restore dependencies (better layer caching)
COPY ["StudentManagement.API/StudentManagement.API.csproj", "StudentManagement.API/"]
COPY ["StudentManagement.Tests/StudentManagement.Tests.csproj", "StudentManagement.Tests/"]
RUN dotnet restore "StudentManagement.API/StudentManagement.API.csproj"

# Copy source code and build
COPY StudentManagement.API/ StudentManagement.API/
WORKDIR "/src/StudentManagement.API"
RUN dotnet build "StudentManagement.API.csproj" -c Release -o /app/build --no-restore

# Publish stage
FROM build AS publish
RUN dotnet publish "StudentManagement.API.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app

# Install curl for health checks and SQL tools for migrations
RUN apt-get update && \
    apt-get install -y curl && \
    rm -rf /var/lib/apt/lists/*

# Create non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Copy published application
COPY --from=publish /app/publish .

# Copy startup script
COPY docker-entrypoint.sh /app/
RUN chmod +x /app/docker-entrypoint.sh

# Change ownership to non-root user
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose ports
EXPOSE 80
EXPOSE 443

ENTRYPOINT ["/app/docker-entrypoint.sh"]
