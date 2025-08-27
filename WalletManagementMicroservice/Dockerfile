# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

**RUN apt-get update && apt-get install -y libicu-dev**
**ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false**

USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WalletManagementMicroservice/WalletManagementMicroservice.csproj", "WalletManagementMicroservice/"]
RUN dotnet restore "./WalletManagementMicroservice/./WalletManagementMicroservice.csproj"
COPY . .
WORKDIR "/src/WalletManagementMicroservice"
RUN dotnet build "./WalletManagementMicroservice.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WalletManagementMicroservice.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime container
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WalletManagementMicroservice.dll"]
