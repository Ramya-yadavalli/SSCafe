
# ==========================================
# BASE IMAGE
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

# ==========================================
# BUILD IMAGE
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

# Restore Menu Management project
RUN dotnet restore "Backend/SSCafe/SSCafe.MenuManagement/SSCafe.MenuManagement.csproj"

# Build and publish
RUN dotnet publish "Backend/SSCafe/SSCafe.MenuManagement/SSCafe.MenuManagement.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ==========================================
# FINAL IMAGE
# ==========================================
FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SSCafe.MenuManagement.dll"]
