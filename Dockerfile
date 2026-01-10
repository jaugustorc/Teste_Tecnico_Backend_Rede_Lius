# Build stage
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY StudentManagement.API/StudentManagement.API.csproj StudentManagement.API/
RUN dotnet restore StudentManagement.API/StudentManagement.API.csproj

# Copy everything else and build
COPY StudentManagement.API/ StudentManagement.API/
WORKDIR /src/StudentManagement.API
RUN dotnet build StudentManagement.API.csproj -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish StudentManagement.API.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StudentManagement.API.dll"]
